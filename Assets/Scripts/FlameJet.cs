using UnityEngine;

public class FlameJet : MonoBehaviour
{
    public float activeTime = 1.5f;
    public float inactiveTime = 1.5f;
    public float startDelay;

    public Sprite[] frames;
    public float frameDuration = 0.1f;
    public AudioClip activateClip;


    private readonly int[] sequence = { 0, 1, 2, 1, 0 };

    private float timer;
    private bool active;
    private SpriteRenderer spriteRenderer;
    private Collider2D flameCollider;
    private float frameTimer;
    private int seqIndex;
    private AudioSource audioSourceFlame;


    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        flameCollider = GetComponent<Collider2D>();
        audioSourceFlame = gameObject.AddComponent<AudioSource>();
        audioSourceFlame.playOnAwake = false;
        audioSourceFlame.loop = false;
        audioSourceFlame.spatialBlend = 1f;
        audioSourceFlame.maxDistance = 16f;
        audioSourceFlame.rolloffMode = AudioRolloffMode.Linear;

    }

    private void Start()
    {
        timer = -Mathf.Max(startDelay, 0f);
        SetState(true);
    }

    private void Update()
    {
        timer += Time.deltaTime;
        float threshold = active ? activeTime : inactiveTime;
        if (timer >= threshold)
        {
            timer = 0f;
            SetState(!active);
        }

        if (active)
        {
            Animate();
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
            seqIndex = (seqIndex + 1) % sequence.Length;
            int f = Mathf.Clamp(sequence[seqIndex], 0, frames.Length - 1);
            spriteRenderer.sprite = frames[f];
        }
    }

    private void SetState(bool value)
    {
        active = value;
        if (audioSourceFlame != null && activateClip != null)
        {
            if (value)
            {
                audioSourceFlame.clip = activateClip;
                audioSourceFlame.Play();
            }
            else
            {
                audioSourceFlame.Stop();
            }
        }

        if (value)
        {
            seqIndex = 0;
            frameTimer = 0f;
            if (spriteRenderer != null && frames != null && frames.Length > 0)
            {
                spriteRenderer.sprite = frames[0];
            }
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = value;
        }

        if (flameCollider != null)
        {
            flameCollider.enabled = value;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.PlayerDied();
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (active && other.CompareTag("Player"))
        {
            GameManager.Instance.PlayerDied();
        }
    }
}
