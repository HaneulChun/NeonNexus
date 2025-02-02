using TMPro;  // Import TextMeshPro namespace
using UnityEngine;

public class ElevatorBoxStatus : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI boxStatusText; 
    private int remainingBoxes = 3; // 
    private bool firstBoxRepaired = false;

    void Start()
    {
        UpdateBoxStatusText();
    }

    public void BoxRepaired()
    {
        if (!firstBoxRepaired)
        {
            firstBoxRepaired = true;
            boxStatusText.gameObject.SetActive(true); 
        }

        remainingBoxes--;
        UpdateBoxStatusText();
    }

    private void UpdateBoxStatusText()
    {
        boxStatusText.text = "Remaining Boxes: " + remainingBoxes.ToString();
    }
}