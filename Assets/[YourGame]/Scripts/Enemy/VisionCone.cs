using Unity.VisualScripting;
using UnityEngine;

public class VisionCone : MonoBehaviour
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

    private int VisionConeResolution = 120;
    Mesh VisionConeMesh;
    MeshFilter MeshFilter;

    private float _spotedTime = 0f;
    private float _unSpotedTime = 0f;
    private bool _spoted = false;
    
    //Debug code~
    private bool _visionActive = true;

    private bool _stuned = false;
    private float _stunedTime = 0.0f;

    void Start()
    {
        transform.AddComponent<MeshRenderer>().material = VisionConeMaterial;
        MeshFilter = transform.AddComponent<MeshFilter>();
        VisionConeMesh = new Mesh();
        VisionAngle = VisionAngle * Mathf.Deg2Rad;
    }

    public void SwapInvisibility()
    {
        _visionActive = !_visionActive;
    }

    void Update()
    {
        if (_visionActive == false)
        {}else
        { 
            DrawVisionCone();
        }
        
        if (_stuned) 
        {
            _stunedTime -= Time.deltaTime;
            if (_stunedTime < 0f)
            {
                _stuned = false;
            }
            return;
        }


        DrawVisionCone();

        // check if player is spoted
        if (_spoted == true)
        {
            _spotedTime += Time.deltaTime;
            enemyMovement.Spoted(); // stop enemy 

            if (_spotedTime >= DeathTimer)
            {
                enemySpoted.RespawnPlayer();
                _spotedTime = 0;
                enemyMovement.UnSpoted(); // enemy can move
            }
        }
        // player is not spoted
        else if (_spoted == false) 
        { 
            // if player was spoted
            if (_spotedTime > 0)
            {
                _unSpotedTime += Time.deltaTime; 

                // if timer reaches the timelimit
                if (_unSpotedTime > TimeStopedAfterSpoted)
                {
                    _spotedTime -= Time.deltaTime; // spoted time goes down
                }
                if (_spotedTime <= 0)
                {
                    _unSpotedTime = 0;
                }
            }
            // player was not spoted for a long time
            if (_unSpotedTime <= 0)
            {
                enemyMovement.UnSpoted(); // enemy can move
                _spotedTime = 0;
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

    public void Stun(float timer)
    {
        _stuned = true;
        _stunedTime = timer;
        VisionConeMesh.Clear();
    }
}