using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class VideoPlayerScript : MonoBehaviour
{
    [SerializeField] private GameObject canvus;
    [SerializeField] private VideoPlayer video;

    PlayerMovement playerMovement;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Time.timeScale = 0f;
            canvus.SetActive(true);

            // play video
            gameObject.SetActive(true);
            video.timeUpdateMode = VideoTimeUpdateMode.UnscaledGameTime;

            // freze player
            playerMovement = other.GetComponent<PlayerMovement>();
            playerMovement.FreezePlayer();
        }
    }

    public void EndVideo()
    {
        // end video and unfreeze player
        gameObject.SetActive(false);
        Destroy(this);
        playerMovement.UnFreezePlayer();
        Time.timeScale = 1f;
    }
}
