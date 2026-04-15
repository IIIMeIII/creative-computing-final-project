using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;

[RequireComponent(typeof(Movement))]
[RequireComponent(typeof(Rigidbody2D))]
public class AgentBehaviour : Agent {
    [SerializeField] Movement movement; // basic movement functions
    [SerializeField] Rigidbody2D rb2D;

    void Start() {
        movement = GetComponent<Movement>();
        rb2D = GetComponent<Rigidbody2D>();
    }

    public override void OnActionReceived(ActionBuffers actions) {
        Debug.Log(actions.ContinuousActions[ 0 ]);
    }
}