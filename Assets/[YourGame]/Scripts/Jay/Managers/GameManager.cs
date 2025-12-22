using UnityEngine;
using TMPro;
using UnityEngine.Serialization;

public class GameManager : MonoBehaviour
{
    // Singleton instance to make GameManager accessible from other scripts
    public static GameManager Instance;

    [SerializeField] TextMeshProUGUI TMP_Feedback;  // Feedback text for player
    [SerializeField] public int totalBoxes = 0;  // Total number of boxes to activate
    private int activatedBoxes = 0;  // Track the number of activated boxes

    public GameObject[] elevatorDoor;  // Elevator door GameObjects to control visibility
    public TextMeshProUGUI elevatorBoxCount;  // Text to display the number of remaining boxes

    // Variables for respawn/death counter
    public static int respawnCount = 0;  // Static variable to keep track of respawn count
    [FormerlySerializedAs("respawnCountText")] public TextMeshProUGUI deathCount;  // TextMeshProUGUI to display respawn count

    void Start()
    {
        // Singleton pattern to ensure only one instance of GameManager
        if (Instance == null)
        {
            Instance = this;
            
            // If GameManager has a parent, call DontDestroyOnLoad on the parent instead
            if (transform.parent == null)
            {
                DontDestroyOnLoad(gameObject);  // If no parent, make the GameManager persistent
            }
            else
            {
                DontDestroyOnLoad(transform.parent.gameObject);  // Make the parent persistent if GameManager has a parent
            }
        }
        else
        {
            Destroy(gameObject);  // Destroy duplicate GameManager objects when loading new scenes
        }

        // Initialize references
        TMP_Feedback = GameObject.Find("Player/DebugMenu/DebugCanvas/Debug_BG/TMP_All/TMP_Feedback").GetComponent<TextMeshProUGUI>();
        elevatorBoxCount = GameObject.Find("elevatorBoxCount").GetComponent<TextMeshProUGUI>();
        deathCount = GameObject.Find("deathCount").GetComponent<TextMeshProUGUI>();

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

    // Function to activate a box
    public void ActivateElevatorBox()
    {
        activatedBoxes++;  // Increment the number of activated boxes
        Debug.Log("Activated Box Count: " + activatedBoxes);

        // Update the text to show the number of remaining boxes after activation
        UpdateBoxesLeftText();

        // If all boxes are activated, open the elevator door
        if (activatedBoxes >= totalBoxes)
        {
            OpenElevatorDoor();
        }
    }

    // Function to update the number of boxes left
    private void UpdateBoxesLeftText()
    {
        int boxesLeft = totalBoxes - activatedBoxes;
        if (elevatorBoxCount.text == "?")
        {
            elevatorBoxCount.text = boxesLeft.ToString();  // Set text to actual remaining boxes
        }
        else
        {
            elevatorBoxCount.text = boxesLeft.ToString();  // Update text with remaining boxes
        }
    }

    // Function to open the elevator door when all boxes are activated
    public void OpenElevatorDoor()
    {
        foreach (GameObject door in elevatorDoor)
        {
            door.SetActive(false);  // Disable the elevator doors to "open" them
        }
        TMP_Feedback.text = "Elevator Door Opened!";
        Debug.Log("Elevator Door Opened!");
    }

    // Function to handle player respawn (death)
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
