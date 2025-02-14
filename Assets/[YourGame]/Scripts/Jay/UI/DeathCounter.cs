using UnityEngine;
using TMPro;

public class DeathCounter : MonoBehaviour
{
    [SerializeField] 
    private TextMeshProUGUI deathText; 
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
        deathText.text = deathCount.ToString();
    }
}