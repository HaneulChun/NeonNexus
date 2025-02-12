using UnityEngine;
using TMPro;
using UnityEngine.Serialization;


public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    [SerializeField] TextMeshProUGUI TMP_Feedback;
    [SerializeField] public int totalBoxes = 0;  // Total number of boxes that need to be activated
    private int activatedBoxes = 0;  // Track how many boxes are activated

    public GameObject[] elevatorDoor;  // The elevator door game object
    public TextMeshProUGUI elevatorBoxCount;  // Reference to the TMP text component to show the number of boxes left

    // New variables for respawn/death counter
    private int respawnCount = 0;  // Track number of respawns/deaths
    [FormerlySerializedAs("respawnCountText")] public TextMeshProUGUI deathCount;  // TextMeshProUGUI for displaying respawn count

    void Start()
    {
        TMP_Feedback = GameObject.Find("Player/DebugMenu/DebugCanvas/Debug_BG/TMP_All/TMP_Feedback").GetComponent<TextMeshProUGUI>();
        elevatorBoxCount =  GameObject.Find("elevatorBoxCount").GetComponent<TextMeshProUGUI>();
        deathCount =  GameObject.Find("deathCount").GetComponent<TextMeshProUGUI>();
        
        Instance = this; 
        
        // Initialize boxes left text
        if (elevatorBoxCount != null)
        {
            elevatorBoxCount.text = "?";
        }

        // Initialize respawn count text
        if (deathCount != null)
        {
            deathCount.text = respawnCount.ToString();
        }
    }

    // This function will be called when a box is activated (completed)
    public void ActivateElevatorBox()
    {
        activatedBoxes++;
        Debug.Log("Activated Box Count: " + activatedBoxes);

        // Update the text to show the number of remaining boxes after the first activation
        if (activatedBoxes == 1 && elevatorBoxCount != null)
        {
            UpdateBoxesLeftText();  // Update the remaining boxes count to actual number
        }
        else
        {
            UpdateBoxesLeftText();  // Update the remaining boxes count after subsequent activations
        }

        // If all boxes are activated, open the elevator door
        if (activatedBoxes >= totalBoxes)
        {
            OpenElevatorDoor();
        }
    }

    // Function to update the number of remaining boxes
    private void UpdateBoxesLeftText()
    {
        int boxesLeft = totalBoxes - activatedBoxes;
        
        // If the text was initially "?" and now it's being updated, show the real number
        if (elevatorBoxCount.text == "?")
        {
            elevatorBoxCount.text = boxesLeft.ToString();  // Set text to actual remaining boxes number
        }
        else
        {
            elevatorBoxCount.text = boxesLeft.ToString();  // Update text with the remaining number
        }
    }

    // Function to open the elevator door
    public void OpenElevatorDoor()
    {
        foreach (GameObject elevatorDoor in elevatorDoor)
        {
            elevatorDoor.SetActive(false);  // Disable the elevator doors to "open" it
        }
        TMP_Feedback.GetComponent<TextMeshProUGUI>().text = "Elevator Door Opened!";
        Debug.Log("Elevator Door Opened!");
    }

    // Function to handle respawn/death
    public void PlayerRespawn()
    {
        // Increment the respawn count
        respawnCount++;
        Debug.Log("Player Respawned. Total Respawns: " + respawnCount);

        // Update the respawn count text on the UI
        if (deathCount != null)
        {
            deathCount.text = respawnCount.ToString();
        }
    }
}
