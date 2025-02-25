using System;
using UnityEngine;
using FMODUnity;
using JetBrains.Annotations;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.ProBuilder.Shapes;
using UnityEngine.VFX;

[RequireComponent(typeof(PlayerInput))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] public TextMeshProUGUI TMP_Feedback;
    [SerializeField] private float _speed = 20.2f;
    [SerializeField] private PlayerLookAt PlayerLookAt;
    [SerializeField] private int _superSpeedAmount = 2;
    [SerializeField] private float _deathTimer = 2.0f;
    [SerializeField] VisualEffect _rokoSparksVFX;


    [SerializeField] EventReference MovingSFX;
    private FMOD.Studio.EventInstance botMoveSFX;

    [SerializeField] private DoorAnimate doorAnimate;

    private bool _superSpeed = false;
    private Rigidbody _rb;
    [HideInInspector] public bool _canMove = true;

    private GameObject stunGun_Img_All;
    
    private bool _stunPickup = false;
    private bool _canHide = false;
    private bool _hidden = false;
    [CanBeNull] public GameObject NeonNexus;

    private bool isBotMoveSFXPlaying = false;
    private bool doorOpening = true;
    private bool doorClosing = false;

    public void Start()
    {
        TMP_Feedback = GameObject.Find("Player/DebugMenu/DebugCanvas/Debug_BG/TMP_All/TMP_Feedback").GetComponent<TextMeshProUGUI>();
        // stunGun_Img_All = GameObject.Find("Player/UI/UI_Canvas/stunGun_All/stunGun_Img_All").GetComponent<CanvasGroup>();
        _rb = GetComponent<Rigidbody>();

        botMoveSFX = RuntimeManager.CreateInstance(MovingSFX);
        botMoveSFX.start();

        if (_stunPickup == false)
        {
            stunGun_Img_All = GameObject.Find("stunGun_Img_All");
            CanvasGroup canvasGroup = stunGun_Img_All.GetComponent<CanvasGroup>();

            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0;
            }
        }

        _canMove = false;
    }

    private void Update()
    {
        if (doorOpening == true)
        {
            if (doorAnimate._animator.GetCurrentAnimatorStateInfo(0).IsName("open") && doorAnimate._animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.9f)
            {
                _canMove = true;
                doorOpening = false;
                doorAnimate._ui[0].enabled = true;
            }
        }

        if (doorClosing == true)
        {
            if (doorAnimate._animator.GetCurrentAnimatorStateInfo(0).IsName("close") && doorAnimate._animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.99f)
            {
                int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
                SceneManager.LoadScene(currentSceneIndex + 1);
            }
        }
    }

    /// <summary>
    /// Called in inspector by "
    /// </summary>
    public void SwapSuperSpeed()
    {
        _superSpeed = !_superSpeed;
        if (_superSpeed)
        {
            TMP_Feedback.GetComponent<TextMeshProUGUI>().text = "Super speed activated";
            Debug.Log("Super Speed Activated...ZOOM!");
        }

        if (!_superSpeed)
        {
            TMP_Feedback.GetComponent<TextMeshProUGUI>().text = "Super speed deactivated";
            Debug.Log("Super Speed Deactivated...");
        }
    }

    private void FixedUpdate()
    {
        
        if (_stunPickup == true)
        {
            stunGun_Img_All = GameObject.Find("stunGun_Img_All");
            CanvasGroup canvasGroup = stunGun_Img_All.GetComponent<CanvasGroup>();

            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1; // Set the alpha to 0 (fully transparent)
            }
        }
        
        if (_canMove)
        {
            float moveX = Input.GetAxisRaw("Horizontal");
            float moveY = Input.GetAxisRaw("Vertical");

            Vector3 moveDirection = new Vector3(moveX, _rb.linearVelocity.y, moveY);

            if (moveDirection.magnitude > 0)
            {
                moveDirection.Normalize();

                if (!isBotMoveSFXPlaying)
                {
                    botMoveSFX.start();
                    isBotMoveSFXPlaying = true;
                }
            }

            moveDirection *= _speed;

            if (_superSpeed)
            {
                //if (!MovingSFX.IsNull) RuntimeManager.PlayOneShot(MovingSFX, transform.position);
                moveDirection *= _superSpeedAmount;
            }
            //Move Player
            _rb.linearVelocity = moveDirection;

            if (moveDirection.magnitude <= 0)
            {
                botMoveSFX.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
                isBotMoveSFXPlaying = false;
                return;
            }

            botMoveSFX.set3DAttributes(FMODUnity.RuntimeUtils.To3DAttributes(transform.position));
        }
        else
        {
            _rb.linearVelocity = Vector3.zero;
        }
    }

    public void OnInteract()
    {
        foreach (PowerBox obj in GameObject.FindObjectsByType<PowerBox>(FindObjectsSortMode.None))
        {
            obj.OnInteract();
        }
        
        foreach (Nexus obj in GameObject.FindObjectsByType<Nexus>(FindObjectsSortMode.None))
        {
            obj.OnInteract();
        }
        
    }

    public void OnStun()
    {
        if (_stunPickup == false) return;
        if (Time.timeScale == 0) return;

        PlayerLookAt.OnStun();
    }

    public void OnSprint()
    {
        if (_canHide && _hidden == true)
        {
            GetComponent<CapsuleCollider>().enabled = true;
            Renderer[] renderers = GetComponentsInChildren<Renderer>();
            foreach (Renderer renderer in renderers)
            {
                renderer.enabled = true;
            }
            _canMove = true;
            _hidden = false;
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
            _hidden = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // go to the next level
        if (other.CompareTag("FinishLIne"))
        {
            doorAnimate.CloseDoor();
            _canMove = false;
            doorClosing = true;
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

    public void FreezePlayer()
    {
        _canMove = false;
    }

    public void UnFreezePlayer()
    {
        _canMove = true;
    }

    public float GetDeathTime()
    {
        return _deathTimer;
    }
    
    public void PlayerStun()
    {
        _canMove = false;
        _rokoSparksVFX.SetBool("Sparks", true);
    }
    
    public void PlayerUnSun()
    {
        _canMove = true;
        _rokoSparksVFX.SetBool("Sparks", false);
    }
}
