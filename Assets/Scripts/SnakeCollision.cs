// ✅ CORRECT SnakeCollision.cs (FULL FILE – COPY PASTE THIS)

using UnityEngine;

public class SnakeCollision : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Game over ONLY when hitting the body
        if (other.CompareTag("Body"))
        {
            Debug.Log("Game Over: Hit Body!");
            Time.timeScale = 0f;
        }
    }
}
