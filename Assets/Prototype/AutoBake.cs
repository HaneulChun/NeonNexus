using Unity.AI.Navigation;
using UnityEngine;

public class AutoBake : MonoBehaviour
{
    public NavMeshSurface navMeshSurface;
    private Vector3 lastPosition;

    void Start()
    {
        lastPosition = transform.position;
    }

    void Update()
    {
        if (transform.position != lastPosition)
        {
            lastPosition = transform.position;

            navMeshSurface.BuildNavMesh();
        }
    }
}