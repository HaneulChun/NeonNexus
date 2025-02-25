using System.Collections;
using FMODUnity;
using UnityEngine;
using UnityEngine.UI;

public class DoorAnimate : MonoBehaviour
{
    [SerializeField] public Canvas[] _ui;
    [SerializeField] private EventReference _DoorOpenSFX;
    [SerializeField] private EventReference _DoorClsoeSFX;
    [HideInInspector] public Animator _animator;

    private void Awake()
    {
        _ui[0].enabled = false;
    }

    void Start()
    {
        _animator = GetComponent<Animator>();
        StartCoroutine(OpenDoor());
    }

    public void CloseDoor()
    {
        _animator.SetTrigger("isClosed");
        if (!_DoorClsoeSFX.IsNull) RuntimeManager.PlayOneShot(_DoorClsoeSFX, transform.position);
        _ui[0].enabled = false;

    }

    IEnumerator OpenDoor()
    {
        yield return new WaitForSeconds(0.1f);
        if (!_DoorOpenSFX.IsNull) RuntimeManager.PlayOneShot(_DoorOpenSFX, transform.position);
    }
}
