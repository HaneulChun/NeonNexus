using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class DebugMenuManager : MonoBehaviour
{
    public GameObject debugMenuPanel;
    public TextMeshProUGUI fpsText;
    public TextMeshProUGUI positionText;
    // public CurrentLevel currentLevel;
    // public Dropdown dropDown;
    //
    private bool isDebugMenuOpen = false;


    private void Start()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1))
        {
            isDebugMenuOpen = !isDebugMenuOpen;
            debugMenuPanel.SetActive(isDebugMenuOpen);
        }
        
        if (isDebugMenuOpen)
        {
            UpdateDebugInfo();
        }
    }
    
    void UpdateDebugInfo()
    {
        float fps = 1.0f / Time.deltaTime;
        fpsText.text = Mathf.RoundToInt(fps).ToString("F2");
        
        Vector3 playerPosition = transform.position;
        positionText.text = playerPosition.ToString("F3");
    }

//     void LevelSelect()
//     {
//         if (dropDown.value == 0)
//         {
//             SceneManager.LoadScene(currentSceneIndex + 1);
//
//
//             if (Dropdown Level1)
//             {
//                 int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
//                 SceneManager.LoadScene(currentSceneIndex + 1);
//             }
//
//             public void NextLevel()
//             {
//                 int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
//                 SceneManager.LoadScene(currentSceneIndex + 1);
//             }
//         }
//     }
}