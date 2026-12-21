using UnityEngine;
using TMPro;
using System;
using System.Collections;

public class HandwritingText : MonoBehaviour
{
    //i think this script should be put in the Person GameObject, along w/ dialogue manager :)
    [SerializeField] private float timePerChar = 0.1f;
    public string textToDisplay;
    TMP_Text textBox = null;
    Coroutine handwriting;
    
    public void StartHandwritingText(string text, TMP_Text aTextBox)
    {
        textBox = aTextBox;
        if (handwriting != null)
        {
            StopCoroutine(handwriting);
        }
        handwriting = StartCoroutine(HandwriteText(text));
    }

    IEnumerator HandwriteText(string text)
    {
        textBox.text = text;
        textBox.ForceMeshUpdate();
        int totalCharacters = textBox.textInfo.characterCount;
        int incrementor = 0;

        while (incrementor < totalCharacters)
        {
            textBox.maxVisibleCharacters = incrementor;
            incrementor ++;
            yield return new WaitForSeconds(timePerChar);
        }
        handwriting = null;
    }
}
