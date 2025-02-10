using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class VisionCone : MonoBehaviour
{
    [SerializeField] private Material VisionConeMaterial;
    [SerializeField] private float VisionRange;
    [SerializeField] private float VisionAngle;
    [SerializeField] private float followPlayerAt = 0.5f;
    [SerializeField] private float radiusFillSpeed = 2f;
    [SerializeField] private LayerMask Cover;
    [SerializeField] private LayerMask Player;
    [SerializeField] private DetectionManager detectionManager;

    [SerializeField] private EnemyMovement enemyMovement;
    [FormerlySerializedAs("enemySpoted")] [SerializeField] private EnemySpoted enemySpotted;
    
    [SerializeField] float fillSpeed = 0.5f;  // Speed at which the slider fills
    [SerializeField] private float distanceFillMultiplier = 1.5f;
    private float distanceFactor = 0.0f;

    private int VisionConeResolution = 120;
    Mesh VisionConeMesh;
    MeshFilter MeshFilter;

    private bool _spotted = false;

    private bool _stunned = false;
    private float _stunnedTime = 0.0f;
    
    private CapsuleCollider _capsuleCollider;
    private bool _inRadius = false;


    void Start()
    {
        transform.AddComponent<MeshRenderer>().material = VisionConeMaterial;
        MeshFilter = transform.AddComponent<MeshFilter>();
        VisionConeMesh = new Mesh();
        VisionAngle = VisionAngle * Mathf.Deg2Rad;

        detectionManager = FindFirstObjectByType<DetectionManager>();
        enemyMovement.UnSpoted(); // Enemy can move
    }

    void Update()
    {
        if (_stunned)
        {
            _stunnedTime -= Time.deltaTime;
            if (_stunnedTime < 0f)
            {
                _stunned = false;
            }
            return;
        }

        DrawVisionCone();

        if (_inRadius == true)
        {
            detectionManager.sliderAmount += Time.deltaTime * radiusFillSpeed;
        }

        if (_spotted == true)
        {
            detectionManager.sliderAmount += detectionManager.drainSpeed * Time.deltaTime;
            detectionManager.sliderAmount += Time.deltaTime * (distanceFactor*distanceFillMultiplier);
            enemyMovement.Spoted(); // Stop enemy movement
        }

        if (_inRadius == true || _spotted == true)
        {
            if (detectionManager.sliderAmount > followPlayerAt)
            {
                enemyMovement.FollowPlayer();
            }

            // Trigger respawn only when the slider is full
            if (detectionManager.sliderAmount >= 1f)
            {
                enemySpotted.RespawnPlayer();
                detectionManager.sliderAmount = 0;
                enemyMovement.UnSpoted(); // Enemy can move
                enemyMovement.UnFollowPlayer();

            }
        }

        if (enemyMovement._capsuleCollider == null) return;

        if (enemyMovement._capsuleCollider.enabled == true)
        {
            detectionManager.sliderAmount += detectionManager.drainSpeed * Time.deltaTime;
        }

        if (_spotted == false)
        {
            enemyMovement.UnSpoted();
        }

        if (detectionManager.sliderAmount <= 0)
        {
            enemyMovement.UnFollowPlayer();
        }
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

        Vector3 front = new Vector3(transform.position.x + 0.2f, transform.position.y, transform.position.z);
        Vector3 back = new Vector3(transform.position.x - 0.2f, transform.position.y, transform.position.z);
        Vector3 left = new Vector3(transform.position.x, transform.position.y, transform.position.z + 0.2f);
        Vector3 right = new Vector3(transform.position.x, transform.position.y, transform.position.z - 0.2f);

        // Use Debug.DrawLine to visualize the lines in the scene
        Debug.DrawLine(back, front, Color.green);
        Debug.DrawLine(left, right, Color.green);

        // Perform Linecast (or Raycast) to detect objects
        RaycastHit temp;

        // Correct raycasting directions: front to back, left to right
        if (Physics.Linecast(back, front, out temp, Cover) || Physics.Linecast(left, right, out temp, Cover))
        {
            Debug.Log("Object detected!");
            VisionConeMesh.Clear(); // Clear the vision cone mesh (or take any other action)
            return;
        }

        _spotted = false;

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
                _spotted = true;

                // Adjust how much faster the slider fills based on proximity to the player
                float distanceToPlayer = hit.distance * 0.7f;
                distanceFactor = Mathf.Clamp01((VisionRange - distanceToPlayer) / VisionRange);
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
        _stunned = true;
        _stunnedTime = timer;
        VisionConeMesh.Clear();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _inRadius = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _inRadius = false;
        }
    }
}