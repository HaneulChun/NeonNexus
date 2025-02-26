using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class MainMenuScreen : MonoBehaviour
{
    [SerializeField] private GameObject[] enable;

    public void NextLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex + 1);
    }
    public void Replay()
    {
        GameManager.respawnCount = 0;
        SceneManager.LoadScene("Level-1");
    }

    public void QuitGame()
    {
        Application.Quit();
        
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;  // Stop play mode if in the editor
#endif
    }

    public void MainMenu()
    {
        GameManager.respawnCount = 0;
        SceneManager.LoadScene("MainMenu");
    }

    public void Enable()
    {
        for (int i = 0; i < enable.Length; i++)
        {
            enable[i].SetActive(true);
            Debug.Log("hi");
        }
    }
}

