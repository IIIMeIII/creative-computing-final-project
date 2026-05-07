using UnityEngine;
using UnityEngine.InputSystem;

public class Player : BaseBehaviour {
    Vector2 startPosition = new Vector2(-10, 17);
    Animator animator;

    void Awake() {
        animator = GetComponent<Animator>();
    }

    new void Update() {
        base.Update();
        animator.SetFloat("yVelocity", rb2D.linearVelocityY);
        animator.SetFloat("magnitude", rb2D.linearVelocity.magnitude);
    }

    public void Move(InputAction.CallbackContext context) {
        horizontalMovement = context.ReadValue<Vector2>().x;
    }

    public void Jump(InputAction.CallbackContext context) {
        if(context.performed) {
            JumpInput(true);
            animator.SetTrigger("jump");
        }
        else if(context.canceled) {
            JumpInput(false);
            animator.SetTrigger("jump");
        }
    }

    // obstacle collision detection
    void OnCollisionEnter2D(Collision2D collision) {
        if(collision.gameObject.tag == "Obstacle") {
            Debug.Log("you hit an obstacle: " + collision.gameObject.name);
            TakeDamage(1);

            if(!IsInvincible) {
                SoundEffectManager.Play("PlayerHit");
            }
        }
    }

    protected override void Die() {
        // put player back to the start
        transform.position = startPosition;
        ResetLives();
    }
}