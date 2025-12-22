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

    public void OnAnyKey()
    {
        SwitchCamera(cameraB);
    }

    void SwitchCamera(CinemachineCamera newCamera)
    {
        cameraA.Priority = 0;
        cameraB.Priority = 0;

        newCamera.Priority = 10; 
    }
}
