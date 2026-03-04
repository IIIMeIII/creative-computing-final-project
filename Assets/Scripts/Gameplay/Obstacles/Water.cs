using UnityEngine;
using UnityEngine.SceneManagement;

public class Water : Enemy {
    public GameObject player;

    public void OnTriggerEnter2D(Collider2D collision) {
        Kill(player);
    }

    public override void Kill(GameObject target) {
        target.SetActive(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}