using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : BaseBehaviour {
    int score = 0;

    void OnEnable() {
        // player listens for event
        Coin.OnCoinCollect += OnCoinCollected;
    }

    void OnDisable() {
        // player stop listening for event
        Coin.OnCoinCollect -= OnCoinCollected;
    }

    void OnCoinCollected(int amount) {
        score += amount;
        Debug.Log("player's score: " + score);
    }

    public void Move(InputAction.CallbackContext context) {
        horizontalMovement = context.ReadValue<Vector2>().x;
    }

    public void Jump(InputAction.CallbackContext context) {
        if(context.performed) {
            JumpInput(true);
        }
        else if(context.canceled) {
            JumpInput(false);
        }
    }

    // obstacle collision detection
    void OnCollisionEnter2D(Collision2D collision) {
        if(collision.gameObject.tag == "Obstacle") {
            Debug.Log("you hit an obstacle: " + collision.gameObject.name);
            TakeDamage(1);
        }
    }

    protected override void Die() {
        // currently reload scene
        var scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.name);
    }
}