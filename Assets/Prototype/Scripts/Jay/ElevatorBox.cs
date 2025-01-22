using UnityEngine;
using UnityEngine.UI;

public class ElevatorBox : MonoBehaviour
{
    public Slider uiProgressBar;  // Reference to the Slider (progress bar)
    public float interactionDistance = 3f;  // Distance to interact with the elevator box
    public float interactionTime = 5f;  // Time to fill the progress bar
    private bool isInteracting = false;
    private bool isActivated = false;
    private float currentTime = 0f;  // Store the current progress

    private Transform player;  // Player's transform
    private RectTransform sliderRectTransform; // The RectTransform of the slider

    void Start()
    {
        sliderRectTransform = uiProgressBar.GetComponent<RectTransform>(); // Get the RectTransform of the Slider

        // Ensure the slider is hidden at the start
        uiProgressBar.gameObject.SetActive(false);
    }

    void Update()
    {
        if (player != null && Vector3.Distance(player.position, transform.position) <= interactionDistance)
        {
            // Show the progress bar when interacting
            if (Input.GetKey(KeyCode.E) && !isActivated)
            {
                StartInteraction();
            }
            else if (Input.GetKeyUp(KeyCode.E) && isInteracting)
            {
                StopInteraction();
            }

            if (isInteracting)
            {
                UpdateInteraction();
            }

            // Update the position of the slider above the ElevatorBox
            PositionSliderAboveBox();
        }
        else
        {
            // If player is not near, hide the progress bar
            uiProgressBar.gameObject.SetActive(false);
        }
    }

    public void StartInteraction()
    {
        if (!isInteracting)
        {
            isInteracting = true;
            uiProgressBar.gameObject.SetActive(true); // Show the progress bar when interaction starts
        }
    }

    public void UpdateInteraction()
    {
        if (isInteracting && !isActivated)
        {
            currentTime += Time.deltaTime;  // Increase progress while holding the interaction key
            uiProgressBar.value = currentTime / interactionTime;  // Update the slider's value

            if (currentTime >= interactionTime)
            {
                ActivateBox(); // Activate the box once progress is complete
            }
        }
    }

    public void StopInteraction()
    {
        if (isInteracting)
        {
            isInteracting = false;
            // Doesn't reset the progress, keep the currentTime intact
            uiProgressBar.gameObject.SetActive(false); // Hide the progress bar when the interaction stops
        }
    }

    private void ActivateBox()
    {
        isActivated = true;
        uiProgressBar.gameObject.SetActive(false); // Hide progress bar when box is activated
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
            StopInteraction();  // Stop interaction if player leaves
        }
    }
}
