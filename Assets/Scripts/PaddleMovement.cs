using UnityEngine;

public class PaddleMovement : MonoBehaviour
{
    public float speed = 10f;
    public string inputAxis = "Vertical"; // Change for Player 2

    void Update()
    {
        float move = Input.GetAxis(inputAxis) * speed * Time.deltaTime;
        Vector3 newPos = transform.position + new Vector3(0, move, 0);
        newPos.y = Mathf.Clamp(newPos.y, -4f, 4f);
        transform.position = newPos;
    }
}
