using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Movement : MonoBehaviour {
    [SerializeField] protected Rigidbody2D rb2D;
    //[Header("Movement")]
    [SerializeField] protected float moveSpeed = 5.0f;
    protected float horizontalMovement;

    //[Header("Jumping")]
    [SerializeField] protected float jumpHeight = 5f;
    [SerializeField] protected int maxJumps = 2;
    protected int jumpsRemaining;
    protected bool isJumping;

    //[Header("Gravity")]
    [SerializeField] protected float baseGravity = 2f;
    [SerializeField] protected float maxFallSpeed = 5f;
    [SerializeField] protected float FallSpeedMultiplier = 1.5f;

    //[Header("GroundCheck")]
    [SerializeField] protected Transform groundCheckPos; // used to get coordinates
    [SerializeField] protected Vector2 groundCheckSize = new Vector2(0.5f, 0.5f);
    [SerializeField] protected LayerMask groundLayer;   // used to check if the player is touching anything labled as ground

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start() {
        // initialise rigidbody component
        rb2D = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    protected virtual void Update() {
        //maintain vertical velocity while changing horizontal 
        Vector2 newVelocity = new Vector2(horizontalMovement * moveSpeed, rb2D.linearVelocity.y);
        rb2D.linearVelocity = newVelocity;

        GroundCheck();
        Gravity();
        //Debug.Log(jumpsRemaining);
    }

    public virtual void MoveInput(float movementValue) {
        // movement on x axis
        horizontalMovement = movementValue;
    }

    public virtual void JumpInput(bool isPerformed) {
        // check if the player is still able to jump
        if(jumpsRemaining > 0) {
            if(isPerformed && !isJumping) {
                // hold: max jump height
                //maintain horizontal velocity while changing vertical 
                Vector2 newVelocity = new Vector2(rb2D.linearVelocity.x, jumpHeight);
                rb2D.linearVelocity = newVelocity;

                jumpsRemaining--;
                isJumping = true;
            }
            else if(!isPerformed && isJumping) {
                // tap: half jump height
                Vector2 newVelocity = new Vector2(rb2D.linearVelocity.x, jumpHeight / 2);
                rb2D.linearVelocity = newVelocity;

                jumpsRemaining--;
                isJumping = false;
            }
        }
    }

    protected virtual void Gravity() {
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

    protected virtual void GroundCheck() {
        // if the groundCheck box is overlapping the groundLayer
        if(Physics2D.OverlapBox(groundCheckPos.position, groundCheckSize, 0, groundLayer)) {
            // reset player jumps
            jumpsRemaining = maxJumps;
        }
    }

    // visual for groundCheckSize
    protected void OnDrawGizmosSelected() {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(groundCheckPos.position, groundCheckSize);
    }

    // obstacle collision detection
    protected void OnCollisionEnter2D(Collision2D collision) {
        if(collision.gameObject.tag == "Obstacle") {
            Debug.Log("you hit an obstacle: " + collision.gameObject.name);
            Die();
        }
    }

    // kill player
    protected virtual void Die() {
        // currently reload scene
        SceneManager.LoadScene("test");
    }
}