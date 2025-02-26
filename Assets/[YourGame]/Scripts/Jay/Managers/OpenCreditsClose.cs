using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class OpenCreditsClose : MonoBehaviour
{
    [FormerlySerializedAs("PNL_Options")] public GameObject CreditsPanel; 
    public Button BTN_Credits;
    private bool isCreditsPanelOpen = false;
    
    private void Start()
    {
        
        BTN_Credits.onClick.AddListener(ToggleCreditsPanel);
        
        // Initialize the panel state (hide it at start)
        CreditsPanel.SetActive(false);
        
    }
    private void Update()
    {
        // Close the options menu when the Escape key is pressed
        if (isCreditsPanelOpen == true && Input.GetKeyDown(KeyCode.Escape))
        {
            CreditsPanel.SetActive(false);
            ToggleCreditsPanel();
        }
        if (!isCreditsPanelOpen)
        {
            ToggleCreditsPanel();
        }
    }
    
    private void ToggleCreditsPanel()
    {
        Debug.Log("ToggleCreditsPanel");
        // Toggle the panel visibility
        isCreditsPanelOpen = !isCreditsPanelOpen;
        CreditsPanel.SetActive(isCreditsPanelOpen);
    }
}
