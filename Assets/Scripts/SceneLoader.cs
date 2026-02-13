using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))  // Press ESC to return to Main Menu
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
}
