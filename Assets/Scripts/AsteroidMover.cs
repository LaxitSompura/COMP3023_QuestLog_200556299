using UnityEngine;

public class AsteroidMover : MonoBehaviour
{
    public float speed = 2f;

    void Start()
    {
        GetComponent<Rigidbody2D>().linearVelocity = new Vector2(-1f, 1f).normalized * speed;
    }
}
