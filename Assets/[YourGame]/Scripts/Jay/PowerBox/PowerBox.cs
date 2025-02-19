using FMODUnity;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using UnityEngine.VFX;
using Slider = UnityEngine.UI.Slider;

[RequireComponent(typeof(PlayerInput))]
public class PowerBox : MonoBehaviour
{
    [SerializeField] private CanvasGroup wrenchIcon; // Icon's transform
    [SerializeField] private CanvasGroup eIcon; // Icon's transform
    [SerializeField] Transform door;
    [SerializeField] VisualEffect repairSparksVFX;
    [SerializeField] VisualEffect[] cableSparksVFX;
    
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
    [SerializeField] EventReference RepairCompleteSFX;


    private Transform player;  // Player's transform
    private RectTransform sliderRectTransform; // The RectTransform of the slider

    bool playerInRange;
    private bool _inputSwitch = false;
    private bool _switch = false;

    void Start()
    {
        // wrenchIcon = GameObject.Find("PowerBox/PB_Canvas/PB_Progress/IMG_All/wrenchIcon").GetComponent<CanvasGroup>();
        // eIcon = GameObject.Find("PowerBox/PB_Canvas/PB_Progress/IMG_All/eIcon").GetComponent<CanvasGroup>();
        // door = GameObject.Find("PowerBox/powerbox/door").GetComponent<Transform>();
        sliderRectTransform = uiProgressBar.GetComponent<RectTransform>(); // Get the RectTransform of the Slider
        player = GameObject.FindWithTag("Player").transform;

        foreach (VisualEffect vfx in cableSparksVFX)
        {
            vfx.SetBool("Powered", false);
        }
        
        repairSparksVFX.SetBool("Sparks", true);
    }

    void Update()
    {
        if (player == null) return;

        // Update the position of the slider and icons above the ElevatorBox
        PositionAllAboveBox();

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
        canvasGroup.alpha = barAlpha;
        wrenchIcon.alpha = playerInRange ? 0f : 1f;
        eIcon.alpha = playerInRange ? 1-barAlpha : 0f;
        wrenchIcon.transform.localScale = Vector3.one * (1f + Mathf.Cos(Time.time * 4f) * 0.2f);

        float fill = interactionTimer / interactionTime;
        uiProgressBar.value = fill;

        if (isActivated == true)
        {
            wrenchIcon.alpha = 0f;
            eIcon.alpha = 0f;
        }

        if (interactionTimer > 0 && !isActivated)
        {
            open();
        }

        if (isActivated)
        {
            close();
        }
    }

    private void open()
    {
        if (door.localRotation.eulerAngles.y < 130f)
        {
            door.Rotate(new Vector3(0f, 100f, 0f) * Time.deltaTime);
        };
    }

    private void close()
    {
        if (door.localRotation.eulerAngles.y > 2f )
        {
            door.Rotate(new Vector3(0f, -100f, 0f) * Time.deltaTime);

            foreach (VisualEffect vfx in cableSparksVFX)
            {
                vfx.SetBool("Powered", true);    
            }

        }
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

        if (!RepairCompleteSFX.IsNull) RuntimeManager.PlayOneShot(RepairCompleteSFX, transform.position);

        isActivated = true;
        
        foreach(VisualEffect vfx in cableSparksVFX)
        {
            vfx.SetBool("Powered", true);
        }
        
        repairSparksVFX.SetBool("Sparks", false);
        
        GameManager.Instance.ActivateElevatorBox();  // Notify the GameManager that a box has been activated
    }

    // Convert the ElevatorBox world position to screen space for UI elements
    private void PositionAllAboveBox()
    {
        // Get the world position of the PowerBox's center
        Vector3 worldPosition = transform.position;

        // Apply an offset above the PowerBox.
        Vector3 offset = Vector3.up * 2f; // Adjust height (you can change this value)
        Vector3 iconWorldPosition = worldPosition + offset;

        // Convert the icon's world position to screen space (2D position for UI)
        Vector3 screenPosition = Camera.main.WorldToScreenPoint(iconWorldPosition);

        // Ensure the screen position is valid
        if (screenPosition.z > 0) // This checks if the icon is in front of the camera
        {
            // Set the icon's position in screen space
            wrenchIcon.transform.position = screenPosition;
            eIcon.transform.position = screenPosition;

            // Set the slider's position in screen space (same as icons)
            sliderRectTransform.position = screenPosition;
        }
        else
        {
            //handle cases where the icon is behind the camera
            wrenchIcon.alpha = 0f;
            eIcon.alpha = 0f;
        }
    }
}
