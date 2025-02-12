using UnityEngine;
using UnityEngine.InputSystem.HID;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuScreen : MonoBehaviour
{
    [SerializeField] private bool isVolumeMenuOpen;
    [SerializeField] private GameObject PNL_Options;
    
    public void NextLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex + 1);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    void Update()
    {
        if (PNL_Options.activeSelf)
        {
            isVolumeMenuOpen = !isVolumeMenuOpen;
            PNL_Options.SetActive(isVolumeMenuOpen);
        }
    }
}
