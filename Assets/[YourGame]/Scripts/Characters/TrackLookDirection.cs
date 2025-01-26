using UnityEngine;

public class TrackLookDirection : MonoBehaviour
{
    private float _rotationSpeed = 6.0f;

    Rigidbody _rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //_rb = GetComponent<Rigidbody>();
        _rb = transform.root.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 velocity = _rb.linearVelocity;

        // Only update rotation if the object is moving
        if (velocity.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(velocity);
            // Smoothly rotate towards the direction of movement
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * _rotationSpeed);
        }

    }
}
