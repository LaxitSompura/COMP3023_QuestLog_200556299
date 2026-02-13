using UnityEngine;

public class Asteroid : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            Debug.Log("Asteroid hit by bullet!");
            Destroy(other.gameObject); // Destroy bullet
            Destroy(gameObject);       // Destroy asteroid
        }
    }
}
