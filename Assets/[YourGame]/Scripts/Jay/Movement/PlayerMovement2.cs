using UnityEngine;

public class PlayerMovement2 : MonoBehaviour
{
    public float moveSpeed = 5f;  // Speed of the character

    private Rigidbody rb;

    void Start()
    {
        // Get the Rigidbody component
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Movement input (WASD or Arrow keys)
        float moveX = Input.GetAxis("Horizontal"); // A/D or Left/Right Arrow
        float moveZ = Input.GetAxis("Vertical");   // W/S or Up/Down Arrow

        // Make sure movement stays along the X and Z axes
        Vector3 movement = new(moveX, 0f, moveZ);
        rb.MovePosition(transform.position + moveSpeed * Time.deltaTime * movement);
    }
}
