using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyCamera : MonoBehaviour
{
    [SerializeField]
    private float rotateSpeed = 75.0f;
    [SerializeField]
    private List<Transform> locations;

    private int _locationIndex = 0;

    private void Update()
    {
        LookAt(rotateSpeed);
    }

    private void LookAt(float rotationSpeed)
    {
        Vector3 position = locations[_locationIndex].transform.position;

        // calculate what direction the enemy will look at
        Vector3 direction = position - transform.position;

        // dont look up or down
        direction.y = 0;

        // Calculate the target rotation
        Quaternion targetRotation = Quaternion.LookRotation(direction);

        // Smoothly rotate toward the target rotation using Lerp
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

        if (Quaternion.Angle(transform.rotation, targetRotation) < 0.1f)
        {
            if (_locationIndex + 1 >= locations.Count || locations[_locationIndex + 1] == null)
            {
                _locationIndex = 0;
            }
            else
            {
                _locationIndex += 1;
            }
        }
    }
}
