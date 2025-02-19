using UnityEngine;

public class StopMusic : AudioManager
{
    [SerializeField] private AudioManager _musicManager;

    private void OnEnable()
    {
        _musicManager = FindFirstObjectByType<AudioManager>();
    }
    public void OnTriggerEnter()
    {

        
        if (_musicManager != null) _musicManager.gameCompleted = true;
        else Debug.Log("Did not find Audio manager");
        //StopMusic();

    }
}
