using UnityEngine;

public class StopMusic : AudioManager

{

    public void OnTriggerEnter()
    {

        Debug.Log("yeah");
        StopMusic();

    }
}
