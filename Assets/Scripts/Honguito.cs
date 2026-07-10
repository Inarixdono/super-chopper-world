using UnityEngine;

public class Honguito : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float patrolDistance = 3f;
    public LayerMask obstacleLayer;
    public float wallCheckDistance = 0.15f;
    public Sprite normalSprite;
    public Sprite deadSprite;
    public float deathLingerTime = 0.4f;

    private Vector3 startPosition;
    private int direction = -1;
    private BoxCollider2D box;
    private SpriteRenderer spriteRenderer;
    private bool dead;

    private void Start()
    {
        startPosition = transform.position;
        box = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null && normalSprite != null)
        {
            spriteRenderer.sprite = normalSprite;
        }
    }

    private void Update()
    {
        if (dead)
        {
            return;
        }

        if (HitsWall() || ReachedPatrolLimit())
        {
            direction = -direction;
        }

        transform.position += Vector3.right * direction * moveSpeed * Time.deltaTime;

        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = direction > 0;
        }
    }

    private bool ReachedPatrolLimit()
    {
        if (direction < 0 && transform.position.x <= startPosition.x - patrolDistance)
        {
            return true;
        }

        if (direction > 0 && transform.position.x >= startPosition.x + patrolDistance)
        {
            return true;
        }

        return false;
    }

    private bool HitsWall()
    {
        float halfWidth = box != null ? box.bounds.extents.x : 0.5f;
        Vector2 origin = new Vector2(transform.position.x + direction * (halfWidth + 0.02f), transform.position.y);
        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.right * direction, wallCheckDistance, obstacleLayer);
        return hit.collider != null;
    }

    public void Stomp()
    {
        if (dead)
        {
            return;
        }

        dead = true;
        if (spriteRenderer != null && deadSprite != null)
        {
            spriteRenderer.sprite = deadSprite;
        }

        if (box != null)
        {
            box.enabled = false;
        }

        Destroy(gameObject, deathLingerTime);
    }
}
