using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BossController : MonoBehaviour
{
    public int maxHits = 3;
    public float jumpInterval = 2f;
    public float jumpForce = 15f;
    public float horizontalJumpSpeed = 6.5f;
    public float hurtDuration = 1.2f;
    public float topHitThreshold = 0.8f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.25f;
    public LayerMask groundLayer;

    public Sprite idleSprite;
    public Sprite jumpSprite;
    public Sprite stunSprite;
    public Sprite deadSprite;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Transform player;
    private int hitsTaken;
    private float jumpTimer;
    private bool invulnerable;
    private float hurtTimer;
    private bool defeated;
    private bool grounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        var playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    private void Update()
    {
        if (invulnerable && !defeated)
        {
            hurtTimer -= Time.deltaTime;
            if (hurtTimer <= 0f)
            {
                EndHurt();
            }
        }

        UpdateSprite();
    }

    private void UpdateSprite()
    {
        if (spriteRenderer == null)
        {
            return;
        }

        Sprite target;
        if (defeated)
        {
            target = deadSprite;
        }
        else if (invulnerable)
        {
            target = stunSprite;
        }
        else if (!grounded)
        {
            target = jumpSprite;
        }
        else
        {
            target = idleSprite;
        }

        if (target != null)
        {
            spriteRenderer.sprite = target;
        }

        if (player != null && !defeated && !invulnerable && Mathf.Abs(player.position.x - transform.position.x) > 0.05f)
        {
            spriteRenderer.flipX = player.position.x < transform.position.x;
        }
    }

    private void FixedUpdate()
    {
        if (defeated)
        {
            return;
        }

        if (invulnerable)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        grounded = groundCheck != null && Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        if (!grounded)
        {
            return;
        }

        jumpTimer += Time.fixedDeltaTime;
        if (jumpTimer >= jumpInterval)
        {
            jumpTimer = 0f;
            Jump();
        }
    }

    private void Jump()
    {
        float direction = 0f;
        if (player != null)
        {
            direction = Mathf.Sign(player.position.x - transform.position.x);
        }

        rb.linearVelocity = new Vector2(direction * horizontalJumpSpeed, jumpForce);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (defeated || !collision.collider.CompareTag("Player"))
        {
            return;
        }

        var playerRb = collision.collider.attachedRigidbody;
        var playerController = collision.collider.GetComponent<PlayerController>();

        bool falling = playerRb != null && playerRb.linearVelocity.y <= 0.5f;
        bool fromAbove = collision.collider.transform.position.y > transform.position.y + topHitThreshold;

        if (falling && fromAbove)
        {
            if (!invulnerable)
            {
                TakeHit();
                if (playerController != null)
                {
                    playerController.Bounce();
                }
            }

            return;
        }

        if (!invulnerable)
        {
            GameManager.Instance.PlayerDied();
        }
    }

    private void TakeHit()
    {
        hitsTaken++;
        if (hitsTaken >= maxHits)
        {
            Defeat();
            return;
        }

        BeginHurt();
    }

    private void BeginHurt()
    {
        invulnerable = true;
        hurtTimer = hurtDuration;
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
    }

    private void EndHurt()
    {
        invulnerable = false;
    }

    private void Defeat()
    {
        defeated = true;
        invulnerable = true;
        rb.linearVelocity = Vector2.zero;
        GameManager.Instance.LevelComplete();
        Destroy(gameObject, 0.3f);
    }
}
