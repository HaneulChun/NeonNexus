using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public GameObject pauseMenuUI;
    public GameObject confirmationPanel;  // Optional, used for confirmation prompts
    private bool isPaused = false;

    // Flags to track which confirmation was triggered
    private bool isMainMenuConfirmed = false;
    private bool isQuitConfirmed = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) // Toggle pause menu with Escape key
        {
            if (isPaused)
            {
                if (confirmationPanel.activeSelf) // If confirmation panel is active
                {
                    Cancel();  // Close the confirmation panel
                }
                else
                {
                    Resume();  // Resume the game
                }
            }
            else
            {
                Pause();  // Pause the game
            }
        }
    }

    public void Resume()
    {
        pauseMenuUI.SetActive(false);  // Hide pause menu
        Time.timeScale = 1f;           // Unpause the game
        isPaused = false;
    }

    public void Pause()
    {
        pauseMenuUI.SetActive(true);  // Show pause menu
        Time.timeScale = 0f;          // Pause the game
        isPaused = true;
    }

    public void MainMenu()
    {
        isMainMenuConfirmed = true;  // Set flag for main menu confirmation
        isQuitConfirmed = false;     // Ensure quit confirmation is not active
        confirmationPanel.SetActive(true);  // Show confirmation prompt
    }

    public void Quit()
    {
        isQuitConfirmed = true;      // Set flag for quit confirmation
        isMainMenuConfirmed = false; // Ensure main menu confirmation is not active
        confirmationPanel.SetActive(true);  // Show confirmation prompt
    }

    public void ConfirmMainMenu()
    {
        if (isMainMenuConfirmed)
        {
            Time.timeScale = 1f;  // Ensure the game is unpaused before switching scenes
            SceneManager.LoadScene("MainMenu");  // Replace "MainMenu" with your main menu scene name
        }
    }

    public void ConfirmQuit()
    {
        if (isQuitConfirmed)
        {
            Application.Quit();  // Quit the game

            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;  // Stop play mode if in the editor
            #endif
        }
    }

    public void Cancel()
    {
        confirmationPanel.SetActive(false);  // Hide confirmation prompt
        isMainMenuConfirmed = false;  // Reset confirmation flags
        isQuitConfirmed = false;
    }
}
