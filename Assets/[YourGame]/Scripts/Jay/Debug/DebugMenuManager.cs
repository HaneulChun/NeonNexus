using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using Unity.VisualScripting;


public class DebugMenuManager : MonoBehaviour
{
    public int totalBoxes = 0;  // Total number of boxes that need to be activated
    private int activatedBoxes = 0;  // Track how many boxes are activated
    public GameObject debugMenuPanel;
    public TextMeshProUGUI fpsText;
    public TextMeshProUGUI positionText;
    
    private bool isDebugMenuOpen = false;
    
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
    
    public void LevelSelect(int newIndex)
    {
        switch (newIndex)
        {
            case 0: newIndex = 0; break;
            case 1: newIndex = 1; break;
            case 2: newIndex = 2; break;
            case 3: newIndex = 3; break;
        }
        
        if (newIndex == 1)
        {
            SceneManager.LoadScene("Level1");
        }
        if (newIndex == 2)
        {
            SceneManager.LoadScene("Level2_LD");
        }
        if (newIndex == 3)
        {
            SceneManager.LoadScene("Level3_LD");
        }
    }

    public void ActivateAllBoxes()
    {
        if (activatedBoxes < totalBoxes)
        {
            activatedBoxes = totalBoxes;
        }
    }
}