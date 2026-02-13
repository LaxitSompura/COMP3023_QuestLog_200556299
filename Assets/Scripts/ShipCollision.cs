
using UnityEngine;
using TMPro;

public class ShipCollision : MonoBehaviour
{
    public GameObject gameOverText; 

    void Start()
    {
        // Make sure Game Over text is hidden at start
        if (gameOverText != null)
        {
            gameOverText.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Asteroid"))
        {
            Debug.Log("Game Over: Hit by asteroid!");

            Time.timeScale = 0f; // Pause the game

            if (gameOverText != null)
            {
                gameOverText.SetActive(true);
            }
        }
    }
}
