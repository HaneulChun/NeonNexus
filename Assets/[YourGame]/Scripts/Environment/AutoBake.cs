using Unity.AI.Navigation;
using UnityEngine;
using FMODUnity;
using Unity.VisualScripting;

public class AutoBake : MonoBehaviour
{
    public NavMeshSurface navMeshSurface;
    [SerializeField] EventReference BoxMoveSFX;

    private FMOD.Studio.EventInstance boxMoveSFX;

    private Vector3 lastPosition;
    private bool isPushing = false;


    void Start()
    {
        navMeshSurface = GameObject.Find("NavMesh").GetComponent<NavMeshSurface>();
        lastPosition = transform.position;
        boxMoveSFX = RuntimeManager.CreateInstance(BoxMoveSFX);
    }

    void Update()
    {
        if (transform.position != lastPosition)
        {
            lastPosition = transform.position;

            navMeshSurface.BuildNavMesh();
            Push();
            boxMoveSFX.set3DAttributes(FMODUnity.RuntimeUtils.To3DAttributes(transform.position));
            isPushing = true;
        }
        else
        {
            UnPush();
            isPushing = false;
        }
    }

    void Push()
    {
        if (isPushing == false)
        {
            boxMoveSFX.start();
        }
    }

    void UnPush()
    {
        if (isPushing == true)
        {
            boxMoveSFX.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        }  
    }
}