using UnityEngine;

public class ExclamationMarkUI : MonoBehaviour
{
    [SerializeField] private CanvasGroup _canvasGroup;

    public float alphat = 0;

    private void OnValidate()
    {
        if (_canvasGroup == null) _canvasGroup = GetComponent<CanvasGroup>();
    }

    void Update()
    {
        _canvasGroup.alpha = alphat;
        transform.rotation = Camera.main.transform.rotation;
    }
 
    public void ShowExclamationMark()
    {
        alphat = 1;
    }

    public void HideExclamationMark()
    {
        alphat = 0;
        Debug.Log("ts");
    }
}
