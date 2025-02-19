using Unity.VisualScripting;
using UnityEngine;

public class StopMusic : AudioManager
{
    public static StopMusic Instance;
    [SerializeField] private AudioManager _musicManager;

    void Start()
    {
        Instance = this;
    }

private void OnEnable()
    {
        _musicManager = FindFirstObjectByType<AudioManager>();
    }
    public void OnEnd()
    {
        if (_musicManager != null) _musicManager.gameCompleted = true;
        else Debug.Log("Did not find Audio manager");
        //StopMusic();
    }
}
