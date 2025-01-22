using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public Interactable interactable;  // Reference to the interactable object

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            interactable.StartInteraction();  // Start filling the bar
        }
        else if (Input.GetKeyUp(KeyCode.E))
        {
            interactable.StopInteraction();  // Stop filling the bar
        }
    }
}