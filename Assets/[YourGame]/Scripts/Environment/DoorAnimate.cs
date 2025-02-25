using FMODUnity;
using UnityEngine;

public class DoorAnimate : MonoBehaviour
{
    [SerializeField] public GameObject _ui;
    [SerializeField] private EventReference _DoorOpenSFX;
    [SerializeField] private EventReference _DoorClsoeSFX;
    [HideInInspector] public Animator _animator;

    void Start()
    {
        _animator = GetComponent<Animator>();
        if (!_DoorOpenSFX.IsNull) RuntimeManager.PlayOneShot(_DoorOpenSFX, transform.position);
        _ui.SetActive(false);
    }

    public void CloseDoor()
    {
        _animator.SetTrigger("isClosed");
        if (!_DoorClsoeSFX.IsNull) RuntimeManager.PlayOneShot(_DoorClsoeSFX, transform.position);
        _ui.SetActive(false);
    }
}
