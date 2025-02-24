using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

[RequireComponent(typeof(PlayerInput))]
public class MainMenuCameraController : MonoBehaviour
{
    public CinemachineCamera cameraA;
    public CinemachineCamera cameraB;

    private CinemachineBrain brain;
    private PlayerInput playerInput;

    void Start()
    {
        brain = Camera.main.GetComponent<CinemachineBrain>();
    }

    public void OnJump()
    {
        Debug.Log("Any key pressed! Moving forward.");
        SwitchCamera(cameraB);
    }

    void SwitchCamera(CinemachineCamera newCamera)
    {
        // Set the priority of the new camera higher than the current one
        cameraA.Priority = 0;
        cameraB.Priority = 0;

        newCamera.Priority = 10;  // Set this camera's priority to a higher value

        // Cinemachine will handle the blend automatically based on the set blend configuration
    }
}
