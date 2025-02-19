using UnityEngine;
using TMPro;

public class DeathCounter : MonoBehaviour
{
    [SerializeField] 
    private TextMeshProUGUI deathText; 

    void Start()
    {
        // Directly using GameManager's static respawnCount for carrying over the value across scenes
        UpdateDeathText();
    }

    private void UpdateDeathText()
    {
        // Use GameManager's static death count
        deathText.text = GameManager.respawnCount.ToString();
    }
}