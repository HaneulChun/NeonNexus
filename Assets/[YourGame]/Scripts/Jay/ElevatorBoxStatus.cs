using TMPro;  // Import TextMeshPro namespace
using UnityEngine;

public class ElevatorBoxStatus : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI boxStatusText; // Use TextMeshProUGUI for the text showing box status
    private int remainingBoxes = 3; // Set this dynamically as needed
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
            boxStatusText.gameObject.SetActive(true); // Show text when the first box is repaired
        }

        remainingBoxes--;
        UpdateBoxStatusText();
    }

    private void UpdateBoxStatusText()
    {
        boxStatusText.text = "Remaining Boxes: " + remainingBoxes.ToString();
    }
}