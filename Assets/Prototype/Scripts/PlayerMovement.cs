using System;
using Autodesk.Fbx;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using static UnityEngine.UI.Image;

[RequireComponent(typeof(PlayerInput))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float _speed = 20.2f;
    [SerializeField] private GameObject _stun;
    [SerializeField] private float _stunDuration = 1;
    [SerializeField] private float _stunCoolDown = 2;

    private float _stunHitBoxTimer = 0.1f;
    private bool _stunUsed = false;
    private float _stunOnCoolDown;
    private Stun Stun;

    private Rigidbody _rb;
    private float speedX;
    private float speedY;


    public void Start()
    {
        _rb = GetComponent<Rigidbody>();

        _stunOnCoolDown = _stunCoolDown;
        Stun = _stun.GetComponent<Stun>();
        Stun.stun = _stunDuration;
    }

    private void Update()
    {
        speedX = Input.GetAxisRaw("Horizontal") * _speed;
        speedY = Input.GetAxisRaw("Vertical") * _speed;

        // Move player
        _rb.linearVelocity = new Vector3(speedX, _rb.linearVelocity.y, speedY);

        if (_stunUsed == true)
        {
            _stunOnCoolDown -= Time.deltaTime;
            if (_stunOnCoolDown < 0 )
            {
                _stunUsed = false;
                _stunOnCoolDown = _stunCoolDown;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // go to the next level
        if (other.CompareTag("FinishLIne"))
        {
            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(currentSceneIndex + 1);
        }
    }

    private void OnStun()
    {
        if(_stunUsed == false)
        {
            Vector3 hi = transform.forward * 0.6f; // 0.6 units in front of the character
            Vector3 spawnPosition = transform.position + hi;

            GameObject clone = (GameObject)Instantiate(_stun, spawnPosition, Quaternion.identity);
            clone.transform.forward = transform.forward;

            Destroy(clone, _stunHitBoxTimer);

            _stunUsed = true;
        }
    }
}
