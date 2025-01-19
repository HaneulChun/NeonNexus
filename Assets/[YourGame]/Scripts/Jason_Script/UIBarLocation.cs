using UnityEngine;

public class UIBarLocation : MonoBehaviour
{
    public Transform targetObject;  // The object to follow
    public Vector3 offset;         // The offset from the target object

    void Update()
    {
        if (targetObject != null)
        {
            transform.position = targetObject.position + offset;
        }
    }
}
