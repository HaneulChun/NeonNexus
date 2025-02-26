using UnityEngine;
using FMODUnity;



public class AudioManager : MonoBehaviour
{
    [SerializeField] private string gameMusic;  

    private FMOD.Studio.EventInstance musicEventInstance;
    //private FMOD.Studio.EventInstance currentEventInstance;
    public bool gameCompleted = false;

    void Start()
    {
        // creates Fmod instance and keeps object from destroying between levels
        DontDestroyOnLoad(gameObject);

        musicEventInstance = FMODUnity.RuntimeManager.CreateInstance(gameMusic);
        //musicEventInstance = currentEventInstance;
        musicEventInstance.start();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            gameCompleted = true;
        }
    }

    public void Update()
    {
        //if player completes levels 
        if (gameCompleted)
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

    public void Music()
    {
        musicEventInstance.setParameterByName("PhaseFade", 0);
        Debug.Log("Basic");
    }

    public void ChaseMusic()
    {
        musicEventInstance.setParameterByName("PhaseFade", 1);
        Debug.Log("Intence");
    }
}
