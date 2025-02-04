using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class VisionCone : MonoBehaviour
{
    [SerializeField] private Material VisionConeMaterial;
    [SerializeField] private float VisionRange;
    [SerializeField] private float VisionAngle;
    [SerializeField] private LayerMask Cover;
    [SerializeField] private LayerMask Player;

    [SerializeField] private EnemyMovement enemyMovement;
    [SerializeField] private EnemySpoted enemySpoted;

    [SerializeField] private Slider visionSlider;  // Reference to the slider
    private float currentFill = 0f;  // Current fill value for the slider
    [SerializeField] float fillSpeed = 0.5f;  // Speed at which the slider fills
    private float drainSpeed = 0.1f;  // Speed at which the slider drains

    [SerializeField] private float currentFill_Red = 0.5f;
    [SerializeField] private float currentFill_Yellow = 0.25f;

    private int VisionConeResolution = 120;
    Mesh VisionConeMesh;
    MeshFilter MeshFilter;

    private bool _spoted = false;
    private bool _inRadius = false;

    private bool _stuned = false;
    private float _stunedTime = 0.0f;

    private Image fillImage;  // Reference to the slider's fill image

    void Start()
    {
        transform.AddComponent<MeshRenderer>().material = VisionConeMaterial;
        MeshFilter = transform.AddComponent<MeshFilter>();
        VisionConeMesh = new Mesh();
        VisionAngle = VisionAngle * Mathf.Deg2Rad;

        // Get the fill image component from the slider
        if (visionSlider != null)
        {
            fillImage = visionSlider.fillRect.GetComponent<Image>();
        }
    }

    void Update()
    {
        if (_stuned)
        {
            _stunedTime -= Time.deltaTime;
            if (_stunedTime < 0f)
            {
                _stuned = false;
            }
            return;
        }

        Debug.Log(currentFill);
        DrawVisionCone();

        // Check if player is spotted
        if (_spoted == true)
        {
            enemyMovement.Spoted(); // Stop enemy movement

            // Update the slider when the player is spotted
            currentFill += fillSpeed * Time.deltaTime;
            currentFill = Mathf.Clamp01(currentFill);
            if (visionSlider != null) visionSlider.value = currentFill;

            // Change color based on the fill
            if (fillImage != null)
            {
                if (currentFill >= currentFill_Red)
                {
                    fillImage.color = Color.red;
                }
                else if (currentFill >= currentFill_Yellow)
                {
                    fillImage.color = Color.yellow;
                }
                else
                {
                    fillImage.color = Color.white;
                }
            }

            if (currentFill >= 0.5f && currentFill < 1f)
            {
                enemyMovement.FollowPlayer();
            }

            // Trigger respawn only when the slider is full
            if (currentFill >= 1f)
            {
                enemyMovement.UnSpoted(); // Enemy can move
                enemyMovement.UnFollowPlayer();
                _inRadius = false;
                currentFill = 0;  // Reset the slider after respawn
                enemySpoted.RespawnPlayer();
                visionSlider.value = currentFill;
            }
        }

        // Player is not spotted
        else if (_spoted == false && _inRadius == false)
        {
            enemyMovement.UnSpoted(); // Enemy can move
            enemyMovement.UnFollowPlayer();
            // Gradually drain the fill if the player is not in vision
            currentFill -= drainSpeed * Time.deltaTime;
            currentFill = Mathf.Clamp01(currentFill);  // Clamp to [0, 1]

            visionSlider.value = currentFill;
            if (visionSlider != null) visionSlider.value = currentFill;

        }
    }

    public void InRadius()
    {
        _inRadius = true;
        Debug.Log("In Radius");
    }

    public void OutRadius()
    {
        _inRadius = false;
        Debug.Log("out Radius");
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

                // Adjust how much faster the slider fills based on proximity to the player
                float distanceToPlayer = hit.distance;
                float distanceFactor = Mathf.Clamp01((VisionRange - distanceToPlayer) / VisionRange);
                fillSpeed = Mathf.Lerp(0.5f, 2.0f, distanceFactor);  // Lerp between a minimum and maximum speed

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

    public void Stun(float timer)
    {
        _stuned = true;
        _stunedTime = timer;
        VisionConeMesh.Clear();
    }
}