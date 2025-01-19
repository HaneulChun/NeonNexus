using UnityEngine;
using UnityEngine.UI;

public class ElevatorBox : MonoBehaviour
{
    public UIProgressBar uiProgressBar;  // Reference to the Slider (progress bar)
    public float interactionDistance = 3f;  // Distance to interact with the elevator box
    public float interactionTime = 5f;  // Time to fill the progress bar
    private bool isActivated = false;
    public float currentTime = 0f;  // Store the current progress

    private Transform player;  // Player's transform
    private RectTransform sliderRectTransform; // The RectTransform of the slider

    void Start()
    {
        sliderRectTransform = uiProgressBar.GetComponent<RectTransform>(); // Get the RectTransform of the Slider
    }

    void Update()
    {
        PositionSliderAboveBox();
        bool hasInput = Input.GetKey(KeyCode.E);
        float playerDistance = Mathf.Infinity;
        if(player != null) playerDistance = Vector3.Distance(player.position, transform.position);
        bool inRange = playerDistance <= interactionDistance;

        if(hasInput && inRange && !isActivated)
        {
            currentTime += Time.deltaTime;
            uiProgressBar.SetProgress(currentTime / interactionTime);
        }
        
        if (!isActivated && currentTime >= interactionTime) ActivateBox();
    }

    private void ActivateBox()
    {
        isActivated = true;
        //uiProgressBar.gameObject.SetActive(false); // Hide progress bar when box is activated
        GameManager.Instance.ActivateElevatorBox();  // Notify the GameManager that a box has been activated
    }

    private void PositionSliderAboveBox()
    {
        // Convert the ElevatorBox world position to screen space position for the slider
        Vector3 screenPosition = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 2); // Move slider up by 2 units (adjust as necessary)

        // Set the slider's position in screen space
        sliderRectTransform.position = screenPosition;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))  // When the player enters the trigger
        {
            player = other.transform;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))  // When the player exits the trigger
        {
            player = null;
        }
    }
}
