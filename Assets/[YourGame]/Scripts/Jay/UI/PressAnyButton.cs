using System.Collections;
using UnityEngine;
using TMPro;

public class PressAnyButton : MonoBehaviour
{
    public TextMeshProUGUI pressAnyKey;
    private bool isFlashing = true;

    void Start()
    {
        // Start flashing effect when the scene starts
        StartCoroutine(FlashText());
    }

    void Update()
    {
        // Check for any key press, ignoring mouse clicks
        if (isFlashing && Input.anyKeyDown && !Input.GetMouseButtonDown(0))
        {
            // Stop flashing and make the text disappear
            pressAnyKey.text = "";
            isFlashing = false;
        }
    }

    private IEnumerator FlashText()
    {
        while (isFlashing)
        {
            // Toggle visibility every second
            pressAnyKey.enabled = !pressAnyKey.enabled;
            yield return new WaitForSeconds(1f); // Adjust flashing speed (1 second here)
        }
    }
}