using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using System;

[RequireComponent(typeof(Movement))]
[RequireComponent(typeof(Rigidbody2D))]
public class AgentBehaviour : Agent {
    [Header("Required Components")]
    [SerializeField] Movement movement; // basic movement functions
    [SerializeField] Rigidbody2D rb2D;
    [SerializeField] GameObject player;

    [Header("Raycasting")]
    [SerializeField] float rayLength = 6f;

    void Start() {
        movement = GetComponent<Movement>();
        rb2D = GetComponent<Rigidbody2D>();
    }

    public override void CollectObservations(VectorSensor sensor) {
        sensor.AddObservation(transform.position);  // position of agent
        sensor.AddObservation(player.transform.position);   // position of player

        /*
            Raycast Observations
            will be used to determine what tiles the agent is interacting with
            trying down and foward rays first
        */

        RaycastHit2D forwardHit = Physics2D.Raycast(transform.position, Vector2.right, rayLength);
        RaycastHit2D downHit = Physics2D.Raycast(transform.position, Vector2.down, rayLength);

        // if the ray has has hit an object with a collider
        if(forwardHit.collider != null) {
            // observe distance from object
            sensor.AddObservation(forwardHit.distance / rayLength);
            // observe the type of object it is
            sensor.AddObservation(GetTileType(forwardHit.collider.gameObject));
        }
        else {
            // observe nothing
            sensor.AddObservation(1f);  // max distance (no hit from ray)
            sensor.AddObservation(0f);  // no tile type
        }
        Debug.DrawRay(transform.position, Vector2.right * 1.5f, Color.pink);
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

    //DO RAYCAST FUNCTION 
    /*
     // if the ray has has hit an object with a collider
        if(forwardHit.collider != null) {
            // observe distance from object
            sensor.AddObservation(forwardHit.distance / rayLength);
            // observe the type of object it is
            sensor.AddObservation(GetTileType(forwardHit.collider.gameObject));
        }
        else {
            // observe nothing
            sensor.AddObservation(1f);  // max distance (no hit from ray)
            sensor.AddObservation(0f);  // no tile type
        }
        Debug.DrawRay(transform.position, Vector2.right * 1.5f, Color.pink);
    */
}