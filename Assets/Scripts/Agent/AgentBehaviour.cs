
using System.Collections.Generic;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;

[RequireComponent(typeof(BaseBehaviour))]
public class AgentBehaviour : Agent {
    [Header("Required Components")]
    [SerializeField] BaseBehaviour baseBehaviour; // base functions and variables
    [SerializeField] LevelGenerator levelGenerator; // level generator variables
    [SerializeField] Rigidbody2D rb2D;
    Animator animator;

    [Header("Agent Rewards & Penalties")]
    [Header("Movement")]
    [SerializeField] float maxObstacleStandingTime = 2f;
    [SerializeField] float maxStillTime = 1.5f;
    [SerializeField] float stillThreshold = 0.1f;
    [SerializeField] float movementReward = 0.02f;
    [SerializeField] float successfulJumpReward = 0.3f;
    [SerializeField] float jumpBonus = 1.2f;
    [SerializeField] float jumpPenalty = -0.002f;
    [SerializeField] float hesitationPenalty = -0.08f;
    [SerializeField] float backwardPenalty = -0.03f;

    [Header("Obstacles & Collectables")]
    [SerializeField] float checkpointReward = 1f;
    [SerializeField] float coinReward = 0.1f;
    [SerializeField] float obstacleBonusClear = 0.1f;

    [SerializeField] float obstaclePenalty = -0.75f;
    [SerializeField] float obstacleContactPenalty = -0.8f;

    [Header("Death")]
    [SerializeField] float deathPenalty = -5f;

    [Header("Other")]
    [SerializeField] Vector2 startPosition;
    [SerializeField] float maxEpisodeTime = 90; // max length of an episode in seconds

    int lastCheckpoint = -1;

    float agentDirection;
    float maxCheckpointDistance;
    float lastXPosition;
    float stillTimer = 0f;
    float obstacleContactTimer = 0f;
    int spikesCleared = 0;
    private float episodeStartTime;

    bool wasOverSpike = false;
    bool isOnSpike = false;
    bool didJump = false;

    private Dictionary<int, GameObject> cachedCheckpoints = new Dictionary<int, GameObject>();

    new void Awake() {
        base.Awake();
        baseBehaviour = GetComponent<BaseBehaviour>();
        rb2D = GetComponent<Rigidbody2D>();
        // find level generator script on existing game object (in this case "Manager")
        levelGenerator = FindFirstObjectByType<LevelGenerator>(FindObjectsInactive.Include);
        animator = GetComponent<Animator>();
        CacheAllCheckpoints();

        maxCheckpointDistance = levelGenerator.LevelWidth;
    }

    void Update() {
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

        // check if the time limit is activated by the curriculum
        bool timeLimitActive = levelGenerator != null && levelGenerator.timeLimitEnabled > 0.5f;
        // force episode to end if it goes on for too long
        if(timeLimitActive && Time.time - episodeStartTime > maxEpisodeTime) {
            Debug.Log("episode ended due to step limit.");
            EndEpisode();
        }

        animator.SetFloat("yVelocity", rb2D.linearVelocityY);
        animator.SetFloat("magnitude", rb2D.linearVelocity.magnitude);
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
        episodeStartTime = Time.time;
        // reset agent
        lastCheckpoint = -1;
        agentDirection = 0;
        spikesCleared = 0;
        obstacleContactTimer = 0f;
        stillTimer = 0f;
        baseBehaviour.ResetLives();

        isOnSpike = false;
        wasOverSpike = false;
        didJump = false;

        transform.position = startPosition;
        lastXPosition = transform.position.x;

        if(baseBehaviour != null) {
            baseBehaviour.MoveInput(0f);
        }
    }


    void Start() {
        CacheAllCheckpoints();
    }

    public override void CollectObservations(VectorSensor sensor) {
        /*
         * Raycast Observations:
         * will be used to determine what tiles the agent is interacting with
         * trying down and foward rays first
         * 
         * HANDLED WITH THE RayPerceptionSensor2D COMPONENT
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
            Debug.LogWarning($"LevelWidth was {levelGenerator.LevelWidth}, using fallback observation");

            sensor.AddObservation(0f);
            sensor.AddObservation(0f);
        }

        // normalised agent velocity
        sensor.AddObservation(rb2D.linearVelocity.x / baseBehaviour.MoveSpeed);
        sensor.AddObservation(rb2D.linearVelocity.y / baseBehaviour.JumpHeight);

        // normalised distance to checkpoint
        if(levelGenerator.LevelWidth > 0) {
            float normalisedDistance = Mathf.Clamp(GetDistanceToCheckpoint() / levelGenerator.LevelWidth, 0f, 1f);
            sensor.AddObservation(normalisedDistance);
        }
        else {
            // if levelWidth is zero
            sensor.AddObservation(0f);
            Debug.LogWarning($"LevelWidth was {levelGenerator.LevelWidth}, using fallback observation");
        }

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
            animator.SetTrigger("jump");
            // encourage the agent to only jump when necessary
            AddReward(jumpPenalty);
        }
        else if(!isJumping && didJump) {
            // tap input (short jump)
            baseBehaviour.JumpInput(false);
            didJump = false;
            animator.SetTrigger("jump");
        }

        // rewards and penalties

        // penalise the agent for moving backwards
        float currentX = transform.position.x;
        if(currentX < lastXPosition - 0.1f) {
            AddReward(backwardPenalty * (lastXPosition - currentX));
        }

        // reward agent for forward movement
        if(currentX > lastXPosition + 0.1f) {
            AddReward(movementReward * (currentX - lastXPosition));
        }
    }

    public override void Heuristic(in ActionBuffers actionsOut) {
        Debug.Log("using heuristics");

        var continuousActions = actionsOut.ContinuousActions;
        var discreteActions = actionsOut.DiscreteActions;

        float moveInput = Input.GetAxis("Horizontal");
        continuousActions[ 0 ] = moveInput;

        bool isJumpPressed = Input.GetKey(KeyCode.Space);
        discreteActions[ 0 ] = isJumpPressed ? 1 : 0;
    }

    private void CheckGroundBelow() {
        // raycast down to see what's below the agent
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 1.5f);
        bool isOverSpike = hit.collider != null && hit.collider.CompareTag("Obstacle");

        // y position the raycast hit the spike
        float spikeHeight = hit.point.y;

        // reward agent for successfully jumping over the spikes below 
        if(wasOverSpike && !isOverSpike && !baseBehaviour.IsGrounded) {
            spikesCleared++;

            // height above spike
            float heightAboveSpike = transform.position.y - spikeHeight;
            Debug.Log("height over spike: " + heightAboveSpike);

            if(heightAboveSpike > 0.8) {
                AddReward(successfulJumpReward * jumpBonus);
                Debug.Log("very successful jump");
            }
            else {
                AddReward(successfulJumpReward);
                Debug.Log("successful jump");
            }

            // reward agent for jumping over multiple spikes 
            if(spikesCleared >= 2) {
                float bonusReward = obstacleBonusClear * spikesCleared;
                AddReward(bonusReward);
            }
        }

        wasOverSpike = isOverSpike;
    }

    void OnCoinCollected(int amount, GameObject collector) {
        if(collector == gameObject) {
            // reward agent for collecting coins
            float reward = amount * coinReward;
            AddReward(reward);
        }
    }

    void OnAgentDeath() {
        Debug.Log("Agent died");
        AddReward(deathPenalty);
        EndEpisode();
    }

    public void ReachCheckpoint(int checkpointNum) {
        // reward agent for reaching checkpoint
        if(checkpointNum > lastCheckpoint) {
            float reward = checkpointReward + (checkpointNum * 0.5f);
            AddReward(reward);

            lastCheckpoint = checkpointNum;
            Debug.Log("agent hit checkpoint and got " + reward);
        }
    }

    void CacheAllCheckpoints() {
        cachedCheckpoints.Clear();
        GameObject[] allCheckpoints = GameObject.FindGameObjectsWithTag("Checkpoint");
        foreach(GameObject cp in allCheckpoints) {
            Checkpoint script = cp.GetComponent<Checkpoint>();
            if(script != null && cp.activeInHierarchy) {
                cachedCheckpoints[ script.checkpointIndex ] = cp;
            }
        }

    }
    float GetDistanceToCheckpoint() {
        // delay if the scene hasn't been loaded
        if(!gameObject.scene.isLoaded || Time.frameCount < 5) {
            return maxCheckpointDistance;
        }

        if(cachedCheckpoints.TryGetValue(lastCheckpoint + 1, out GameObject nextCheckpoint)) {
            if(nextCheckpoint != null && nextCheckpoint.activeInHierarchy) {
                return Vector2.Distance(transform.position, nextCheckpoint.transform.position);
            }

        }
        return maxCheckpointDistance;
    }

    void OnCollisionEnter2D(Collision2D collision) {
        if(collision.gameObject.CompareTag("Obstacle")) {
            // penalise agent for touching spike
            baseBehaviour.TakeDamage(1);
            AddReward(obstaclePenalty);

            isOnSpike = true;
            spikesCleared = 0;
            // start tracking time agent spends on spike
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