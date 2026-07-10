using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovingPlatform : MonoBehaviour
{
    public Vector2 moveOffset = new Vector2(4f, 0f);
    public float speed = 2f;

    private Rigidbody2D rb;
    private Vector2 pointA;
    private Vector2 pointB;
    private Vector2 target;
    private Vector2 lastPosition;
    private readonly List<Rigidbody2D> riders = new List<Rigidbody2D>();

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.None;
    }

    private void Start()
    {
        pointA = rb.position;
        pointB = rb.position + moveOffset;
        target = pointB;
        lastPosition = rb.position;
    }

    private void FixedUpdate()
    {
        Vector2 newPosition = Vector2.MoveTowards(rb.position, target, speed * Time.fixedDeltaTime);
        Vector2 delta = newPosition - lastPosition;

        rb.MovePosition(newPosition);

        for (int i = 0; i < riders.Count; i++)
        {
            if (riders[i] != null)
            {
                riders[i].position += delta;
            }
        }

        lastPosition = newPosition;

        if (Vector2.Distance(newPosition, target) < 0.05f)
        {
            target = target == pointB ? pointA : pointB;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Player"))
        {
            return;
        }

        var riderRb = collision.collider.attachedRigidbody;
        if (riderRb != null && !riders.Contains(riderRb))
        {
            riders.Add(riderRb);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Player"))
        {
            return;
        }

        var riderRb = collision.collider.attachedRigidbody;
        if (riderRb != null)
        {
            riders.Remove(riderRb);
        }
    }
}
