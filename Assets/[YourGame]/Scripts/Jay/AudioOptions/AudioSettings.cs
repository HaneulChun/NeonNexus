using FMOD.Studio;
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
    // private FMOD.Studio.EventInstance dialogueEvent;

    private void Start()
    {
        PNL_Options = GameObject.Find("PNL_Options");
        BTN_AudioSettings = GameObject.Find("BTN_Settings").GetComponent<Button>();
        masterSlider = GameObject.Find("PNL_Options/Sliders/MasterSlider").GetComponent<Slider>();
        musicSlider = GameObject.Find("PNL_Options/Sliders/MusicSlider").GetComponent<Slider>();
        sfxSlider = GameObject.Find("PNL_Options/Sliders/SFXSlider").GetComponent<Slider>();
        uiSlider = GameObject.Find("PNL_Options/Sliders/UISlider").GetComponent<Slider>();
        // dialogueSlider = GameObject.Find("PNL_Options/Sliders/DialogueSlider").GetComponent<Slider>();
        
        // Set up button click event to toggle the panel
        BTN_AudioSettings.onClick.AddListener(ToggleOptionsPanel);

        // Set up slider value change events to update FMOD volumes
        masterSlider.onValueChanged.AddListener(UpdateMasterVolume);
        musicSlider.onValueChanged.AddListener(UpdateMusicVolume);
        sfxSlider.onValueChanged.AddListener(UpdateSFXVolume);
        uiSlider.onValueChanged.AddListener(UpdateUIVolume);
        // dialogueSlider.onValueChanged.AddListener(UpdateDialogueVolume);

        // Initialize the panel state (hide it at start)
        PNL_Options.SetActive(false);

        // Initialize FMOD event instances
        masterEvent = RuntimeManager.CreateInstance("parameter:MasterVolume");
        musicEvent = RuntimeManager.CreateInstance("parameter:MusicVolume"); 
        sfxEvent = RuntimeManager.CreateInstance("parameter:SFXVolume");
        uiEvent = RuntimeManager.CreateInstance("parameter:UIVolume"); 
        uiEvent = RuntimeManager.CreateInstance("parameter:VoiceVolume");
        // dialogueEvent = RuntimeManager.CreateInstance("event:/YourDialogueEvent"); 
        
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
        RuntimeManager.StudioSystem.setParameterByName("MasterVolume", value);
        Debug.Log("Master value is:" + value);
    }
    private void UpdateMusicVolume(float value)
    {
        RuntimeManager.StudioSystem.setParameterByName("MusicVolume", value);
        Debug.Log("Music value is:" + value);
    }
    private void UpdateSFXVolume(float value)
    {
        RuntimeManager.StudioSystem.setParameterByName("SFXVolume", value);
        Debug.Log("SFX value is:" + value);
    }

    private void UpdateUIVolume(float value)
    {
        RuntimeManager.StudioSystem.setParameterByName("UI", value);
        Debug.Log("Material value is:" + value);
    }

    private void UpdateDialogueVolume(float value)
    {
        RuntimeManager.StudioSystem.setParameterByName("VoiceVolume", value);
        Debug.Log("Voice value is:" + value);
    }
    

    private void SetInitialSliderValues()
    {
        float masterValue = GetParameterValue(masterEvent, "MasterVolume");
        masterSlider.value = masterValue;

        float musicValue = GetParameterValue(musicEvent, "MusicVolume");
        musicSlider.value = musicValue;

        float sfxValue = GetParameterValue(sfxEvent, "SFXVolume");
        sfxSlider.value = sfxValue;

        float uiValue = GetParameterValue(uiEvent, "UIVolume");
        Debug.Log("UI Value is:");
        uiSlider.value = uiValue;

        // float dialogueValue = GetParameterValue(dialogueEvent, "VoiceVolume");
        // dialogueSlider.value = dialogueValue;
    }

    // Helper function to get the current value of a parameter from an EventInstance
    private float GetParameterValue(FMOD.Studio.EventInstance eventInstance, string parameterName)
    {
        float value;
        eventInstance.getParameterByName(parameterName, out value);
        return value;
    }
}
