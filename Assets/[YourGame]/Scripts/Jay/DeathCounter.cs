using TMPro;  // Import TextMeshPro namespace
using UnityEngine;

public class DeathCounter : MonoBehaviour
{
    [SerializeField] 
    private TextMeshProUGUI deathText; // Use TextMeshProUGUI for the death count text
    private int deathCount = 0;

    void Start()
    {
        UpdateDeathText();
    }

    public void IncrementDeathCount()
    {
        deathCount++;
        UpdateDeathText();
    }

    private void UpdateDeathText()
    {
        deathText.text = "Deaths: " + deathCount.ToString();
    }
}