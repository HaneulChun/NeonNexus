using UnityEngine;
using UnityEngine.UI;

public class UIProgressBar : MonoBehaviour
{
    public Slider progressBar;  // The progress bar UI element
    public Transform elevatorBox;  // The elevator box this progress bar is attached to
    public Vector3 offset = new(0, 2, 0);  // Offset above the box
    public CanvasGroup canvasGroup;
    public AnimationCurve fadeCurve;
    private Camera mainCamera;

    private float _lastUpdateTime = -Mathf.Infinity;

    void Start()
    {
        mainCamera = Camera.main;  // Reference to the main camera
        //progressBar.gameObject.SetActive(false);  // Hide the progress bar at the start

        //// Ensure the camera is orthographic for a top-down view
        //if (!mainCamera.orthographic)
        //{
        //    mainCamera.orthographic = true;
        //}
    }

    void Update()
    {
        float timeSinceUpdate = Time.time - _lastUpdateTime;
        canvasGroup.alpha = fadeCurve.Evaluate(timeSinceUpdate);

        if (elevatorBox != null)
        {
            // Get the world position of the elevator box + offset, considering a top-down perspective
            Vector3 worldPosition = elevatorBox.position + offset;

            // Convert world position to screen space (2D)
            Vector3 screenPosition = mainCamera.WorldToScreenPoint(worldPosition);

            // Ensure that the Z coordinate does not affect positioning
            screenPosition.z = 0;

            // Check if the progress bar is within screen bounds
            if (screenPosition.x >= 0 && screenPosition.x <= Screen.width &&
                screenPosition.y >= 0 && screenPosition.y <= Screen.height)
            {
                // Set the position of the progress bar on screen
                progressBar.transform.position = screenPosition;
            }
            //else
            //{
            //    // Hide the progress bar if it's off-screen
            //    progressBar.gameObject.SetActive(false);
            //}
        }
    }

    public void SetProgress(float progress)
    {
        progressBar.value = progress;  // Update the progress bar's value
        _lastUpdateTime = Time.time;
    }
}
