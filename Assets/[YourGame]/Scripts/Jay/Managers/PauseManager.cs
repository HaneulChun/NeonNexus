using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
 
public class PauseManager : MonoBehaviour
{
    [SerializeField] private GameObject Pause_Screen_Canvas;
    [SerializeField] public GameObject PNL_Confirmation;
    [SerializeField] GameObject PNL_Options;
    
    
    private bool isPaused;

    // Flags to track which confirmation was triggered
    private bool isMainMenuConfirmed;
    private bool isQuitConfirmed;


    private void Start()
    {
        PNL_Options = GameObject.Find("Player/Pause_Menu/Pause_Screen_Canvas/Options/PNL_Options");
        Pause_Screen_Canvas = GameObject.Find("Player/Pause_Menu/Pause_Screen_Canvas").GetComponent<Canvas>().gameObject;
        PNL_Confirmation = GameObject.Find("Player/Pause_Menu/Pause_Screen_Canvas/Confirmation_Menu/PNL_Confirmation");
        Pause_Screen_Canvas.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) // Toggle pause menu with Escape key
        {
            if (isPaused)
            {
                if (PNL_Confirmation.activeSelf) // If confirmation panel is active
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
        Pause_Screen_Canvas.SetActive(false);  // Hide pause menu
        Time.timeScale = 1f;           // Unpause the game
        isPaused = false;
        PNL_Options.SetActive(false);
    }

    private void Pause()
    {
        Pause_Screen_Canvas.SetActive(true);  // Show pause menu
        Time.timeScale = 0f;          // Pause the game
        isPaused = true;
    }

    public void MainMenu()
    {
        isMainMenuConfirmed = true;  // Set flag for main menu confirmation
        isQuitConfirmed = false;     // Ensure quit confirmation is not active
        PNL_Confirmation.SetActive(true);  // Show confirmation prompt
    }

    public void Quit()
    {
        isQuitConfirmed = true;      // Set flag for quit confirmation
        isMainMenuConfirmed = false; // Ensure main menu confirmation is not active
        PNL_Confirmation.SetActive(true);  // Show confirmation prompt
    }

    public void ConfirmMainMenu()
    {
        if (isMainMenuConfirmed)
        {
            GameManager.respawnCount = 0;
            Time.timeScale = 1f;  // Ensure the game is unpaused before switching scenes
            SceneManager.LoadScene(0);  // Replace "MainMenu" with your main menu scene name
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
        PNL_Confirmation.SetActive(false);  // Hide confirmation prompt
        isMainMenuConfirmed = false;  // Reset confirmation flags
        isQuitConfirmed = false;
    }
}
