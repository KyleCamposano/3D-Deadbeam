
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("UI References")]
    public GameObject pausePanel;
    public GameObject gameOverPanel;
    public GameObject victoryPanel;

    [Header("Scene Settings")]
    public string mainMenuScene = "MainMenu";

    private bool isPaused = false;
    private CursorLockMode previousCursorLock;
    private bool previousCursorVisibility;

    private void Start()
    {
        pausePanel.SetActive(false);
    }

    private void Update()
    {
        // Prevent pausing after victory or game over.
        if ((gameOverPanel != null && gameOverPanel.activeInHierarchy) ||
            (victoryPanel != null && victoryPanel.activeInHierarchy))
            return;

        // Toggle the pause menu with Escape.
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        // Store the previous cursor settings.
        previousCursorLock = Cursor.lockState;
        previousCursorVisibility = Cursor.visible;

        isPaused = true;
        pausePanel.SetActive(true);

        // Pause gameplay.
        Time.timeScale = 0f;

        // Allow interaction with menu buttons.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        isPaused = false;
        pausePanel.SetActive(false);

        // Resume gameplay.
        Time.timeScale = 1f;

        // Restore the previous cursor settings.
        Cursor.lockState = previousCursorLock;
        Cursor.visible = previousCursorVisibility;
    }

    public void RestartGame()
    {
        // Reset game time before reloading the scene.
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void ReturnToMainMenu()
    {
        // Reset game time before returning to the menu.
        Time.timeScale = 1f;

        SceneManager.LoadScene(mainMenuScene);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting Deadbeam...");
        Application.Quit();
    }
}
