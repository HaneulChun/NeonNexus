using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;  // The player to follow
    public Vector3 offset = new(0, 10, 0);  // Camera height

    void Start()
    {
        Camera.main.orthographic = true; // Ensure the camera is orthographic
    }

    void Update()
    {
        if (player != null)
        {
            // Keep the camera above the player at a fixed height, locking Y-axis
            transform.position = new Vector3(player.position.x, offset.y, player.position.z);
            transform.LookAt(player.position); // Make sure camera always looks at the player
        }
    }
}
