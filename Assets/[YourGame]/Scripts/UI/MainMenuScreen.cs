using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class MainMenuScreen : MonoBehaviour
{
    private bool OpenClose;
    private GameObject PNL_Options;

    private void Start()
    {
        PNL_Options = GameObject.Find("MainMenu_Canvas/Options/BTN_AudioSettings/PNL_Options");
    }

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

    public void OpenCloseMenu()
    {
        OpenClose = !OpenClose;
        
        if (OpenClose)
        {
            PNL_Options.SetActive(true);
        }

        if (!OpenClose)
        {
            PNL_Options.SetActive(false);
        }
    }

}

