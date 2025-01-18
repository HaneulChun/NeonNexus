using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerLookAt : MonoBehaviour
{
    // LayerMask is used to filter Raycast checks
    [SerializeField] private LayerMask _groundMask;

    private Vector3 hitPoint;

    private void Update()
    {
        Ray mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hitInfo;

        if (Physics.Raycast(mouseRay, out hitInfo, Mathf.Infinity, _groundMask))
        {
            hitPoint = hitInfo.point;
        }

        // calculate what direction the player will look at
        Vector3 direction = hitPoint - transform.position;
        // dont look up or down
        direction.y = 0;
        // look forward
        transform.forward = direction;
    }
}
