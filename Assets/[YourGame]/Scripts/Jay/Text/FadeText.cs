using System.Collections;
using UnityEngine;
using TMPro;

public class FadeText : MonoBehaviour
{
    [SerializeField] public TextMeshProUGUI TMP_Feedback;
    
    private Coroutine fadeCoroutine; // Reference to the currently running coroutine
    private string previousText = ""; // To track the previous text value

    private void Start()
    {
        TMP_Feedback = GameObject.Find("Player/DebugMenu/DebugCanvas/Debug_BG/TMP_All/TMP_Feedback").GetComponent<TextMeshProUGUI>();
    }

    private void Update()
    {
        // Check if the text has changed
        if (TMP_Feedback.text != previousText)
        {
            previousText = TMP_Feedback.text; // Update the previous text
            
            // If a fade coroutine is already running, stop it
            if (fadeCoroutine != null)
            {
                StopCoroutine(fadeCoroutine);
            }

            // Start the fade text coroutine again
            fadeCoroutine = StartCoroutine(FadeTextAway(2f)); // Delay of 2 seconds before fade starts
        }
    }

    public IEnumerator FadeTextAway(float delay)
    {
        // Wait for the delay before starting the fade
        yield return new WaitForSeconds(delay);
        
        // Store the initial color of the text
        Color originalColor = TMP_Feedback.color;
        
        // Loop for fading the text to transparent
        float fadeDuration = 1f; // Fade duration in seconds
        float timeElapsed = 0f;
        
        while (timeElapsed < fadeDuration)
        {
            timeElapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(originalColor.a, 0f, timeElapsed / fadeDuration);
            TMP_Feedback.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            yield return null; // Wait for the next frame
        }
        
        // After fade completes, make sure the text is fully transparent
        TMP_Feedback.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0f);
        
        // Clear the text and reset alpha back to 1
        TMP_Feedback.text = ""; // Clear the text
        TMP_Feedback.color = new Color(originalColor.r, originalColor.g, originalColor.b, 1f); // Reset alpha to 1 (fully opaque)
    }
}
