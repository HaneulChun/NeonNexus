using System;
using System.Collections;
using UnityEngine;
using TMPro;
using Random = UnityEngine.Random;

public class Fonts : MonoBehaviour
{
    [SerializeField] public TMP_Text titleText; // Reference to the TextMeshPro component
    [SerializeField] public TMP_Text playAgainText; // Reference to the TextMeshPro component
    [SerializeField] public TMP_Text mainMenuText; // Reference to the TextMeshPro component
    [SerializeField] public TMP_Text quitText; // Reference to the TextMeshPro component
    [SerializeField] public float transitionSpeed = 1f; // Speed at which the glow changes
    [SerializeField] public TMP_Text[] allText; // Array of TMP_Text components

    private void Start()
    {
        if (allText != null && allText.Length > 0)
        {
            // Start the glow change coroutine
            StartCoroutine(SmoothGlowTransition());
        }
    }

    private IEnumerator SmoothGlowTransition()
    {
        // Random initial glow color and intensity
        Color startGlowColor = new Color(Random.value, Random.value, Random.value);
        Color targetGlowColor = new Color(Random.value, Random.value, Random.value);
        float startGlowIntensity = Random.Range(0.0f, 1.0f); // Glow intensity range from 0 to 1
        float targetGlowIntensity = Random.Range(0.0f, 1.0f);

        float timeElapsed = 0f;

        while (timeElapsed < 1f)
        {
            // Smoothly interpolate between the two glow colors and intensities for each text element
            foreach (TMP_Text text in allText)
            {
                if (text != null && text.fontMaterial != null)
                {
                    text.fontMaterial.SetColor("_GlowColor", Color.Lerp(startGlowColor, targetGlowColor, timeElapsed));
                    text.fontMaterial.SetFloat("_GlowPower", Mathf.Lerp(startGlowIntensity, targetGlowIntensity, timeElapsed));
                }
            }

            timeElapsed += Time.deltaTime * transitionSpeed;

            yield return null;
        }

        // Ensure the final glow color and intensity are set for each text element
        foreach (TMP_Text text in allText)
        {
            if (text != null && text.fontMaterial != null)
            {
                text.fontMaterial.SetColor("_GlowColor", targetGlowColor);
                text.fontMaterial.SetFloat("_GlowPower", targetGlowIntensity);
            }
        }

        // After reaching target, you can loop this or call again after a delay if needed
        StartCoroutine(SmoothGlowTransition());
    }
}
