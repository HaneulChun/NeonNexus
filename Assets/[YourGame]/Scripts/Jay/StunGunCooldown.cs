using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StunGunCooldown : MonoBehaviour
{
    [SerializeField] private float cooldownTime = 5f;  // Total time for the cooldown
    [SerializeField] private Image cooldownImageBackground;  // Background image (black & white)
    [SerializeField] private Image cooldownImageForeground;  // Foreground image (colorful)
    [SerializeField] private TextMeshProUGUI cooldownText;  // Text to display cooldown timer

    private float currentCooldownTime = 0f;

    void Update()
    {
        // If the cooldown is active, reduce the current cooldown time
        if (currentCooldownTime > 0)
        {
            currentCooldownTime -= Time.deltaTime;
        }
        else
        {
            currentCooldownTime = 0f;  // Ensure the cooldown doesn't go below 0
        }

        // Update the foreground image fill based on the current cooldown time
        cooldownImageForeground.fillAmount = currentCooldownTime / cooldownTime;

        // Update the cooldown text to show the remaining time
        cooldownText.text = Mathf.Ceil(currentCooldownTime).ToString();

        // Optionally, you can add some behavior to re-enable the stun gun when cooldown is finished
    }

    // Call this method to start the cooldown process
    public void StartCooldown()
    {
        currentCooldownTime = cooldownTime;
    }
}
