using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using System;

[RequireComponent(typeof(BaseBehaviour))]
[RequireComponent(typeof(Rigidbody2D))]
public class AgentBehaviour : Agent {
    [Header("Required Components")]
    [SerializeField] BaseBehaviour movement; // basic movement functions
    [SerializeField] LevelGenerator levelGenerator; // level generator variables
    [SerializeField] Rigidbody2D rb2D;
    [SerializeField] GameObject player;

    [Header("Raycasting")]
    [SerializeField] float rayLength = 6f;
    [SerializeField] bool debugRays = true;

    void Start() {
        movement = GetComponent<BaseBehaviour>();
        rb2D = GetComponent<Rigidbody2D>();
        // find level generator script on existing game object (in this case "Manager")
        levelGenerator = FindFirstObjectByType<LevelGenerator>();
    }

    public override void CollectObservations(VectorSensor sensor) {
        /*
         * Raycast Observations:
         * will be used to determine what tiles the agent is interacting with
         * trying down and foward rays first
        */

        CreateRaycastObservation(sensor, Vector2.right, debugRays); // raycast forward
        CreateRaycastObservation(sensor, Vector2.down, debugRays);  // raycast down

        /*
         * Vector Observations:
         * will be used to observe the agent's position
         * the agent's current velocity
         * the agent's distance from the next checkpoint
         * whether or not the agent is jumping
         * number of jumps remaining
         * MAYBE the player's position
        */

        // normalised agent position
        Vector3 normalisedAgentPos = new Vector3(transform.position.x / levelGenerator.LevelWidth, transform.position.y / levelGenerator.LevelHeight, 0);
        sensor.AddObservation(normalisedAgentPos);
        
        // normalised agent velocity
        //sensor.AddObservation(rb2D.linearVelocity.x / movement.moveSpeed);
    }

    public override void OnActionReceived(ActionBuffers actions) {
        Debug.Log(actions.ContinuousActions[ 0 ]);
    }

    private int GetTileType(GameObject obj) {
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

    void CreateRaycastObservation(VectorSensor sensor, Vector2 direction, bool showRays) {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, rayLength);

        // if the ray has has hit an object with a collider
        if(hit.collider != null) {
            // observe distance from object
            sensor.AddObservation(hit.distance / rayLength);
            // observe the type of object it is
            sensor.AddObservation(GetTileType(hit.collider.gameObject));
        }
        else {
            // observe nothing
            sensor.AddObservation(1f);  // max distance (no hit from ray)
            sensor.AddObservation(0f);  // no tile type
        }

        if(showRays) {
            Debug.DrawRay(transform.position, direction * 1.5f, Color.pink);
        }
    }
}