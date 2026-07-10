using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public float stompBounce = 9f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.18f;
    public LayerMask groundLayer;
    public AudioClip jumpClip;


    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private float horizontalInput;
    private bool jumpQueued;
    private bool isGrounded;
    private bool isDead;
    private AudioSource sfxSource;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.spatialBlend = 0f;

        if (animator != null)
        {
            animator.updateMode = AnimatorUpdateMode.UnscaledTime;
        }
    }

    private void Update()
    {
        if (isDead)
        {
            return;
        }

        var keyboard = Keyboard.current;
        horizontalInput = 0f;

        if (keyboard != null)
        {
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
            {
                horizontalInput = -1f;
            }

            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
            {
                horizontalInput = 1f;
            }

            if (keyboard.spaceKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame)
            {
                jumpQueued = true;
            }
        }

        isGrounded = groundCheck != null && Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        UpdateAnimation();
    }

    private void UpdateAnimation()
    {
        if (horizontalInput != 0f && spriteRenderer != null)
        {
            spriteRenderer.flipX = horizontalInput < 0f;
        }

        if (animator != null)
        {
            animator.SetFloat("speed", Mathf.Abs(horizontalInput));
            animator.SetBool("grounded", isGrounded);
        }
    }

    private void FixedUpdate()
    {
        if (isDead)
        {
            return;
        }

        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);

        if (jumpQueued && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            if (jumpClip != null)
            {
                sfxSource.PlayOneShot(jumpClip);
            }

        }

        jumpQueued = false;
    }

    public void Bounce()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, stompBounce);
    }

    public void SetDead()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;
        horizontalInput = 0f;
        rb.linearVelocity = Vector2.zero;
        if (animator != null)
        {
            animator.SetBool("dead", true);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        var enemy = collision.collider.GetComponent<Honguito>();
        if (enemy == null)
        {
            return;
        }

        bool falling = rb.linearVelocity.y <= 0.5f;
        bool aboveEnemy = transform.position.y > enemy.transform.position.y + 0.3f;

        if (falling && aboveEnemy)
        {
            enemy.Stomp();
            Bounce();
        }
        else
        {
            GameManager.Instance.PlayerDied();
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null)
        {
            return;
        }

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
