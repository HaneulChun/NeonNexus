using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(PlayerInput))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float _speed = 20.2f;
    [SerializeField] private PlayerLookAt PlayerLookAt;
    [SerializeField] private int _superSpeedAmount = 2;
    
    private bool _superSpeed = false;
    private Rigidbody _rb;
    private float speedX;
    private float speedY;
    private bool _stunPickup = false;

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
        if (_superSpeed)
        {
            speedX = Input.GetAxisRaw("Horizontal") * _speed * _superSpeedAmount;
            speedY = Input.GetAxisRaw("Vertical") * _speed * _superSpeedAmount;
        }
        else
        {
            speedX = Input.GetAxisRaw("Horizontal") * _speed;
            speedY = Input.GetAxisRaw("Vertical") * _speed;
        }
        //Move Player
        _rb.linearVelocity = new Vector3(speedX, _rb.linearVelocity.y, speedY);
    }

    public void OnStun()
    {
        if (_stunPickup == false) return;
        PlayerLookAt.OnStun();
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
    }
}
