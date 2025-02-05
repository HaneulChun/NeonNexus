using UnityEngine;
using FMODUnity;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(PlayerInput))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float _speed = 20.2f;
    [SerializeField] private PlayerLookAt PlayerLookAt;
    [SerializeField] private int _superSpeedAmount = 2;

    [SerializeField] EventReference AttackSFX;
    [SerializeField] EventReference MovingSFX;

    private bool _superSpeed = false;
    private Rigidbody _rb;
    private float speedX;
    private float speedY;
    private bool _canMove = true;

    private bool _stunPickup = false;
    private bool _canHide = false;
    private bool _hiden = false;

    public void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }

   /// <summary>
    /// Called in inspector by "
    /// </summary>
    public void SwapSuperSpeed()
    {
        _superSpeed = !_superSpeed;
    }

    private void Update()
    {
        if (_canMove)
        {
            if (_superSpeed)
            {
                //if (!MovingSFX.IsNull) RuntimeManager.PlayOneShot(MovingSFX, transform.position);

                speedX = Input.GetAxisRaw("Horizontal") * _speed * _superSpeedAmount;
                speedY = Input.GetAxisRaw("Vertical") * _speed * _superSpeedAmount;
            }
            else
            {
                //if (!MovingSFX.IsNull) RuntimeManager.PlayOneShot(MovingSFX, transform.position);

                speedX = Input.GetAxisRaw("Horizontal") * _speed;
                speedY = Input.GetAxisRaw("Vertical") * _speed;
            }
            //Move Player
            _rb.linearVelocity = new Vector3(speedX, _rb.linearVelocity.y, speedY);
        }
        else
        {
            _rb.linearVelocity = Vector3.zero;
        }
    }

    public void OnStun()
    {
        if (!AttackSFX.IsNull) RuntimeManager.PlayOneShot(AttackSFX, transform.position);

        if (_stunPickup == false) return;
        PlayerLookAt.OnStun();
    }

    public void OnSprint()
    {
        if (_canHide && _hiden == true)
        {
            GetComponent<CapsuleCollider>().enabled = true;
            Renderer[] renderers = GetComponentsInChildren<Renderer>();
            foreach (Renderer renderer in renderers)
            {
                renderer.enabled = true;
            }
            _canMove = true;
            _hiden = false;
        }
        else if (_canHide == true)
        {
            GetComponent<CapsuleCollider>().enabled = false;
            Renderer[] renderers = GetComponentsInChildren<Renderer>();
            foreach (Renderer renderer in renderers)
            {
                renderer.enabled = false;
            }
            _canMove = false;
            _hiden = true;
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

        if (other.CompareTag("StunPickup"))
        {
            _stunPickup = true;
            Destroy(other.gameObject);
        }

        if (other.CompareTag("Closet"))
        {
            _canHide = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Closet"))
        {
            _canHide = false;
        }
    }
}
