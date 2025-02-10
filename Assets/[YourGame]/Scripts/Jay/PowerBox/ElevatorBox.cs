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
    private bool _switch = false;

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

        if (_inputSwitch)
        {
            if (!isActivated && playerInRange && _switch)
            {
                interactionTimer += Time.deltaTime;
                lastUpdateTime = Time.time;
            }

            if (!playerInRange)
            {
                repairSound.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
                repairSound.release();
            }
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
        _inputSwitch = !_inputSwitch;

        if (isActivated || !playerInRange)
        {
            return;
        }

        if (_inputSwitch == true)
        {
            if (!repairSound.isValid())
            {
                repairSound = RuntimeManager.CreateInstance(RepairSFX);
                repairSound.set3DAttributes(FMODUnity.RuntimeUtils.To3DAttributes(transform.position));
                repairSound.start();
                _switch = true;
            }
        }
        else
        {
            repairSound.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            repairSound.release();
            _switch = false;
        }
    }

    private void ActivateBox()
    {
        repairSound.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        repairSound.release();
        Debug.Log("end sound");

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
