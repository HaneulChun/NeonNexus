using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class VideoPlayerScript : MonoBehaviour
{
    [SerializeField] private GameObject gameObject;
    [SerializeField] private VideoPlayer video;

    private void Start()
    {
        video.loopPointReached += OnVideoEnd;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            gameObject.SetActive(true);
        }
    }

    private void OnVideoEnd(VideoPlayer vp)
    {
        gameObject.SetActive(false);
        Destroy(this);
    }

    private void OnDestroy()
    {
        if (video != null)
        {
            video.loopPointReached -= OnVideoEnd;
        }
    }
}
