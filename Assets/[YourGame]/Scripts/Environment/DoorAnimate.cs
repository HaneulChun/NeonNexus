using System.Collections;
using FMODUnity;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DoorAnimate : MonoBehaviour
{
    [SerializeField] public Canvas[] _ui;
    [SerializeField] private EventReference _DoorOpenSFX;
    [SerializeField] private EventReference _DoorClsoeSFX;
    [HideInInspector] public Animator _animator;

    [SerializeField] private PlayerMovement playerMovement;

    private bool doorOpening = false;
    private bool doorClosing = false;

    private bool isNextStage = false;

    private void Awake()
    {
        _ui[0].enabled = false;
    }

    void Start()
    {
        _animator = GetComponent<Animator>();
        StartCoroutine(OpenDoorInStart());
    }

    IEnumerator OpenDoorInStart()
    {
        yield return new WaitForSeconds(0.1f);
        if (!_DoorOpenSFX.IsNull) RuntimeManager.PlayOneShot(_DoorOpenSFX, transform.position);
        doorOpening = true;
    }

    public void CloseDoor()
    {
        _animator.SetTrigger("isClosed");
        playerMovement._canMove = false;
        if (!_DoorClsoeSFX.IsNull) RuntimeManager.PlayOneShot(_DoorClsoeSFX, transform.position);
        _ui[0].enabled = false;
        doorClosing = true;
    }
    public void OpenDoor()
    {
        playerMovement._canMove = false;
        _ui[0].enabled = false;;
        StartCoroutine(Open());
    }

    IEnumerator Open()
    {
        yield return new WaitForSeconds(0.1f);
        _animator.SetBool("isOpen", true);
        doorOpening = true;
        if (!_DoorOpenSFX.IsNull) RuntimeManager.PlayOneShot(_DoorOpenSFX, transform.position);

        yield return new WaitForSeconds(0.1f);
        _animator.SetBool("isOpen", false);
    }

    private void Update()
    {
        if (doorOpening == true)
        {
            if (_animator.GetCurrentAnimatorStateInfo(0).IsName("open") && _animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.9f)
            {
                Debug.Log("move");
                playerMovement._canMove = true;
                doorOpening = false;
                _ui[0].enabled = true;
            }
        }

        if (doorClosing == true)
        {
            if (_animator.GetCurrentAnimatorStateInfo(0).IsName("close") && _animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.99f)
            {
                if (isNextStage)
                {
                    int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
                    SceneManager.LoadScene(currentSceneIndex + 1);
                }
                doorClosing = false;
                _animator.SetBool("isClosed", false);
                OpenDoor();
            }
        }
    }

    public void NextStage()
    {
        isNextStage = true;
    }
}
