using UnityEngine;
using UnityEngine.UI;
using FMODUnity;
using UnityEngine.Serialization;

// Ensure FMOD is imported

public class AudioSettings : MonoBehaviour
{
    public GameObject PNL_Options; 
    public Button BTN_AudioSettings;
    public Slider masterSlider, musicSlider, sfxSlider, uiSlider, dialogueSlider; 

    private bool isOptionsPanelOpen = false;

    private FMOD.Studio.EventInstance masterEvent;
    private FMOD.Studio.EventInstance musicEvent;
    private FMOD.Studio.EventInstance sfxEvent;
    private FMOD.Studio.EventInstance uiEvent;
    private FMOD.Studio.EventInstance dialogueEvent;

    private void Start()
    {
        PNL_Options = GameObject.Find("PNL_Options");
        BTN_AudioSettings = GameObject.Find("BTN_AudioSettings").GetComponent<Button>();
        masterSlider = GameObject.Find("PNL_Options/Sliders/MasterSlider").GetComponent<Slider>();
        musicSlider = GameObject.Find("PNL_Options/Sliders/MusicSlider").GetComponent<Slider>();
        sfxSlider = GameObject.Find("PNL_Options/Sliders/SFXSlider").GetComponent<Slider>();
        uiSlider = GameObject.Find("PNL_Options/Sliders/UISlider").GetComponent<Slider>();
        dialogueSlider = GameObject.Find("PNL_Options/Sliders/DialogueSlider").GetComponent<Slider>();
        
        // Set up button click event to toggle the panel
        BTN_AudioSettings.onClick.AddListener(ToggleOptionsPanel);

        // Set up slider value change events to update FMOD volumes
        masterSlider.onValueChanged.AddListener(UpdateMasterVolume);
        musicSlider.onValueChanged.AddListener(UpdateMusicVolume);
        sfxSlider.onValueChanged.AddListener(UpdateSFXVolume);
        uiSlider.onValueChanged.AddListener(UpdateUIVolume);
        dialogueSlider.onValueChanged.AddListener(UpdateDialogueVolume);

        // Initialize the panel state (hide it at start)
        PNL_Options.SetActive(false);

        // Initialize FMOD event instances
        masterEvent = RuntimeManager.CreateInstance("event:/YourMasterEvent");
        musicEvent = RuntimeManager.CreateInstance("event:/YourMusicEvent"); 
        sfxEvent = RuntimeManager.CreateInstance("event:/YourSFXEvent");
        uiEvent = RuntimeManager.CreateInstance("event:/YourUIEvent"); 
        dialogueEvent = RuntimeManager.CreateInstance("event:/YourDialogueEvent"); 
        
        SetInitialSliderValues();
    }
    
    private void Update()
    {
        // Close the options menu when the Escape key is pressed
        if (isOptionsPanelOpen && Input.GetKeyDown(KeyCode.Escape))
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

    // Functions to update FMOD volumes when sliders are changed
    private void UpdateMasterVolume(float value)
    {
        masterEvent.setParameterByName("Master", value); // Update the Master parameter
    }

    private void UpdateMusicVolume(float value)
    {
        musicEvent.setParameterByName("Music", value); // Update the Music parameter
    }

    private void UpdateSFXVolume(float value)
    {
        sfxEvent.setParameterByName("SFX", value); // Update the SFX parameter
    }

    private void UpdateUIVolume(float value)
    {
        uiEvent.setParameterByName("UI", value); // Update the UI parameter
    }

    private void UpdateDialogueVolume(float value)
    {
        dialogueEvent.setParameterByName("Dialogue", value); // Update the Dialogue parameter
    }

    private void SetInitialSliderValues()
    {
       
        float masterValue = GetParameterValue(masterEvent, "Master");
        masterSlider.value = masterValue;

        float musicValue = GetParameterValue(musicEvent, "Music");
        musicSlider.value = musicValue;

        float sfxValue = GetParameterValue(sfxEvent, "SFX");
        sfxSlider.value = sfxValue;

        float uiValue = GetParameterValue(uiEvent, "UI");
        uiSlider.value = uiValue;

        float dialogueValue = GetParameterValue(dialogueEvent, "Dialogue");
        dialogueSlider.value = dialogueValue;
    }

    // Helper function to get the current value of a parameter from an EventInstance
    private float GetParameterValue(FMOD.Studio.EventInstance eventInstance, string parameterName)
    {
        float value;
        eventInstance.getParameterByName(parameterName, out value);
        return value;
    }
}
