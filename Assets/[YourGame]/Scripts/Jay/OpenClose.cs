using UnityEngine;
using UnityEngine.UI;

public class OpenClose : MonoBehaviour
{
    public GameObject PNL_Options; 
    public Button BTN_Settings;
    public Button BTN_X;
    private bool isOptionsPanelOpen = false;
    
    private void Start()
    {
        BTN_Settings.onClick.AddListener(ToggleOptionsPanel);
        BTN_X.onClick.AddListener(ToggleOptionsPanel);
        
        // Initialize the panel state (hide it at start)
        PNL_Options.SetActive(false);
        
    }
    private void Update()
    {
        // Close the options menu when the Escape key is pressed
        if (isOptionsPanelOpen == true && Input.GetKeyDown(KeyCode.Escape))
        {
            PNL_Options.SetActive(false);
            ToggleOptionsPanel();
        }
        if (!isOptionsPanelOpen)
        {
            ToggleOptionsPanel();
        }
    }
    
    private void ToggleOptionsPanel()
    {
        Debug.Log("ToggleOptionsPanel");
        // Toggle the panel visibility
        isOptionsPanelOpen = !isOptionsPanelOpen;
        PNL_Options.SetActive(isOptionsPanelOpen);
    }
}
