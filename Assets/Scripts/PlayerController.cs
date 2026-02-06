using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float thrust = 5f;           // Forward thrust speed
    public float rotationSpeed = 200f;  // Degrees per second
    private Rigidbody2D rb;             // Physics component

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();  // Get reference to Rigidbody2D
    }

    void Update()
    {
        // Apply thrust forward when pressing W
        if (Input.GetKey(KeyCode.W))
        {
            rb.AddForce(transform.up * thrust);
        }

        // Rotate using A/D or arrow keys (Horizontal input axis)
        float rotate = -Input.GetAxis("Horizontal") * rotationSpeed * Time.deltaTime;
        transform.Rotate(0, 0, rotate);
    }
}
