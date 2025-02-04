using FMODUnity;
using UnityEngine;
using UnityEngine.UIElements;

public class AudioMainMusic: MonoBehaviour
{
    public string Music;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FMOD.Studio.EventInstance eventInstance = FMODUnity.RuntimeManager.CreateInstance(Music);
        eventInstance.start();
        eventInstance.release();


    }

  
}
