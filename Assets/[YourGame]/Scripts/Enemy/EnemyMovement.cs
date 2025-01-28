using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AI;
using Unity.AI.Navigation;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField]
    private float speed = 7.0f;
    [SerializeField]
    private float stopTimeBefore = 1.0f;
    [SerializeField]
    private float stopTimeAfter = 1.0f;
    [SerializeField]
    private float rotateSpeed = 75.0f;
    [SerializeField]
    private List<Transform> locations;
    [SerializeField]
    private NavMeshSurface surfaceGround;
    [SerializeField]
    private NavMeshSurface surfaceAir;
    [SerializeField]
    private NavMeshAgent agent;
    [SerializeField] private float speed = 7.0f;
    [SerializeField] private float speedBoost = 10.0f;
    [SerializeField] private float stopTimeBefore = 1.0f;
    [SerializeField] private float stopTimeAfter = 1.0f;
    [SerializeField] private float rotateSpeed = 75.0f;
    [SerializeField] private List<Transform> locations;
    [SerializeField] private NavMeshSurface navMeshSurface;
    [SerializeField] private NavMeshAgent agent;
    [SerializeField]
    private bool Airbot = false;


    private NavMeshData navMeshData1;
    private NavMeshData navMeshData2;

    private int _locationIndex = 0;
    private float _timer = 0f;
    private bool _move = true;
    private bool _rotating = true;
    private bool _spoted = false;

    private bool _stuned = false;
    private float _stunedTime;

    void Start()
    {
        agent.speed = speed;

        if (Airbot)
        {
            surfaceAir.BuildNavMesh();
            navMeshData1 = surfaceAir.navMeshData;

            SetAgentNavMesh(navMeshData1);
        }
        else
        {
            surfaceGround.BuildNavMesh();
            navMeshData2 = surfaceGround.navMeshData;

            SetAgentNavMesh(navMeshData2);
        }
    }

    void SetAgentNavMesh(NavMeshData navMeshData)
    {
        // Remove all existing NavMeshData
        NavMesh.RemoveAllNavMeshData();

        // Add the specified NavMeshData to the system
        NavMesh.AddNavMeshData(navMeshData);

        // Recalculate the agent's path to ensure it follows the new NavMesh
        agent.SetDestination(agent.transform.position);  // You can also use a new target here
    }

    private void OnTriggerEnter(Collider other)
    {
        // check if enemy reaches the location
        if (other.transform == locations[_locationIndex])
        {
            // check if the next location is added and its not empty
            if (_locationIndex + 1 < locations.Count && locations[_locationIndex + 1] != null)
            {
                // if the tag is not finish enemy wont stop
                if (other.CompareTag("Finish"))
                {
                    _locationIndex++;
                    _move = false;
                    _timer = stopTimeBefore;
                }
            }
            // next location is back to the first location
            else
            {
                _locationIndex = 0;
                _move = false;
            }
        }

        if (other.CompareTag("EnemySpeedBoost"))
        {
            agent.speed = speedBoost;
        }
        if (other.CompareTag("EnemyNormalSpeed"))
        {
            agent.speed = speed;
        }
    }

    private void Update()
    {
        if (_stuned == true)
        {
            agent.velocity = Vector3.zero;
            _stunedTime -= Time.deltaTime;
            if (_stunedTime <= 0f)
            {
                _stuned = false;
            }
            return;
        }
        // player is spoted stop enemy
        if (_spoted == true)
        {
            agent.velocity = Vector3.zero;
            return;
        }

        agent.isStopped = false;

        // enemy _move stop after hitting the location
        if (_move == false)
        {
            _timer += Time.deltaTime;

            // stop after reaching the location (n seconds)
            if (_timer >= stopTimeBefore && _rotating == true)
            {
                LookAt(rotateSpeed);
            }
            // stop after rotating towards the next location (n seconds)
            else if (_timer >= stopTimeAfter && _rotating == false)
            {
                _timer = 0f;
                _move = true;
                _rotating = true;
            }
        }
        // enemy goes to the location 
        else if (_move == true && _spoted == false)
        {
            agent.SetDestination(locations[_locationIndex].transform.position);
        }
    }

    private void LookAt(float rotationSpeed)
    {
        Vector3 position = locations[_locationIndex].transform.position;

        // calculate what direction the enemy will look at
        Vector3 direction = position - transform.position;

        // dont look up or down
        direction.y = 0;

        // Calculate the target rotation
        Quaternion targetRotation = Quaternion.LookRotation(direction);

        // Smoothly rotate toward the target rotation using Lerp
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

        if (Quaternion.Angle(transform.rotation, targetRotation) < 0.1f)
        {
            _timer = 0f;
            _rotating = false;
        }
    }

    public void Spoted()
    {
        _spoted = true;
    }

    public void UnSpoted()
    {
        _spoted = false;
    }

    public void Stun(float timer)
    {
        _stuned = true;
        _stunedTime = timer;
    }
}