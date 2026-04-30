using Unity.MLAgents.Actuators;
using Unity.MLAgents;
using UnityEngine;
using Unity.MLAgents.Sensors;
using System;

[RequireComponent(typeof(BaseBehaviour))]
public class AgentBehaviour : Agent {
    [Header("Required Components")]
    [SerializeField] BaseBehaviour baseBehaviour; // base functions and variables
    [SerializeField] LevelGenerator levelGenerator; // level generator variables
    [SerializeField] Rigidbody2D rb2D;

    [Header("Agent Rewards & Penalties")]
    [SerializeField] float backwardsTimeLimit = 10f;
    [SerializeField] float backwardsTimeCheck = 1f;
    [SerializeField] float maxObstacleStandingTime = 3f;
    [SerializeField] float maxStillTime = 3f;
    [SerializeField] float stillThreshold = 0.1f;

    [SerializeField] float movementReward = 0.05f;
    [SerializeField] float successfulJumpReward = 0.4f;
    [SerializeField] float checkpointReward = 5f;
    [SerializeField] float coinReward = 0.1f;

    [SerializeField] float obstaclePenalty = -6f;
    [SerializeField] float obstacleContactPenalty = -0.6f;
    [SerializeField] float backwardPenalty = 0.3f;
    [SerializeField] float timePenalty = -0.0005f;
    [SerializeField] float jumpPenalty = -0.002f;
    [SerializeField] float hesitationPenalty = -0.05f;
    [SerializeField] float deathPenalty = -7f;
    [SerializeField] float fallPenalty = -7f;

    [SerializeField] Vector2 startPosition;
    [SerializeField] float deathThreshold = -10f;

    int lastCheckpoint = -1;
    int agentScore = 0;

    float agentDirection;
    float maxCheckpointDistance;
    float lastXPosition;
    float stillTimer = 0f;
    float obstacleContactTimer = 0f;

    bool wasOverSpike = false;
    bool isOnSpike = false;
    bool isDead = false;
    bool didJump = false;

    new void Awake() {
        base.Awake();
        baseBehaviour = GetComponent<BaseBehaviour>();
        rb2D = GetComponent<Rigidbody2D>();
        // find level generator script on existing game object (in this case "Manager")
        levelGenerator = FindFirstObjectByType<LevelGenerator>();
    }

    void Update() {
        if(!isDead && transform.position.y < deathThreshold) {
            // agent has fallen off the map
            OnFallOffMap();
        }

        CheckGroundBelow();

        float currentX = transform.position.x;
        float movement = Mathf.Abs(currentX - lastXPosition);

        if(movement < stillThreshold && baseBehaviour.IsGrounded) {
            stillTimer += Time.deltaTime;
            // penalise player if they have been standing still for too long
            if(stillTimer > maxStillTime) {
                AddReward(hesitationPenalty * Time.deltaTime);
            }
        }
        else {
            stillTimer = 0;
        }

        lastXPosition = currentX;
    }

    new void OnEnable() {
        base.OnEnable();
        // agent listens for event
        Coin.OnCoinCollect += OnCoinCollected;
        if(baseBehaviour != null) {
            baseBehaviour.OnDeath += OnAgentDeath;
        }
    }

    new void OnDisable() {
        base.OnDisable();
        // agent stop listening for event
        Coin.OnCoinCollect -= OnCoinCollected;
        if(baseBehaviour != null) {
            baseBehaviour.OnDeath -= OnAgentDeath;
        }
    }

    public override void OnEpisodeBegin() {
        // reset agent
        lastCheckpoint = -1;
        agentDirection = 0;
        agentScore = 0;
        didJump = false;
        isDead = false;

        transform.position = startPosition;
        lastXPosition = transform.position.x;

        if(baseBehaviour != null) {
            baseBehaviour.MoveInput(0f);
        }
    }

    public override void CollectObservations(VectorSensor sensor) {
        /*
         * Raycast Observations:
         * will be used to determine what tiles the agent is interacting with
         * trying down and foward rays first
        */
        

        /*
         * Vector Observations:
         * will be used to observe the agent's position
         * the agent's current velocity
         * the agent's distance from the next checkpoint
         * the agent's invicibility status
         * number of jumps remaining
        */

        // normalised agent position
        if(levelGenerator != null) {
            float normalizedX = Mathf.Clamp(transform.position.x / levelGenerator.LevelWidth, 0f, 1f);
            float normalizedY = Mathf.Clamp(transform.position.y / levelGenerator.LevelHeight, 0f, 1f);
            sensor.AddObservation(normalizedX);
            sensor.AddObservation(normalizedY);
        }
        else {
            // fallback values if LevelGenerator is null
            sensor.AddObservation(0f);
            sensor.AddObservation(0f);
        }

        // normalised agent velocity
        sensor.AddObservation(rb2D.linearVelocity.x / baseBehaviour.MoveSpeed);
        sensor.AddObservation(rb2D.linearVelocity.y / baseBehaviour.JumpHeight);

        // normalised distance to checkpoint
        float normalisedDistance = Mathf.Clamp(GetDistanceToCheckpoint() / levelGenerator.LevelWidth, 0f, 1f);
        sensor.AddObservation(normalisedDistance);

        // normalised jumps remaining
        sensor.AddObservation(baseBehaviour.JumpsRemaining / baseBehaviour.MaxJumps);

        if(baseBehaviour.IsInvincible) {
            sensor.AddObservation(1f);
        }
        else {
            sensor.AddObservation(0f);
        }
    }

    public override void OnActionReceived(ActionBuffers actions) {
        // a continuous action is used to represent the direction of the agent
        agentDirection = Mathf.Clamp(actions.ContinuousActions[ 0 ] * 0.5f, -1f, 1f);
        // apply movement
        baseBehaviour.MoveInput(agentDirection);
        //Debug.Log("move input: " + agentDirection);

        // a discrete action with a branch size of 2 is used to represent the agent's
        // jumping state
        // 0 not jumping, 1, jumping
        int jumpInput = actions.DiscreteActions[ 0 ];
        bool isJumping;

        if(jumpInput == 1) {
            // encourage the agent to only jump when necessary
            isJumping = true;
        }
        else {
            isJumping = false;
        }


        // handle jumping
        if(isJumping && !didJump) {
            // hold input (long jump)
            baseBehaviour.JumpInput(true);
            didJump = true;

            // encourage the agent to only jump when necessary
            AddReward(jumpPenalty);
        }
        else if(!isJumping && didJump) {
            // tap input (short jump)
            baseBehaviour.JumpInput(false);
            didJump = false;
        }

        // rewards and penalties
        //penalise agent by a small amount to promote faster decision making
        AddReward(timePenalty);

        // penalise the agent for moving backwards
        float currentX = transform.position.x;
        if(currentX < lastXPosition) {
            float distBackTracked = lastXPosition - currentX;
            AddReward(backwardPenalty * distBackTracked);
        }

        // reward agent for large forward moveement
        if(agentDirection > 0.1) {
            AddReward(movementReward);
        }
    }

    public override void Heuristic(in ActionBuffers actionsOut) {
        Debug.Log("using heuristics");

        var continuousActions = actionsOut.ContinuousActions;
        var discreteActions = actionsOut.DiscreteActions;

        float moveInput = Input.GetAxis("Horizontal");
        continuousActions[ 0 ] = moveInput;

        if(Input.GetKeyDown(KeyCode.Space)) {
            Debug.Log("jumping");

            discreteActions[ 0 ] = 1;
        }

        bool isJumpPressed = Input.GetKey(KeyCode.Space);
        discreteActions[ 0 ] = isJumpPressed ? 1 : 0;
    }

    private void CheckGroundBelow() {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 1.5f);
        bool isOverSpike = hit.collider != null && hit.collider.CompareTag("Obstacle");

        // Detect transition from over spike to not over spike
        if(wasOverSpike && !isOverSpike && !baseBehaviour.IsGrounded) {
            // Agent was over spike and now is not, while in air = successful jump
            AddReward(successfulJumpReward);
            Debug.Log("successful jump");
        }

        wasOverSpike = isOverSpike;
    }

    int GetTileType(GameObject obj) {
        if(obj.CompareTag("Obstacle")) {
            Debug.Log("Spike hit");
            return 1;
        }
        else if(obj.CompareTag("Checkpoint")) {
            Debug.Log("Checkpoint hit");
            return 2;
        }
        else {
            Debug.Log("Ground + other hit");
            return 0;
        }
    }

    void OnCoinCollected(int amount) {
        agentScore += amount;
        Debug.Log("agent's score: " + agentScore);

        // reward agent for collecting coins
        float reward = amount * coinReward;
        AddReward(reward);
    }

    void OnAgentDeath() {
        isDead = true;
        Debug.Log("Agent died");
        AddReward(deathPenalty);
        EndEpisode();
    }
    void OnFallOffMap() {
        isDead = true;
        Debug.Log("agent fell off map");
        AddReward(fallPenalty);
        EndEpisode();
    }

    public void ReachCheckpoint(int checkpointNum) {
        if(checkpointNum > lastCheckpoint) {
            float reward = checkpointReward + (checkpointNum * 0.5f);
            AddReward(reward);

            lastCheckpoint = checkpointNum;
            Debug.Log("agent hit checkpoint and got " + reward);
        }
    }

    float GetDistanceToCheckpoint() {
        GameObject nextCheckpoint = GameObject.Find($"Checkpoint_{lastCheckpoint + 1}");

        if(nextCheckpoint != null && nextCheckpoint.activeInHierarchy) {
            return Vector2.Distance(transform.position, nextCheckpoint.transform.position);
        }

        return maxCheckpointDistance;
    }

    void OnCollisionEnter2D(Collision2D collision) {
        if(collision.gameObject.CompareTag("Obstacle")) {
            // penalise agent for touching spike
            if(!baseBehaviour.IsInvincible) {
                AddReward(obstaclePenalty);
            }

            baseBehaviour.TakeDamage(1);
            // start tracking time agent spends on spike
            isOnSpike = true;
            obstacleContactTimer = Time.time;
        }
    }

    void OnCollisionStay2D(Collision2D collision) {
        if(collision.gameObject.CompareTag("Obstacle")) {
            if(isOnSpike) {
                // penalise agent for each second they stay on the spike
                float penalty = obstacleContactPenalty * Time.deltaTime;
                AddReward(penalty);

                // end episode if agent stands on spikes for too long
                if(Time.time - obstacleContactTimer > maxObstacleStandingTime) {
                    AddReward(deathPenalty);
                    EndEpisode();
                }
            }
        }
    }

    void OnCollisionExit2D(Collision2D collision) {
        if(collision.gameObject.CompareTag("Obstacle")) {
            isOnSpike = false;
        }
    }
}