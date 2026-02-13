using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SnakeHead : MonoBehaviour
{
    [SerializeField] private FoodSpawner foodSpawner;
    [SerializeField] private GameObject bodyPrefab;

    private List<Transform> bodySegments = new List<Transform>();
    private Vector2 direction = Vector2.right;
    public float moveDelay = 0.2f;
    private float moveTimer;

    private void Start()
    {
        bodySegments.Add(this.transform); // Head is the first segment
    }

    private void Update()
    {
        // Basic input (WASD / Arrow Keys)
        if (Input.GetKeyDown(KeyCode.W) && direction != Vector2.down) direction = Vector2.up;
        else if (Input.GetKeyDown(KeyCode.S) && direction != Vector2.up) direction = Vector2.down;
        else if (Input.GetKeyDown(KeyCode.A) && direction != Vector2.right) direction = Vector2.left;
        else if (Input.GetKeyDown(KeyCode.D) && direction != Vector2.left) direction = Vector2.right;

        // Movement timer
        moveTimer += Time.deltaTime;
        if (moveTimer >= moveDelay)
        {
            Move();
            moveTimer = 0f;
        }
    }

    private void Move()
    {
        // Move body segments to follow
        for (int i = bodySegments.Count - 1; i > 0; i--)
        {
            bodySegments[i].position = bodySegments[i - 1].position;
        }

        // Move head
        transform.position = new Vector2(
            Mathf.Round(transform.position.x + direction.x),
            Mathf.Round(transform.position.y + direction.y)
        );
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Food"))
        {
            Destroy(collision.gameObject);
            foodSpawner.OnFoodEaten();
            Grow();
        }

        if (collision.CompareTag("Wall"))
        {
            Debug.Log("Game Over: Hit Wall");
            Time.timeScale = 0f; // or load game over scene / restart
        }
    }


    void Grow()
    {
        GameObject segment = Instantiate(bodyPrefab);

        // Determine spawn offset direction
        Vector2 offset = Vector2.zero;
        if (bodySegments.Count >= 2)
        {
            // Use direction between last 2 segments
            offset = ((Vector2)(bodySegments[bodySegments.Count - 1].position - bodySegments[bodySegments.Count - 2].position)).normalized;
        }
        else
        {
            // Default to opposite of current direction
            offset = -direction.normalized;
        }

        // Place segment slightly behind last one
        segment.transform.position = bodySegments[bodySegments.Count - 1].position + (Vector3)(offset * 1.0f); // Adjust 1.0f if needed

        // Temporarily disable collider and tag to avoid immediate collision
        segment.tag = "Untagged";
        Collider2D col = segment.GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        // Add to the segment list
        bodySegments.Add(segment.transform);

        // Re-enable collider and tag after short delay
        StartCoroutine(EnableSegmentAfterDelay(segment, col, 0.2f));
    }

    IEnumerator EnableSegmentAfterDelay(GameObject segment, Collider2D col, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (segment != null)
        {
            segment.tag = "Body";
            if (col != null) col.enabled = true;
        }
    }








}
