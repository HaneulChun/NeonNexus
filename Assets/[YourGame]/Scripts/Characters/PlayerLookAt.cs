using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using FMODUnity;
using TMPro;
using UnityEngine.Serialization;

public class PlayerLookAt : MonoBehaviour
{
    // LayerMask is used to filter Raycast checks
    [SerializeField] private LayerMask _groundMask;
    [SerializeField] private GameObject _stun;
    [SerializeField] private float _stunWidth = 0.6f;
    [SerializeField] private float _stunLength = 2.2f;
    [SerializeField] private float _stunDuration = 1;
    [SerializeField] private float _stunCoolDown = 2;
    [SerializeField] EventReference AttackSFX;
    [FormerlySerializedAs("_image")] [SerializeField] private Image _stunGun_Img;
    [FormerlySerializedAs("_cdNumber")] [SerializeField] private TextMeshProUGUI _stunGun_num;

    private Vector3 hitPoint;

    private float _stunHitBoxTimer = 0.1f;
    private bool _stunUsed = false;
    private float _stunOnCoolDown;
    private Stun Stun;

    private Rigidbody _rb;
    private float speedX;
    private float speedY;

    private PlayerMovement playerMovement;

    public void Start()
    {
        _stunGun_Img = GameObject.Find("stunGun_Img").GetComponent<Image>();
        _stunGun_num =  GameObject.Find("stunGun_num").GetComponent<TextMeshProUGUI>();

        playerMovement = GetComponentInParent<PlayerMovement>();

        _rb = GetComponent<Rigidbody>();

        _stunOnCoolDown = _stunCoolDown;
        Stun = _stun.GetComponent<Stun>();
        Stun.stun = _stunDuration;
    }

    private void Update()
    {
        if (playerMovement._canMove == false) return;
        //This matches the cooldown to the image color and adds the number in cooldown above it.
        _stunGun_Img.fillAmount = 1- (_stunOnCoolDown / _stunCoolDown);
        _stunGun_num.text = (Mathf.Round(_stunOnCoolDown * 100) / 100).ToString();

        if (_stunOnCoolDown == _stunCoolDown)
        {
            _stunGun_Img.fillAmount = 1;
            _stunGun_num.text = "";
        }
        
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

    public void OnStun()
    {
        if (playerMovement._canMove == false) return;

        if (_stunUsed == false)
        {
            if (!AttackSFX.IsNull) RuntimeManager.PlayOneShot(AttackSFX, transform.position);

            Vector3 offSet = transform.forward * (_stunLength * 0.5f);
            Vector3 spawnPosition = transform.position + offSet;

            GameObject clone = (GameObject)Instantiate(_stun, spawnPosition, transform.rotation);
            clone.transform.localScale = new Vector3(_stunWidth, clone.transform.localScale.x, _stunLength);
            clone.transform.forward = transform.forward;

            Destroy(clone, _stunHitBoxTimer);

            _stunUsed = true;
        }
    }
}
