using UnityEngine;
using UnityEngine.UI;

public class Interactable : MonoBehaviour
{
    public float fillSpeed = 0.5f;  // Speed at which the bar fills
    public float fillAmount = 0f;   // Current fill amount
    public float maxFillAmount = 1f; // Maximum fill amount

    public Image fillBar;   // Reference to the UI Image representing the fill bar

    private bool isInteracting = false;  // If the player is interacting
    private bool hasCompletedInteraction = false;  // If the interaction has completed

    void Update()
    {
        // If the player is interacting and hasn't completed the interaction
        if (isInteracting && !hasCompletedInteraction)
        {
            if (fillAmount < maxFillAmount)
            {
                fillAmount += fillSpeed * Time.deltaTime;
                UpdateFillBar();
            }

            if (fillAmount >= maxFillAmount)
            {
                hasCompletedInteraction = true;  // Mark as completed when full             
            }
        }
    }

    void UpdateFillBar()
    {
        fillBar.fillAmount = fillAmount / maxFillAmount;  // Update the fill of the bar
    }

    public void StartInteraction()
    {
        // If the interaction was already completed, reset to 0 to start from the beginning
        if (hasCompletedInteraction)
        {
            fillAmount = 0f;  // Reset the fillAmount if completed
            hasCompletedInteraction = false;
        }

        isInteracting = true;  // Start the interaction
    }

    public void StopInteraction()
    {
        isInteracting = false;  // Stop the interaction
    }
}
