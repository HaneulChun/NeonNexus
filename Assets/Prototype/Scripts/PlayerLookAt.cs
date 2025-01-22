using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PlayerLookAt : MonoBehaviour
{
    // LayerMask is used to filter Raycast checks
    [SerializeField] private LayerMask _groundMask;
    [SerializeField] private GameObject _stun;
    [SerializeField] private float _stunDuration = 1;
    [SerializeField] private float _stunCoolDown = 2;

    private Vector3 hitPoint;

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
        if (_stunUsed == true)
        {
            _stunOnCoolDown -= Time.deltaTime;
            if (_stunOnCoolDown < 0)
            {
                _stunUsed = false;
                _stunOnCoolDown = _stunCoolDown;
            }
        }

        Ray mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hitInfo;

        if (Physics.Raycast(mouseRay, out hitInfo, Mathf.Infinity, _groundMask))
        {
            hitPoint = hitInfo.point;
        }

        // calculate what direction the player will look at
        Vector3 direction = hitPoint - transform.position;
        // dont look up or down
        direction.y = 0;
        // look forward
        transform.forward = direction;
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
        if (_stunUsed == false)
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
