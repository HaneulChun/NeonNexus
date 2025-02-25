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

    private float _bakeTimer = 0.2f;
    private float _currentBakeTimer;

    void Start()
    {
        navMeshSurface = GameObject.Find("NavMesh").GetComponent<NavMeshSurface>();
        lastPosition = transform.position;
        boxMoveSFX = RuntimeManager.CreateInstance(BoxMoveSFX);

        _currentBakeTimer = _bakeTimer;
    }

    void FixedUpdate()
    {
        if (transform.position != lastPosition)
        {
            _currentBakeTimer -= Time.deltaTime;
            if (_currentBakeTimer <= 0)
            {
                _currentBakeTimer = _bakeTimer;
                navMeshSurface.BuildNavMesh();
            }
            lastPosition = transform.position;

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