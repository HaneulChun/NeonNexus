using UnityEngine;
using UnityEngine.UI;

public class VisionSlider : MonoBehaviour
{
    [SerializeField] private Slider slider;  // Reference to the Slider
    private float fillSpeed = 0.5f;  // Speed at which the slider fills up
    private float drainSpeed = 0.1f;  // Speed at which the slider drains
    private float currentFill = 0f;  // Current fill of the slider

    private bool isInVision = false;  // Is the player currently in vision?

    private Image fillImage;  // The Image component of the slider's fill area

    private void Start()
    {
        // Get the Image component from the slider's fill area
        fillImage = slider.fillRect.GetComponent<Image>();
    }

    private void Update()
    {
        // Ensure slider is assigned before proceeding
        if (slider == null || fillImage == null)
        {
            Debug.LogError("Slider or Fill Image reference is not assigned in the Inspector.");
            return;  // Early exit if references are missing
        }

        // Update slider value based on whether player is in vision or not
        if (isInVision)
        {
            currentFill += fillSpeed * Time.deltaTime;  // Fill faster when in vision
        }
        else
        {
            currentFill -= drainSpeed * Time.deltaTime;  // Slowly drain when not in vision
        }

        currentFill = Mathf.Clamp01(currentFill);  // Keep the value between 0 and 1
        slider.value = currentFill;

        // Change color based on the fill percentage
        if (currentFill >= 0.75f)
        {
            fillImage.color = Color.black;  // Black when full
        }
        else if (currentFill >= 0.5f)
        {
            fillImage.color = Color.red;  // Red when more than half filled
        }
        else if (currentFill >= 0.25f)
        {
            fillImage.color = new Color(1f, 0.647f, 0f);  // Orange (RGB: 255, 165, 0)
        }
        else
        {
            fillImage.color = Color.white;  // White when it's low
        }
    }

    // Call this method to set the player in vision
    public void SetInVision(bool inVision)
    {
        isInVision = inVision;
    }
}
