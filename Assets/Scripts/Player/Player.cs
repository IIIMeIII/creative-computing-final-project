using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : Movement {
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
            Die();
        }
    }

    // kill player
    void Die() {
        // currently reload scene
        SceneManager.LoadScene("test");
    }
}