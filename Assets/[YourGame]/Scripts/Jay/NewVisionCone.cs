using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using Sprite = UnityEngine.ProBuilder.Shapes.Sprite; // For Slider and UI manipulation

public class NewVisionCone : MonoBehaviour
{
    [SerializeField]
    private float TimeStopedAfterSpoted = 1.0f;
    [SerializeField]
    private float DeathTimer = 3;
    [SerializeField]
    private Material VisionConeMaterial;
    [SerializeField]
    private float VisionRange;
    [SerializeField]
    private float VisionAngle;
    [SerializeField]
    private LayerMask Cover;
    [SerializeField]
    private LayerMask Player;
    [SerializeField]
    private EnemyMovement enemyMovement;
    [SerializeField]
    private EnemySpoted enemySpoted;
    [SerializeField] 
    private Slider DetectionMeter;  // Reference to the detection slider
    [SerializeField] 
    private Image auraImage;  // Aura image UI
    [SerializeField] 
    private TextMeshProUGUI cooldownText;  // Reference to the cooldown text
    [SerializeField] 
    private TextMeshProUGUI deathCounterText;  // Reference to the death counter text
    [SerializeField]
    private GameObject stunGunSymbol; // Place for the stun Gun Symbol
    [SerializeField]
    private float cooldownTime = 5f;  // Cooldown duration
    
    
    private float currentCooldownTime = 0f;  // Current cooldown timer
    private int deathCount = 0;  // Death counter

    private int VisionConeResolution = 120;
    private Mesh VisionConeMesh;
    private MeshFilter MeshFilter;

    private float _spotedTime = 0f;
    private float _unSpotedTime = 0f;
    private bool _spoted = false;

    void Start()
    {
        transform.AddComponent<MeshRenderer>().material = VisionConeMaterial;
        MeshFilter = transform.AddComponent<MeshFilter>();
        VisionConeMesh = new Mesh();
        VisionAngle = VisionAngle * Mathf.Deg2Rad;

        if (DetectionMeter != null)
        {
            DetectionMeter.value = 0f;  // Initialize the slider
        }

        if (deathCounterText != null)
        {
            deathCounterText.text = "Deaths: " + deathCount;  // Initialize the death counter
        }

        if (cooldownText != null)
        {
            cooldownText.text = "Cooldown: " + cooldownTime.ToString("F1") + "s";  // Initialize the cooldown display
        }
    }

    void Update()
    {
        DrawVisionCone();

        // Cooldown management
        if (currentCooldownTime > 0)
        {
            currentCooldownTime -= Time.deltaTime;  // Decrease cooldown over time
            cooldownText.text = "Cooldown: " + Mathf.Max(currentCooldownTime, 0).ToString("F1") + "s";  // Update cooldown display
        }

        // Check if the player is spotted
        if (_spoted)
        {
            _spotedTime += Time.deltaTime;
            enemyMovement.Spoted(); // Stop enemy movement

            // Fill the DetectionMeter based on proximity to the enemy
            float proximityFactor = Mathf.Clamp(1 - (_spotedTime / DeathTimer), 0, 1);
            float distance = Vector3.Distance(transform.position, GameObject.FindWithTag("Player").transform.position);
            float fillSpeed = Mathf.Lerp(0.05f, 0.1f, 1 - (distance / VisionRange));  // Closer = faster fill
            DetectionMeter.value += fillSpeed * proximityFactor * Time.deltaTime;

            // If the DetectionMeter is full, respawn the player and reset cooldown
            if (DetectionMeter.value >= 1)
            {
                enemySpoted.RespawnPlayer();
                deathCount++;  // Increment death count
                if (deathCounterText != null)
                {
                    deathCounterText.text = "Deaths: " + deathCount;  // Update death count UI
                }
                DetectionMeter.value = 0f;
                currentCooldownTime = cooldownTime;  // Reset the cooldown after death
            }
        }
        else
        {
            // Drain the DetectionMeter when the player is not detected
            if (_spotedTime > 0)
            {
                _unSpotedTime += Time.deltaTime;
                if (_unSpotedTime > TimeStopedAfterSpoted)
                {
                    _spotedTime -= Time.deltaTime;
                    DetectionMeter.value -= Time.deltaTime * 0.1f;  // Slowly drain the bar
                }

                if (_spotedTime <= 0)
                {
                    _unSpotedTime = 0;
                    DetectionMeter.value = Mathf.Max(DetectionMeter.value, 0); // Clamp to 0
                }
            }
        }

        // Update the aura color based on the slider value
        UpdateDetectionMeterColor();
    }

    void DrawVisionCone()
    {
        int[] triangles = new int[(VisionConeResolution - 1) * 3];
        Vector3[] Vertices = new Vector3[VisionConeResolution + 1];
        Vertices[0] = Vector3.zero;
        float Currentangle = -VisionAngle / 2;
        float angleIcrement = VisionAngle / (VisionConeResolution - 1);
        float Sine;
        float Cosine;

        _spoted = false;
        for (int i = 0; i < VisionConeResolution; i++)
        {
            Sine = Mathf.Sin(Currentangle);
            Cosine = Mathf.Cos(Currentangle);
            Vector3 RaycastDirection = (transform.forward * Cosine) + (transform.right * Sine);
            Vector3 VertForward = (Vector3.forward * Cosine) + (Vector3.right * Sine);
            RaycastHit hit;

            if (Physics.Raycast(transform.position, RaycastDirection, out hit, VisionRange, Cover))
            {
                Vertices[i + 1] = VertForward * (hit.distance * 0.7f);
            }
            else if (Physics.Raycast(transform.position, RaycastDirection, out hit, VisionRange, Player))
            {
                _spoted = true;
                Vertices[i + 1] = VertForward * (VisionRange * 0.7f);
            }
            else
            {
                Vertices[i + 1] = VertForward * (VisionRange * 0.7f);
            }

            Currentangle += angleIcrement;
        }
        for (int i = 0, j = 0; i < triangles.Length; i += 3, j++)
        {
            triangles[i] = 0;
            triangles[i + 1] = j + 1;
            triangles[i + 2] = j + 2;
        }
        VisionConeMesh.Clear();
        VisionConeMesh.vertices = Vertices;
        VisionConeMesh.triangles = triangles;
        MeshFilter.mesh = VisionConeMesh;
    }

    // Update the color of the DetectionMeter and aura based on the value
    void UpdateDetectionMeterColor()
    {
        float detectionValue = DetectionMeter.value;

        Color meterColor = Color.white;
        if (detectionValue > 0.75f) meterColor = Color.red;
        else if (detectionValue > 0.5f) meterColor = new Color(1f, 0.647f, 0f);  // Orange
        else if (detectionValue > 0.25f) meterColor = Color.yellow;

        // Change the color of the aura image
        if (auraImage != null)
        {
            auraImage.color = meterColor;
        }

        // Optionally change the slider's color to match
        if (DetectionMeter != null)
        {
            DetectionMeter.fillRect.GetComponent<Image>().color = meterColor;
        }
    }
}
