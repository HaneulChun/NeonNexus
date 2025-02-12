using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AI;
using FMODUnity;
using Unity.AI.Navigation;
using UnityEngine.UIElements;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float speed = 7.0f;
    [SerializeField] private float speedBoost = 10.0f;
    [SerializeField] private float stopTimeBefore = 1.0f;
    [SerializeField] private float stopTimeAfter = 1.0f;
    [SerializeField] private float rotateSpeed = 75.0f;

    [SerializeField] private float followPlayerTimer = 0.3f;
    [SerializeField] private List<Transform> locations;
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] EventReference BotStartUpSFX;
    [SerializeField] EventReference BotMoveSFX;

    private FMOD.Studio.EventInstance botMoveSFX;


    private int _locationIndex = 0;
    private float _timer = 0f;
    private bool _move = true;
    private bool _rotating = true;

    private bool _stuned = false;
    private float _stunedTime;

    private VisionCone visionCone;
    [HideInInspector] public CapsuleCollider _capsuleCollider;

    private Vector3 _playerLocation;
    private float _currentFollowPlayerTimer;

    void Start()
    {
        if (agent == null) return;

        _capsuleCollider = GetComponent<CapsuleCollider>();
        if (_capsuleCollider == null)
        {
            _capsuleCollider = gameObject.AddComponent<CapsuleCollider>();
        }

        agent.speed = speed;

        visionCone = GetComponentInChildren<VisionCone>();



        _capsuleCollider = GetComponent<CapsuleCollider>();
        _capsuleCollider.enabled = false;

        _currentFollowPlayerTimer = followPlayerTimer;

        botMoveSFX = RuntimeManager.CreateInstance(BotMoveSFX);
        botMoveSFX.start();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_capsuleCollider.enabled == true)
        {
            if (other.CompareTag("Player"))
            {
                _playerLocation = other.transform.position;
            }
            return;
        }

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

    private void OnTriggerExit(Collider other)
    {
        if (_capsuleCollider.enabled == true)
        {
            if (other.CompareTag("Player"))
            {
                _capsuleCollider.enabled = false;
                if (visionCone._capsuleCollider.enabled == true)
                {
                    _capsuleCollider.enabled = true;
                    visionCone._capsuleCollider.enabled = false;
                }
            }
        }
    }

    private void Update()
    {
        if (agent == null) return;

        if (_stuned == true)
        {
            botMoveSFX.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            agent.velocity = Vector3.zero;
            _stunedTime -= Time.deltaTime;
            if (_stunedTime <= 0f)
            {
                _stuned = false;

                if (!BotStartUpSFX.IsNull) RuntimeManager.PlayOneShot(BotStartUpSFX, transform.position);
                botMoveSFX.start();
            }
            return;
        }

        botMoveSFX.set3DAttributes(FMODUnity.RuntimeUtils.To3DAttributes(transform.position));

        // player is spoted stop enemy
        if (_capsuleCollider.enabled == true)
        {
            _currentFollowPlayerTimer -= Time.deltaTime;
            if (_currentFollowPlayerTimer <= 0f)
            {
                _playerLocation = GameObject.FindWithTag("Player").transform.position;
                _currentFollowPlayerTimer = followPlayerTimer;
            }
            MoveTo(_playerLocation);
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
                LookAt(rotateSpeed, locations[_locationIndex].transform.position);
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
        else if (_move == true)
        {
            if (_locationIndex > locations.Count - 1)
            {
                return;
            }
            MoveTo(locations[_locationIndex].transform.position);
        }


    }

    private void LookAt(float rotationSpeed, Vector3 lookDirection)
    {
        Vector3 position = lookDirection;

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

    private void MoveTo(Vector3 destination)
    {
        agent.SetDestination(destination);
    }

    public void FollowPlayer()
    {
        if (_capsuleCollider == null) return;
        _capsuleCollider.enabled = true;
    }

    public void UnFollowPlayer()
    {
        if (_capsuleCollider == null) return;
        _capsuleCollider.enabled = false;
    }

    public void Stun(float timer)
    {
        _stuned = true;
        _capsuleCollider.enabled = false;
        _stunedTime = timer;
    }
}