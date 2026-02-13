using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SnakeMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveRate = 0.2f;
    public Vector2 direction = Vector2.right;
    private float moveTimer;

    [Header("Speed Ramp")]
    private int foodCounter = 0;
    public int speedUpEvery = 5;
    public float speedIncreaseAmount = 0.02f;
    public float minimumMoveRate = 0.05f;

    [Header("Body")]
    public GameObject segmentPrefab;   // Assign SnakeBodySegment prefab in Inspector
    private List<Transform> segments = new List<Transform>();

    void Start()
    {
        segments.Add(transform); // Head is first segment
    }
    void Awake()
    {
        Time.timeScale = 1f; // Always reset whenever the scene loads
    }
    void Update()
    {
        // Input
        if (Input.GetKeyDown(KeyCode.W) && direction != Vector2.down) direction = Vector2.up;
        if (Input.GetKeyDown(KeyCode.S) && direction != Vector2.up) direction = Vector2.down;
        if (Input.GetKeyDown(KeyCode.A) && direction != Vector2.right) direction = Vector2.left;
        if (Input.GetKeyDown(KeyCode.D) && direction != Vector2.left) direction = Vector2.right;

        // Movement timing
        moveTimer += Time.deltaTime;
        if (moveTimer >= moveRate)
        {
            Move();
            moveTimer = 0f;
        }
    }

    void Move()
    {
        // Move body from tail to head
        for (int i = segments.Count - 1; i > 0; i--)
        {
            segments[i].position = segments[i - 1].position;
        }

        // Move head
        transform.position += (Vector3)direction;
    }

    public void Grow()
    {
        GameObject segment = Instantiate(segmentPrefab);
        Transform last = segments[segments.Count - 1];
        segment.transform.position = last.position;

        // Delay enabling collider and tag
        segment.tag = "Untagged";
        Collider2D col = segment.GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        segments.Add(segment.transform);
        StartCoroutine(EnableSegmentAfterDelay(segment, col, 0.25f));

        // SPEED UP every N food
        foodCounter++;
        if (foodCounter % speedUpEvery == 0)
        {
            moveRate = Mathf.Max(minimumMoveRate, moveRate - speedIncreaseAmount);
            Debug.Log("Speed increased! New moveRate: " + moveRate);
        }
    }

    IEnumerator EnableSegmentAfterDelay(GameObject segment, Collider2D col, float delay)
    {
        yield return new WaitForSeconds(delay);
        segment.tag = "Body"; // Optional
        if (col != null) col.enabled = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Obstacle"))
        {
            Debug.Log("Game Over: Hit wall!");
            Time.timeScale = 0f;
        }
    }
}
