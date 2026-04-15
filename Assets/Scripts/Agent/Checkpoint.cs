using System.Collections.Generic;
using UnityEngine;

public class Checkpoint : MonoBehaviour {
    public bool checkpointHit = false;
    public List<GameObject> checkpoints;

    private void OnTriggerEnter2D(Collider2D collision) {
        Debug.Log("hit checkpoint");
        checkpointHit = true;
    }
}