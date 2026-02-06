using UnityEngine;

public class ScreenWrap : MonoBehaviour
{
    private Camera cam;
    private float screenLeft, screenRight, screenTop, screenBottom;

    void Start()
    {
        cam = Camera.main;
    }

    void LateUpdate()
    {
        Vector3 viewPos = cam.WorldToViewportPoint(transform.position);

        if (viewPos.x > 1) viewPos.x = 0;
        if (viewPos.x < 0) viewPos.x = 1;
        if (viewPos.y > 1) viewPos.y = 0;
        if (viewPos.y < 0) viewPos.y = 1;

        transform.position = cam.ViewportToWorldPoint(viewPos);
    }
}
