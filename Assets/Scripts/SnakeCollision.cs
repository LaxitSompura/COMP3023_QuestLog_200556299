using UnityEngine;

public class SnakeCollision : MonoBehaviour
{
    private bool collisionEnabled = true;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!collisionEnabled) return;

        if (other.CompareTag("Body"))
        {
            Debug.Log("Game Over: Hit Body!");
            Time.timeScale = 0f;
        }
    }

    public void TemporarilyDisableCollision(float delay)
    {
        StartCoroutine(DisableTemporarily(delay));
    }

    private System.Collections.IEnumerator DisableTemporarily(float delay)
    {
        collisionEnabled = false;
        yield return new WaitForSeconds(delay);
        collisionEnabled = true;
    }
}
