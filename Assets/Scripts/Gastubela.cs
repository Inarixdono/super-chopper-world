using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Gastubela : MonoBehaviour
{
    public float activationDistance = 7f;
    public float dashInterval = 1f;
    public float dashDistance = 1.2f;
    public float dashDuration = 0.15f;
    public float swayAmplitude = 0.4f;
    public float swayFrequency = 2f;
    public float hoverAmplitude = 0.25f;
    public float hoverFrequency = 2f;
    public float topHitThreshold = 0.3f;

    public Sprite normalSprite;
    public Sprite attackSprite;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Transform player;
    private Vector2 center;
    private float dashTimer;
    private float swayPhase;
    private float hoverPhase;
    private bool dashing;
    private float dashElapsed;
    private Vector2 dashStartCenter;
    private Vector2 dashTargetCenter;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    private void Start()
    {
        var playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }

        center = rb.position;
    }

    private void FixedUpdate()
    {
        hoverPhase += Time.fixedDeltaTime * hoverFrequency;
        float offsetY = Mathf.Sin(hoverPhase) * hoverAmplitude;

        bool inRange = PlayerInRange();

        if (dashing)
        {
            dashElapsed += Time.fixedDeltaTime;
            float t = Mathf.Clamp01(dashElapsed / dashDuration);
            center = Vector2.Lerp(dashStartCenter, dashTargetCenter, t);
            if (t >= 1f)
            {
                dashing = false;
            }
        }
        else if (inRange)
        {
            dashTimer += Time.fixedDeltaTime;
            if (dashTimer >= dashInterval)
            {
                dashTimer = 0f;
                StartDash();
            }
        }
        else
        {
            dashTimer = 0f;
        }

        float offsetX = 0f;
        if (inRange || dashing)
        {
            swayPhase += Time.fixedDeltaTime * swayFrequency;
            offsetX = Mathf.Sin(swayPhase) * swayAmplitude;
        }

        rb.MovePosition(center + new Vector2(offsetX, offsetY));

        UpdateSprite();
    }

    private void UpdateSprite()
    {
        if (spriteRenderer != null)
        {
            Sprite target = dashing ? attackSprite : normalSprite;
            if (target != null)
            {
                spriteRenderer.sprite = target;
            }
        }

        if (spriteRenderer != null && player != null && Mathf.Abs(player.position.x - rb.position.x) > 0.05f)
        {
            spriteRenderer.flipX = player.position.x < rb.position.x;
        }
    }

    private bool PlayerInRange()
    {
        if (player == null)
        {
            return false;
        }

        return Mathf.Abs(player.position.x - center.x) <= activationDistance;
    }

    private void StartDash()
    {
        float direction = 0f;
        if (player != null)
        {
            direction = Mathf.Sign(player.position.x - center.x);
        }

        dashStartCenter = center;
        dashTargetCenter = center + new Vector2(direction * dashDistance, 0f);
        dashElapsed = 0f;
        dashing = true;
    }

    public void Stomp()
    {
        Destroy(gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Player"))
        {
            return;
        }

        var playerRb = collision.collider.attachedRigidbody;
        var playerController = collision.collider.GetComponent<PlayerController>();

        bool falling = playerRb != null && playerRb.linearVelocity.y <= 0.5f;
        bool fromAbove = collision.collider.transform.position.y > transform.position.y + topHitThreshold;

        if (falling && fromAbove)
        {
            if (playerController != null)
            {
                playerController.Bounce();
            }

            Stomp();
            return;
        }

        GameManager.Instance.PlayerDied();
    }
}
