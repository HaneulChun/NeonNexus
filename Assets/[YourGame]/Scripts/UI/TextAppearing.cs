using System.Collections;
using TMPro;
using UnityEngine;

public class TextAppearing : MonoBehaviour
{
    [SerializeField] private TMP_Text _textTXT;
    [SerializeField] private float _speed = 0.1f;

    private string _text;
    private bool _isTextSkip = false;

    void Start()
    {
        _text = _textTXT.text;
        Time.timeScale = 0f;
        StartCoroutine(TypeText());
    }

    IEnumerator TypeText()
    {

        _textTXT.text = ""; 

        foreach (char letter in _text)
        {
            if (_isTextSkip == true) yield break;
            _textTXT.text += letter;
            yield return new WaitForSecondsRealtime(_speed); 
        }
    }

    public void SkipText()
    {
        if (_textTXT.text == _text)
        {
            Time.timeScale = 1f;
            gameObject.SetActive(false);
        }

        _isTextSkip = true;
        _textTXT.text = _text;
    }
}