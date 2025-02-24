using FMODUnity;
using UnityEngine;

public class DoorAnimate : MonoBehaviour
{
    [SerializeField] private EventReference _DoorOpenSFX;
    [SerializeField] private EventReference _DoorClsoeSFX;
    [HideInInspector] public Animator _animator;

    void Start()
    {
        _animator = GetComponent<Animator>();
        if (!_DoorOpenSFX.IsNull) RuntimeManager.PlayOneShot(_DoorOpenSFX, transform.position);
    }

    public void CloseDoor()
    {
        _animator.SetTrigger("isClosed");
        if (!_DoorClsoeSFX.IsNull) RuntimeManager.PlayOneShot(_DoorClsoeSFX, transform.position);
    }
}
