using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public bool nearElevatorBox = false;  // To check if the player is near an elevator box
    private ElevatorBox currentElevatorBox;
    private bool isHoldingButton = false;  // Whether the button is being held

    //protected void Update()
    //{
    //    if (nearElevatorBox)
    //    {
    //        if (Input.GetKey(KeyCode.E))  // Check if the player is holding down the "E" button
    //        {
    //            if (!isHoldingButton)
    //            {
    //                isHoldingButton = true;
    //                currentElevatorBox.StartInteraction();  // Start interaction when button is first pressed
    //            }
    //            currentElevatorBox.UpdateInteraction();  // Continue interaction as long as the button is held
    //        }
    //        else
    //        {
    //            if (isHoldingButton)
    //            {
    //                isHoldingButton = false;
    //                currentElevatorBox.StopInteraction();  // Stop interaction when the button is released
    //            }
    //        }
    //    }
    //}

    //private void OnTriggerEnter(Collider other)
    //{
    //    if (other.CompareTag("ElevatorBox"))
    //    {
    //        currentElevatorBox = other.GetComponent<ElevatorBox>();  // Get the ElevatorBox component
    //    }
    //}

    //private void OnTriggerExit(Collider other)
    //{
    //    if (other.CompareTag("ElevatorBox"))
    //    {
    //        currentElevatorBox = null;  // Reset the elevator box when leaving the trigger
    //    }
    //}
}
