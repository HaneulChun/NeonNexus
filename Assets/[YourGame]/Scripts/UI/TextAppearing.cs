using System.Collections;
using TMPro;
using UnityEngine;

public class TextAppearing : MonoBehaviour
{
    [SerializeField] private TMP_Text _textTXT;
    [SerializeField] private string _text;
    [SerializeField] private float _speed = 0.1f;

    void Start()
    {
        StartCoroutine(TypeText());
        Time.timeScale = 0f;
    }

    IEnumerator TypeText()
    {

        _textTXT.text = ""; 

        foreach (char letter in _text)
        {
            _textTXT.text += letter;
            yield return new WaitForSecondsRealtime(_speed); 
        }
        Time.timeScale = 1f;
        gameObject.SetActive(false);
    }
}