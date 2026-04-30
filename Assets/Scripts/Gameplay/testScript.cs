using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;

public class testScript : Agent {
    public override void OnActionReceived(ActionBuffers actions) {
        Debug.Log(actions.ContinuousActions[ 0 ]);
    }
}