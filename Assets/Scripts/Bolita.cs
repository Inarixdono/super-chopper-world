using UnityEngine;

public class Bolita : MonoBehaviour
{
    public float raisedHeight = 1.8f;
    public float hiddenTime = 1.5f;
    public float risenTime = 1.5f;
    public float moveDuration = 0.5f;

    public Sprite[] frames;
    public float frameDuration = 0.12f;

    private Vector3 hiddenPosition;
    private Vector3 raisedPosition;
    private float cycleTimer;
    private SpriteRenderer spriteRenderer;
    private float frameTimer;
    private int frameIndex;

    private void Start()
    {
        hiddenPosition = transform.position;
        raisedPosition = transform.position + Vector3.up * raisedHeight;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        Animate();

        float fullCycle = hiddenTime + moveDuration + risenTime + moveDuration;
        cycleTimer += Time.deltaTime;
        if (cycleTimer > fullCycle)
        {
            cycleTimer -= fullCycle;
        }

        float t = cycleTimer;

        if (t < hiddenTime)
        {
            transform.position = hiddenPosition;
        }
        else if (t < hiddenTime + moveDuration)
        {
            float phase = (t - hiddenTime) / moveDuration;
            transform.position = Vector3.Lerp(hiddenPosition, raisedPosition, phase);
        }
        else if (t < hiddenTime + moveDuration + risenTime)
        {
            transform.position = raisedPosition;
        }
        else
        {
            float phase = (t - hiddenTime - moveDuration - risenTime) / moveDuration;
            transform.position = Vector3.Lerp(raisedPosition, hiddenPosition, phase);
        }
    }

    private void Animate()
    {
        if (spriteRenderer == null || frames == null || frames.Length == 0)
        {
            return;
        }

        frameTimer += Time.deltaTime;
        if (frameTimer >= frameDuration)
        {
            frameTimer = 0f;
            frameIndex = (frameIndex + 1) % frames.Length;
            spriteRenderer.sprite = frames[frameIndex];
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.PlayerDied();
        }
    }
}
