using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour {
    [SerializeField] Rigidbody2D rb2D;
    [Header("Movement")]
    [SerializeField] float moveSpeed = 5.0f;
    float horizontalMovement;

    [Header("Jumping")]
    [SerializeField] float jumpHeight = 5f;
    [SerializeField] int maxJumps = 2;
    int jumpsRemaining;

    [Header("Gravity")]
    [SerializeField] float baseGravity = 2f;
    [SerializeField] float maxFallSpeed = 5f;
    [SerializeField] float FallSpeedMultiplier = 1.5f;

    [Header("GroundCheck")]
    [SerializeField] Transform groundCheckPos; // used to get coordinates
    [SerializeField] Vector2 groundCheckSize = new Vector2(0.5f, 0.5f);
    [SerializeField] LayerMask groundLayer;   // used to check if the player is touching anything labled as ground

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        // initialise rigidbody component
        rb2D = GetComponent<Rigidbody2D>();
    }

    private void Gravity() {
        // when the player jumps
        if(rb2D.linearVelocity.y < 0) {
            // player falls at an increasing rate
            rb2D.gravityScale = baseGravity * FallSpeedMultiplier;
            // cap fall speed
            Vector2 newVelocity = new Vector2(rb2D.linearVelocity.x, Mathf.Max(rb2D.linearVelocity.y, -maxFallSpeed));
            rb2D.linearVelocity = newVelocity;
        }
        else {
            // reset gravity 
            rb2D.gravityScale = baseGravity;
        }
    }

    // Update is called once per frame
    void Update() {
        //maintain vertical velocity while changing horizontal 
        Vector2 newVelocity = new Vector2(horizontalMovement * moveSpeed, rb2D.linearVelocity.y);
        rb2D.linearVelocity = newVelocity;

        GroundCheck();
        Gravity();
        //Debug.Log(jumpsRemaining);

    }

    public void Move(InputAction.CallbackContext context) {
        // movement on x axis
        horizontalMovement = context.ReadValue<Vector2>().x;
    }

    private void GroundCheck() {
        // if the groundCheck box is overlapping the groundLayer
        if(Physics2D.OverlapBox(groundCheckPos.position, groundCheckSize, 0, groundLayer)) {
            // reset player jumps
            jumpsRemaining = maxJumps;
        }
    }

    public void Jump(InputAction.CallbackContext context) {
        // check if the player is still able to jump
        if(jumpsRemaining > 0) {
            // hold: max jump height
            if(context.performed) {
                //maintain horizontal velocity while changing vertical 
                Vector2 newVelocity = new Vector2(rb2D.linearVelocity.x, jumpHeight);
                rb2D.linearVelocity = newVelocity;

                jumpsRemaining--;
            }
            // tap: half jump height
            else if(context.canceled) {
                Vector2 newVelocity = new Vector2(rb2D.linearVelocity.x, jumpHeight / 2);
                rb2D.linearVelocity = newVelocity;

                jumpsRemaining--;
            }
        }
    }

    // visual for groundCheckSize
    private void OnDrawGizmosSelected() {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(groundCheckPos.position, groundCheckSize);
    }

    // obstacle collision detection
    private void OnCollisionEnter2D(Collision2D collision) {
        if(collision.gameObject.tag == "Obstacle") {
            Debug.Log("you hit an obstacle: " + collision.gameObject.name);
            Die();
        }
    }

    // kill player
    private void Die() {
        // currently reload scene
        SceneManager.LoadScene("test");
    }
}