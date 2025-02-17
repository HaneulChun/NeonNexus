using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class VideoPlayerScript : MonoBehaviour
{
    [SerializeField] private VideoPlayer video;

    PlayerMovement playerMovement;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // play video
            gameObject.SetActive(true);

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
    }
}
