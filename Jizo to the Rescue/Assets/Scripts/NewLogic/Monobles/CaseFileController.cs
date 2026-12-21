using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CaseFileController : MonoBehaviour
{
    //display all the information of person
    CharacterDetailsInspector character;

    CaseFile caseFile;

    [SerializeField] private Image scrollDisplay;
    [SerializeField] TMP_Text textBox;
    [SerializeField] Animator caseFileAnimator;
    [SerializeField] GameObject exitButton; 

    void Update()
    {
        if(character != null)
        {
            caseFile = character.caseFile;

            string displayStr = caseFile.characterName + "\n\n"+ "Age: " + 
            caseFile.characterAge + "\n" +"Karmic Merit: " + caseFile.karmicMerit
             + "\n" + caseFile.reasons;

            textBox.text = displayStr;
        }
    }

    public void SetCaseFileCharacter(CharacterDetailsInspector aCharacter)
    {
        character = aCharacter;
    }

    public void CaseFileDisplay()
    {
        if (scrollDisplay.gameObject.activeSelf) //checks if its on or not
        {
            caseFileAnimator.SetTrigger("ScrollCloseTrig");
            //wait for closing animation to finish, and then set scroll inactive
            scrollDisplay.gameObject.SetActive(false);
            exitButton.gameObject.SetActive(false);
        }
        else
        {
            scrollDisplay.gameObject.SetActive(true);
            exitButton.gameObject.SetActive(true);
            caseFileAnimator.SetTrigger("ScrollOpenTrig");
        }

    }
}
