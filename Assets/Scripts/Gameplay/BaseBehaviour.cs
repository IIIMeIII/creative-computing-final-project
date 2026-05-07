using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BaseBehaviour : MonoBehaviour {
    [SerializeField] protected Rigidbody2D rb2D;

    [Header("Movement")]
    [SerializeField] protected float moveSpeed = 5.0f;
    protected float horizontalMovement;
    bool isFacingRight = true;

    [ Header("Jumping")]
    [SerializeField] protected float jumpHeight = 5f;
    [SerializeField] protected int maxJumps = 2;
    protected int jumpsRemaining;
    protected bool isJumping;
    protected bool isGrounded;

    [Header("Gravity")]
    [SerializeField] protected float baseGravity = 2f;
    [SerializeField] protected float maxFallSpeed = 5f;
    [SerializeField] protected float FallSpeedMultiplier = 1.5f;

    [Header("GroundCheck")]
    [SerializeField] protected Transform groundCheckPos; // used to get coordinates
    [SerializeField] protected Vector2 groundCheckSize = new Vector2(0.5f, 0.5f);
    [SerializeField] protected LayerMask groundLayer;   // used to check if the player is touching anything labled as ground

    [Header("Lives and Health management")]
    [SerializeField] int maxLives = 3;
    protected int currentLives;

    [SerializeField] float invincibleDuration = 2f;
    bool isInvincible = false;

    [SerializeField] HealthUI healthUI;
    SpriteRenderer spriteRenderer;

    public event Action OnDeath;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start() {
        // initialise rigidbody component
        rb2D = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        currentLives = maxLives;
        healthUI.SetLives(currentLives);
    }

    // Update is called once per frame
    protected virtual void Update() {
        //maintain vertical velocity while changing horizontal 
        Vector2 newVelocity = new Vector2(horizontalMovement * moveSpeed, rb2D.linearVelocity.y);
        rb2D.linearVelocity = newVelocity;

        GroundCheck();
        Gravity();
        //Debug.Log(jumpsRemaining);
        Flip();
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

    protected virtual void Flip() {
        if(isFacingRight && horizontalMovement < 0  || !isFacingRight && horizontalMovement > 0) {
            isFacingRight = !isFacingRight;
            Vector3 ls = transform.localScale;
            ls.x *= -1f;
            transform.localScale = ls;
        }
    }

    protected virtual void GroundCheck() {
        // if the groundCheck box is overlapping the groundLayer
        if(Physics2D.OverlapBox(groundCheckPos.position, groundCheckSize, 0, groundLayer)) {
            // reset player jumps
            jumpsRemaining = maxJumps;
            isGrounded = true;
        }
    }

    // visual for groundCheckSize
    protected void OnDrawGizmosSelected() {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(groundCheckPos.position, groundCheckSize);
    }


    private void OnTriggerEnter2D(Collider2D collision) {
        IItem item = collision.gameObject.GetComponent<IItem>();
        if(item != null) {
            item.Collect(gameObject);
        }
    }

    public void TakeDamage(int damage) {
        if(isInvincible) {
            Debug.Log("player is invincible. no damage taken");
            StartCoroutine(Invincibility());
            return;
        }

        currentLives -= damage;
        healthUI.updateLives(currentLives);
        StartCoroutine(FlashRed());

        if(currentLives < 0) {
            Die();
        }
    }
    public virtual void ResetLives() {
        currentLives = maxLives;
        isInvincible = false;
        invincibleDuration = 0f;
        healthUI.SetLives(currentLives);
    }

    // kill player/agent
    protected virtual void Die() {
        if(OnDeath != null) {
            OnDeath.Invoke();
        }
    }

    // change the sprite to red when taking damage
    IEnumerator FlashRed() {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        spriteRenderer.color = Color.white;
        isInvincible = true;
    }

    // change the sprite to green when invincible
    IEnumerator Invincibility() {
        float timer = 0f;

        while(timer < invincibleDuration) {
            spriteRenderer.color = Color.green;
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.color = Color.white;

            timer += 0.1f;
        }

        
        spriteRenderer.color = Color.white;
        isInvincible = false;
    }

    /*
     *  GETTERS
    */

    // MOVE SPEED, JUMPS REMAINING, MAX JUMPS, JUMP HEIGHT

    public float MoveSpeed {
        get {
            return moveSpeed;
        }
    }

    public int JumpsRemaining {
        get {
            return jumpsRemaining;
        }
    }

    public int MaxJumps {
        get {
            return maxJumps;
        }
    }

    public float JumpHeight {
        get {
            return jumpHeight;
        }
    }

    public bool IsJumping {
        get {
            return isJumping;
        }
    }
    public bool IsGrounded {
        get {
            return isGrounded;
        }
    }

    public int MaxLives {
        get {
            return maxLives;
        }
    }

    public int CurrentLives {
        get {
            return currentLives;
        }
    }

    public float InvincibleDuration {
        get {
            return invincibleDuration;
        }
    }

    public bool IsInvincible {
        get {
            return isInvincible;
        }
    }
}