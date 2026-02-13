using UnityEngine;

public class AsteroidMover : MonoBehaviour
{
    public float minSpeed = 1f;
    public float maxSpeed = 3f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Random direction
        Vector2 randomDirection = Random.insideUnitCircle.normalized;

        // Random speed
        float speed = Random.Range(minSpeed, maxSpeed);

        rb.linearVelocity = randomDirection * speed;
    }
}
