using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class NexusManager : MonoBehaviour
{
    // Singleton instance to make GameManager accessible from other scripts
    public static NexusManager Instance;
    public bool gameComplete;
    
    [SerializeField] public int nexusMaxHP = 0;  // Total number of boxes to activate
    private int NexusDestroyedNumber = 1;  // Track the number of activated boxes

    public GameObject Nexus;  // Elevator door GameObjects to control visibility
    
    // Function to activate a box
    public void DestroyedNexus()
    {
        NexusDestroyedNumber++;  // Increment the number of activated boxes

        // If all boxes are activated, open the elevator door
        if (NexusDestroyedNumber >= nexusMaxHP)
        {
            CompleteLevel();
        }
    }

    // Function to open the elevator door when all boxes are activated
    public void CompleteLevel()
    {
        gameComplete = true;
        SceneManager.LoadScene("EndScene"); // Disable the elevator doors to "open" them
    }
}
