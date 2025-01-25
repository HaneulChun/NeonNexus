using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class StunGunCooldown : MonoBehaviour
{
    [SerializeField]
    private Image stunGunBackground;  // Reference to the background image (black & white)
    [SerializeField]
    private Image stunGunFill;  // Reference to the fill image (color changing)
    [SerializeField]
    private TextMeshProUGUI cooldownText; // Reference to the TextMeshProUGUI (for displaying cooldown in numbers)
    [SerializeField]
    private float cooldownDuration = 5f;  // Duration for cooldown
    private float currentCooldownTime = 0f;  // Timer to track cooldown
    private bool isCoolingDown = false;  // Check if the cooldown is active
    private bool isCooldownComplete = false;  // Check if cooldown is complete

    private Color normalColor = Color.white;  // Color when not cooling down
    private Color cooldownColor = new Color(0f, 0f, 0f, 0.5f);  // Darker color during cooldown
    private Color orange = new Color(1f, 0.647f, 0f); // Define orange manually

    private void Update()
    {
        if (isCoolingDown)
        {
            // Update the cooldown timer
            currentCooldownTime += Time.deltaTime;

            // Calculate fillAmount based on the cooldown
            float fillAmount = 1 - (currentCooldownTime / cooldownDuration);
            stunGunFill.fillAmount = fillAmount;

            // Darken the image during cooldown
            stunGunFill.color = Color.Lerp(cooldownColor, normalColor, fillAmount); // Gradual transition

            // Update the cooldown text
            float remainingTime = Mathf.Max(0f, cooldownDuration - currentCooldownTime);
            cooldownText.text = Mathf.CeilToInt(remainingTime).ToString(); // Display the time as integer seconds

            // Check if cooldown is complete
            if (currentCooldownTime >= cooldownDuration)
            {
                // Reset the cooldown
                isCoolingDown = false;
                currentCooldownTime = 0f;

                // Trigger the rainbow glow effect after cooldown
                isCooldownComplete = true;
                StartCoroutine(RainbowGlowEffect());
            }
        }
    }

    // Call this method to start the cooldown
    public void StartCooldown()
    {
        isCoolingDown = true;
        stunGunFill.fillAmount = 1f;  // Start from full
        stunGunFill.color = cooldownColor;  // Start with a dark color (during cooldown)
        isCooldownComplete = false;  // Reset rainbow glow state
    }

    // Optional: Reset the cooldown
    public void ResetCooldown()
    {
        isCoolingDown = false;
        currentCooldownTime = 0f;
        stunGunFill.fillAmount = 1f;
        stunGunFill.color = normalColor;
        isCooldownComplete = false;
        cooldownText.text = Mathf.CeilToInt(cooldownDuration).ToString(); // Reset the cooldown text
    }

    // Coroutine to create the rainbow glow effect after cooldown
    private IEnumerator RainbowGlowEffect()
    {
        float duration = 2f;  // Duration for the rainbow effect (you can change this)
        float timeElapsed = 0f;

        // Keep cycling through rainbow colors as the cooldown completes
        while (timeElapsed < duration)
        {
            float hue = Mathf.PingPong(Time.time * 0.5f, 1f);  // Create a cycling hue value (0 to 1)
            stunGunFill.color = Color.HSVToRGB(hue, 1f, 1f);  // Convert HSV to RGB color (rainbow effect)
            timeElapsed += Time.deltaTime;
            yield return null;
        }

        // After the rainbow glow finishes, reset the fill color to normal (white)
        stunGunFill.color = normalColor;
    }
}
