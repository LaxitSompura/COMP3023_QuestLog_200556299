using UnityEngine;
using TMPro;

public class BallController : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;
    public TextMeshProUGUI leftScoreText, rightScoreText;
    private int leftScore = 0, rightScore = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Launch();
    }

    void Launch()
    {
        // FIXED: use 'velocity', not 'linearVelocity'
        rb.linearVelocity = new Vector2(Random.Range(0, 2) == 0 ? -1 : 1, Random.Range(-1f, 1f)).normalized * speed;
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("LeftGoal"))
        {
            Debug.Log("Right scored!");
            rightScore++;
            rightScoreText.text = rightScore.ToString();
            ResetBall();
        }
        else if (col.CompareTag("RightGoal"))
        {
            Debug.Log("Left scored!");
            leftScore++;
            leftScoreText.text = leftScore.ToString();
            ResetBall();
        }
    }

    void ResetBall()
    {
        rb.linearVelocity = Vector2.zero;
        transform.position = Vector2.zero;
        Invoke("Launch", 1f);
    }
}
