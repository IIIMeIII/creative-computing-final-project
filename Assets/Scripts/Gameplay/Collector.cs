using UnityEngine;

public class Collector : MonoBehaviour {
    private void OnTriggerEnter2D(Collider2D collision) {
        Item coin = collision.GetComponent<Item>();
        if(coin != null) {
            coin.Collect();
            ScoreManager.instance.AddPoint();
        }
    }
}
