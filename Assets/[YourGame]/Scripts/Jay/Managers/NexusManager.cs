using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class NexusManager : MonoBehaviour
{
    // Singleton instance to make GameManager accessible from other scripts
    public static NexusManager Instance;
    private bool gameCompleted;
    
    [SerializeField] public int nexusHearts = 1;  // Total number of boxes to activate
    private int NexusDestroyedNumber = 0;  // Track the number of activated boxes

    // public GameObject Nexus;  // Elevator door GameObjects to control visibility
    void Start()
    {
        Instance = this;
    }
    // Function to activate a box
    public void DestroyedNexus()
    {
        NexusDestroyedNumber++;  // Increment the number of activated boxes

        // If all boxes are activated, open the elevator door
        if (NexusDestroyedNumber >= nexusHearts)
        {
            StopMusic.Instance.OnEnd();
            SceneManager.LoadScene("EndScene"); // Disable the elevator doors to "open" them
        }
    }
}
