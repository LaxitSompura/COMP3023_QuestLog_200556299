using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;

    void Start()
    {
        // Move the bullet forward
        GetComponent<Rigidbody2D>().linearVelocity = transform.up * speed;

        // Destroy the bullet after 2 seconds
        Destroy(gameObject, 2f);
    }
}
