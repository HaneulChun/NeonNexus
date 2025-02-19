using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AI;
using FMODUnity;
using Unity.AI.Navigation;
using UnityEngine.UIElements;
using UnityEngine.VFX;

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
    [SerializeField] EventReference BotFollowPlayerSFX;
    [SerializeField] EventReference BotMoveSFX;
    [SerializeField] VisualEffect enemyStunedVFX;

    private FMOD.Studio.EventInstance botMoveSFX;
    private FMOD.Studio.EventInstance botFollowPlayerSFX;


    private int _locationIndex = 0;
    private float _timer = 0f;
    private bool _move = true;
    private bool _rotating = true;

    private bool _stuned = false;
    private float _stunedTime;

    private VisionCone visionCone;
    [HideInInspector] public CapsuleCollider _bigCapsuleCollider;
    private ExclamationMarkUI ExclamationMarkUI;

    private Vector3? _playerLocation;
    private float _currentFollowPlayerTimer;

    void Start()
    {
        // return if their is no agent
        if (agent == null) return;

        _bigCapsuleCollider = GetComponent<CapsuleCollider>();
        if (_bigCapsuleCollider == null)
        {
            _bigCapsuleCollider = gameObject.AddComponent<CapsuleCollider>();
        }

        agent.speed = speed;

        visionCone = GetComponentInChildren<VisionCone>();

        _bigCapsuleCollider.enabled = false;

        botMoveSFX = RuntimeManager.CreateInstance(BotMoveSFX);
        botMoveSFX.start();

        ExclamationMarkUI = GetComponentInChildren<ExclamationMarkUI>();

        if (enemyStunedVFX != null) enemyStunedVFX.SetBool("Name", false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_bigCapsuleCollider == null) return;   
        
        if (_bigCapsuleCollider.enabled == true)
        {
            if (other.CompareTag("Player"))
            {
                //_playerLocation = new Vector3(0f,0f,0f);
                agent.SetDestination(transform.position);
                _playerLocation = null;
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
        if (_bigCapsuleCollider == null) return;

        if (_bigCapsuleCollider.enabled == true)
        {
            if (other.CompareTag("Player"))
            {
                _bigCapsuleCollider.enabled = false;
                if (visionCone._inRadius == true)
                {
                    _bigCapsuleCollider.enabled = true;
                    _playerLocation = null;
                }
            }
        }
    }

    private void Update()
    {
        if (agent == null) return;
        if (_bigCapsuleCollider == null) return;

        if (_stuned == true)
        {
            botMoveSFX.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            agent.velocity = Vector3.zero;
            agent.isStopped = true;
            _stunedTime -= Time.deltaTime;
            if (_stunedTime <= 0f)
            {
                _stuned = false;
                if (enemyStunedVFX != null) enemyStunedVFX.SetBool("Name", false);
                if (!BotStartUpSFX.IsNull) RuntimeManager.PlayOneShot(BotStartUpSFX, transform.position);
                botMoveSFX.start();
            }
            return;
        }

        botMoveSFX.set3DAttributes(FMODUnity.RuntimeUtils.To3DAttributes(transform.position));

        // check if the enemy is following the player
        if (_bigCapsuleCollider.enabled == true)
        {
            if (GameObject.FindWithTag("Player").GetComponent<CapsuleCollider>().enabled == false)
            {
                _currentFollowPlayerTimer = followPlayerTimer / 4;
                _bigCapsuleCollider.enabled = false;
                return;
            }
            _currentFollowPlayerTimer -= Time.deltaTime;
            if (_currentFollowPlayerTimer <= 0f)
            {
                // set where the the player location is
                _playerLocation = GameObject.FindWithTag("Player").transform.position;
                _currentFollowPlayerTimer = followPlayerTimer;
            }
            if (_playerLocation != null)
            {
                MoveTo(_playerLocation.Value);
                LookAt(rotateSpeed, _playerLocation.Value);
            }
            return;
        }

        if (_bigCapsuleCollider.enabled == false)
        {
            _currentFollowPlayerTimer = followPlayerTimer / 4;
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
        if (_bigCapsuleCollider == null) return;
        _bigCapsuleCollider.enabled = true;
        ExclamationMarkUI.ShowExclamationMark();

        if (!botFollowPlayerSFX.isValid())
        {
            botFollowPlayerSFX = RuntimeManager.CreateInstance(BotFollowPlayerSFX);
            botFollowPlayerSFX.start();
        }
        botFollowPlayerSFX.set3DAttributes(FMODUnity.RuntimeUtils.To3DAttributes(transform.position));
    }

    public void UnFollowPlayer()
    {
        if (_bigCapsuleCollider == null) return;
        _bigCapsuleCollider.enabled = false;
        ExclamationMarkUI.HideExclamationMark();

        botFollowPlayerSFX.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        botFollowPlayerSFX.release();
        _playerLocation = null;
    }

    public void Stun(float timer)
    {
        if (enemyStunedVFX != null) enemyStunedVFX.SetBool("Name", true);
        UnFollowPlayer();
        _stuned = true;
        _bigCapsuleCollider.enabled = false;
        _stunedTime = timer;
        _playerLocation = null;
    }
}