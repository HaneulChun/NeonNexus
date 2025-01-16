using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(PlayerInput))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float _speed = 20.2f;
    [SerializeField] private GameObject _stun;

    private Rigidbody _rb;
    private float speedX;
    private float speedY;


    public void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }
    private void Update()
    {
        speedX = Input.GetAxisRaw("Horizontal") * _speed;
        speedY = Input.GetAxisRaw("Vertical") * _speed;

        // Move player
        _rb.linearVelocity = new Vector3(speedX, _rb.linearVelocity.y, speedY);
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
        Debug.Log("HI");
        _stun.transform.position = transform.position;
        Instantiate(_stun, transform.position, Quaternion.identity);
    }
}
