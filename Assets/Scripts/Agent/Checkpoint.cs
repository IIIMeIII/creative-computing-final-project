using UnityEngine;

public class Checkpoint : MonoBehaviour {
    bool checkpointHit = false;
    public int checkpointIndex;

    private void OnTriggerEnter2D(Collider2D collision) {
        // checkpoint cannot be activated again
        if(checkpointHit) {
            return;
        }

        // only the agent should be able to activate checkpoints
        AgentBehaviour agent = collision.GetComponent<AgentBehaviour>();

        if(agent != null) {
            Debug.Log("hit checkpoint");
            checkpointHit = true;
            agent.ReachCheckpoint(checkpointIndex);
        }
    }
}