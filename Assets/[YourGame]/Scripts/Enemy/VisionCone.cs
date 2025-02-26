using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using System.Collections;

public class VisionCone : MonoBehaviour
{
    [SerializeField] private Material VisionConeMaterial;
    [SerializeField] private float VisionRange;
    [SerializeField] private float VisionAngle;
    [SerializeField] private float followPlayerAt = 0.5f;
    [SerializeField] private float radiusFillSpeed = 2f;
    [SerializeField] private float _playerInvincibleTimer = 6f;
    [SerializeField] private LayerMask Cover;
    [SerializeField] private LayerMask Player;
    [SerializeField] private DetectionManager detectionManager;
    
    public bool noRespawn = false;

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
    
    [HideInInspector] public CapsuleCollider _smallCapsuleCollider;
    [HideInInspector] public bool _inRadius = false;

    private bool _playerInvincible = false;

    private GameObject _musicObject;
    private AudioManager audioManager;

    public void SwapRespawn()
    {
        noRespawn = !noRespawn;
        
        if (noRespawn)
        {
            Debug.Log("Unable to die");
        }

        if (!noRespawn)
        {
            Debug.Log("Able to die");
        }
    }
    
    void Start()
    {
        transform.AddComponent<MeshRenderer>().material = VisionConeMaterial;
        MeshFilter = transform.AddComponent<MeshFilter>();
        VisionConeMesh = new Mesh();
        VisionAngle = VisionAngle * Mathf.Deg2Rad;

        detectionManager = FindFirstObjectByType<DetectionManager>();
        _smallCapsuleCollider = GetComponent<CapsuleCollider>();

        _musicObject = GameObject.Find("Music");
        audioManager = _musicObject.GetComponent<AudioManager>();
    }

    void Update()
    {
        if (noRespawn)
        {
            detectionManager.sliderAmount = 0.0001f;
            _inRadius = false;
            _spotted = false;
        }
        else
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

            if (_playerInvincible) return;

            if (_inRadius == true)
            {
                detectionManager.sliderAmount += Time.deltaTime * radiusFillSpeed;
            }

            if (_spotted == true)
            {
                detectionManager.sliderAmount += detectionManager.drainSpeed * Time.deltaTime;
                detectionManager.sliderAmount += Time.deltaTime * (distanceFactor * distanceFillMultiplier);
            }

            if (_inRadius == true || _spotted == true)
            {
                if (detectionManager.sliderAmount > followPlayerAt)
                {
                    enemyMovement.FollowPlayer();
                    if (audioManager != null)
                    {
                        audioManager.ChaseMusic();
                    }
                }

                // Trigger respawn only when the slider is full
                if (detectionManager.sliderAmount >= 1f)
                {
                    enemySpotted.RespawnPlayer();
                    detectionManager.sliderAmount = 0;
                    enemyMovement.UnFollowPlayer();
                    _playerInvincible = true;
                    StartCoroutine(PlayerInvincibleTimer());

                }
            }

            if (detectionManager.sliderAmount <= 0)
            {
                enemyMovement.UnFollowPlayer();
                if (audioManager != null)
                {
                    audioManager.Music();
                }
            }

            if (enemyMovement._bigCapsuleCollider == null) return;
            if (enemyMovement._bigCapsuleCollider.enabled == true)
            {
                detectionManager.sliderAmount += detectionManager.drainSpeed * Time.deltaTime;
            }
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
        RaycastHit inStartPos;

        Debug.DrawLine(back, front);
        Debug.DrawLine(left, right);
        if (Physics.Linecast(back, front, out inStartPos, Cover) || Physics.Linecast(left, right, out inStartPos, Cover))
        {
            VisionConeMesh.Clear(); 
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
            StartCoroutine(InRadius());
        }
    }

    private IEnumerator InRadius()
    {
        yield return new WaitForSeconds(0.01f);
        _inRadius = false;
    }

    private IEnumerator PlayerInvincibleTimer()
    {
        yield return new WaitForSeconds(_playerInvincibleTimer);
        _playerInvincible = false;
    }
}