using UnityEngine;
using FMODUnity;



public class AudioManager : MonoBehaviour

{

    [SerializeField] private string gameMusic;  

    private FMOD.Studio.EventInstance musicEventInstance;

    

    void Start()

    {
        // creates Fmod instance and keeps object form destroying between levels
        DontDestroyOnLoad(gameObject);

        musicEventInstance = FMODUnity.RuntimeManager.CreateInstance(gameMusic);

        musicEventInstance.start();

    }

    public void Update()
    {
        //if player completes levels 
        if( )
        {
            StopMusic();
        }
        

    }


    public void PlayMusic()

    {

        if (musicEventInstance.isValid())

        {

            musicEventInstance.start();

        }

    }



    public void StopMusic()

    {

        if (musicEventInstance.isValid())

        {

            musicEventInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);

        }

    }

}
