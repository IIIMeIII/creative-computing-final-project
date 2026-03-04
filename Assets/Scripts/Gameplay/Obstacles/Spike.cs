using UnityEngine;
using UnityEngine.SceneManagement;

public class Spike : Enemy {
    public GameObject player;

    public void OnCollisionEnter2D(Collision2D collision) {
        Kill(player);
    }
    
    public override void Kill(GameObject target) {
        target.SetActive(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); 
    }
}