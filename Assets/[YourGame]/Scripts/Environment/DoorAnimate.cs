using UnityEngine;

public class DoorAnimate : MonoBehaviour
{
    [HideInInspector] public Animator _animator;

    void Start()
    {
        _animator = GetComponent<Animator>();
    }

    public void CloseDoor()
    {
        _animator.SetTrigger("isClosed");
    }
}
