using UnityEngine;
using UnityEngine.SceneManagement;

public class VideoPlayer : MonoBehaviour
{
    [SerializeField] private GameObject gameObject;

    private void Start()
    {
        if (gameObject == null) Debug.Log("hi");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            gameObject.SetActive(true);
        }
    }
}
