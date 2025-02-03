using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DebugMenuManager : MonoBehaviour
{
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
}