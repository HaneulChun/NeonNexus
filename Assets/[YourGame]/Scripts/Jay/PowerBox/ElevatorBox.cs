using FMODUnity;
using FMOD.Studio;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class ElevatorBox : MonoBehaviour
{
    public Slider uiProgressBar;  // Reference to the Slider (progress bar)
    public CanvasGroup canvasGroup;
    public float interactionDistance = 3f;  // Distance to interact with the elevator box
    public float interactionTime = 5f;  // Time to fill the progress bar
    public float interactionTimer = 0f;
    public float showDuration = 1f;
    private bool isActivated = false;
    private float lastUpdateTime = 100f;

    [SerializeField] EventReference RepairSFX;
    private FMOD.Studio.EventInstance repairSound;


    private Transform icon; // Icon's transform
    private Transform player;  // Player's transform
    private RectTransform sliderRectTransform; // The RectTransform of the slider

    bool playerInRange;
    private bool _inputSwitch = false;

    void Start()
    {
        sliderRectTransform = uiProgressBar.GetComponent<RectTransform>(); // Get the RectTransform of the Slider
        player = GameObject.FindWithTag("Player").transform;
    }

    void Update()
    {
        if (player == null) return;

        // Update the position of the slider above the ElevatorBox
        PositionSliderAboveBox();

        playerInRange = Vector3.Distance(player.position, transform.position) <= interactionDistance;

        if (!isActivated && playerInRange && _inputSwitch)
        {
            interactionTimer += Time.deltaTime;
            lastUpdateTime = Time.time;
        }

        if (!isActivated && interactionTimer >= interactionTime)
        {
            ActivateBox();
        }

        float timeSinceUpdate = Mathf.Abs(Time.time - lastUpdateTime);
        float barAlpha = timeSinceUpdate / showDuration;
        barAlpha = 1f - Mathf.Clamp01(barAlpha);
        //iconAlpha = 1f - Mathf.Clamp01(iconAlpha);
        canvasGroup.alpha = barAlpha;

        float fill = interactionTimer / interactionTime;
        uiProgressBar.value = fill;
    }

    private void OnInteract()
    {
        if (!isActivated && !playerInRange)
        {
            Debug.Log("retunr");
            return;
        }

        if (_inputSwitch == false)
        {
            if (!repairSound.isValid())
            {
                //FMODUnity.RuntimeManager.CreateInstance(RepairSFX); // Create an instance if it's not already created
                //FMOD.Studio.EventInstance repairSound = RuntimeManager.CreateInstance(RepairSFX);
                //repairSound.start();  // Start the sound
                //RuntimeManager.PlayOneShot(RepairSFX, transform.position);
                repairSound = RuntimeManager.CreateInstance(RepairSFX);
                repairSound.set3DAttributes(FMODUnity.RuntimeUtils.To3DAttributes(transform.position));
                repairSound.start();
                Debug.Log("Start sound");
            }
        }
        else
        {
            if (repairSound.isValid())  // Only stop the sound if it's playing
            {
                repairSound.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);  // Stop immediately
                repairSound.release();  // Release the instance
                Debug.Log("Stop sound");
            }
        }

        _inputSwitch = !_inputSwitch;
    }

    private void ActivateBox()
    {
        repairSound.release();

        isActivated = true;
        GameManager.Instance.ActivateElevatorBox();  // Notify the GameManager that a box has been activated
    }

    private void PositionSliderAboveBox()
    {
        // Convert the ElevatorBox world position to screen space position for the slider
        Vector3 screenPosition = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 2); // Move slider up by 2 units (adjust as necessary)

        // Set the slider's position in screen space
        sliderRectTransform.position = screenPosition;
    }
}
