
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Scene Settings")]
    public string gameplayScene = "UITest";

    private void Start()
    {
        // Reset game time and enable the mouse cursor.
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void PlayGame()
    {
        // Load the gameplay scene.
        SceneManager.LoadScene(gameplayScene);
    }

    public void QuitGame()
    {
        // Close the game application.
        Debug.Log("Quitting Deadbeam...");
        Application.Quit();
    }
}
