using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public int totalBoxes = 3;  // Total number of boxes that need to be activated
    private int activatedBoxes = 0;  // Track how many boxes are activated

    public GameObject elevatorDoor;  // The elevator door game object

    private void Awake()
    {
        Instance = this;  // Singleton pattern to easily access the GameManager
    }

    // This function will be called when a box is activated (completed)
    public void ActivateElevatorBox()
    {
        activatedBoxes++;
        Debug.Log("Activated Box Count: " + activatedBoxes);

        // If all boxes are activated, open the elevator door
        if (activatedBoxes >= totalBoxes)
        {
            OpenElevatorDoor();
        }
    }

    // Function to open the elevator door
    private void OpenElevatorDoor()
    {
        elevatorDoor.SetActive(false);  // Disable the elevator door to "open" it
        Debug.Log("Elevator Door Opened!");
    }
}
