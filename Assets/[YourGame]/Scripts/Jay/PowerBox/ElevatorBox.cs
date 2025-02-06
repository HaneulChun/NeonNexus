using FMODUnity;
using UnityEngine;
using UnityEngine.UI;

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


    private Transform icon; // Icon's transform
    private Transform player;  // Player's transform
    private RectTransform sliderRectTransform; // The RectTransform of the slider

    private float currentTimer = 0;
    private float timer = 3f;

    

    void Start()
    {
        sliderRectTransform = uiProgressBar.GetComponent<RectTransform>(); // Get the RectTransform of the Slider
        player = GameObject.FindWithTag("Player").transform;

        // Ensure the slider is hidden at the start
    }

    void Update()
    {
        if (player == null) return;

        // Update the position of the slider above the ElevatorBox
        PositionSliderAboveBox();

        bool playerInRange = Vector3.Distance(player.position, transform.position) <= interactionDistance;

        bool input = Input.GetKey(KeyCode.E);
        if (!isActivated && playerInRange && input)
        {
            currentTimer += Time.deltaTime;
            if (currentTimer > timer)
            {
                if (!RepairSFX.IsNull) RuntimeManager.PlayOneShot(RepairSFX, transform.position);
                currentTimer = 0;
            }
           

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

    private void ActivateBox()
    {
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
