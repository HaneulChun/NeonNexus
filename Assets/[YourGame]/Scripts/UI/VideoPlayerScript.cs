using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class VideoPlayerScript : MonoBehaviour
{
    [SerializeField] private GameObject gameObject;
    [SerializeField] private VideoPlayer video;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            gameObject.SetActive(true);
        }
    }

    public void EndVideo()
    {
        gameObject.SetActive(false);
        Destroy(this);
    }
}
