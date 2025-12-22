using UnityEngine;
using TMPro;

public class DeathCounter : MonoBehaviour
{
    [SerializeField] 
    private TextMeshProUGUI deathText; 

    void Start()
    {
        UpdateDeathText();
    }

    private void UpdateDeathText()
    {
        // Using GameManager's static death count
        deathText.text = GameManager.respawnCount.ToString();
    }
}