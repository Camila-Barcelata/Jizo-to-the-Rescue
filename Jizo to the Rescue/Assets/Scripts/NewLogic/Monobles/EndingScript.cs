using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class EndingScript : MonoBehaviour
{

    
    [SerializeField] List<DisplayInfo> EndingDisplays; 

    [SerializeField] TMP_Text textBox;

    [SerializeField] Image background;

    [SerializeField] Button resetButton;

    [SerializeField] Button exitButton;


    // Update is called once per frame
    void Start(){

        if(theGAMEMANAGER.Instance.characters[^1].Destination == Realm.Heaven)
        {
            
            DisplayInfo displayOne = EndingDisplays[0];
            StartCoroutine(DisplayEnding(displayOne));
        }

        else if(theGAMEMANAGER.Instance.characters[-1].Destination == Realm.Hell)
        {

            Debug.Log("hit the reputation gameover");
            DisplayInfo displayTwo = EndingDisplays[1];
            StartCoroutine(DisplayEnding(displayTwo));
        }
        
    }

    public IEnumerator DisplayEnding(DisplayInfo ending)
    {

        Debug.Log("hit the reputatio gameover couroutine");
        background.sprite  = ending.background;
        foreach (string line in ending.endinglines)
        {

            textBox.text = line;
            
            yield return new WaitForSeconds(3f);
        }

        textBox.gameObject.SetActive(false);
        DisplayButtons();
        
    }

    public void DisplayButtons()
    {
        resetButton.gameObject.SetActive(true);
        exitButton.gameObject.SetActive(true);
        
    }


    [Serializable]
    public class DisplayInfo
    {
         
        public List<string> endinglines;
        public Sprite background; 
    }

    public void ResetButtonClicked()
    {
        theGAMEMANAGER.Instance.resetGameManager();
        SceneManager.LoadScene("ShrineInterview");
    }

    public void ExitButtonClicked()
    {
        SceneManager.LoadScene("MainMenu");
    }

}