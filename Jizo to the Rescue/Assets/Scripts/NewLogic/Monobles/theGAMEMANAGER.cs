using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using UnityEngine.Android;

public class theGAMEMANAGER : MonoBehaviour
{
    public static theGAMEMANAGER Instance;
    public GameState CurrentState;
 
    //[SerializeField] theInterviewScontroller interviewController;
    public theInterviewScontroller interviewController;
 
    public List<CharacterDetailsInspector> characters;
    // [SerializeField] currentPerson;
    public List<CharacterDetailsInspector> peopleVisited;


    public List<EnmaDialogueObject> enmaDialogueObjects;
 
    public int day;
 
    [Header("Stats")]
    public float reputationValue = 50;
    public int lives = 3;
    public int yokaiSentIncorrectly;
    public int soulsSentToHell;
    public int soulsSentToHuman;
    public int soulsSentToHeaven;

    public bool sinnerSentToHell;
    public bool yanagiyaSentToHell;


    public string ExitReason;
 
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    
    public void resetGameManager()
    {
        reputationValue = 50;
        lives = 3;
        yokaiSentIncorrectly=0;
        soulsSentToHell=0;
        soulsSentToHuman=0;
        soulsSentToHeaven=0;

        foreach (CharacterDetailsInspector character in characters)
        {
            character.Destination= Realm.Unjudged;
        }
    }

    public void StartDay()
    {
        if (day < 1)
            day = 1;   //dayjumping

        theDayCYCLE.dayCycleInstance.SetPeople(SelectInterviewees());
        SetGameState(GameState.Interview);
    }
    
    public void SetGameState(GameState newState)
    {
        CurrentState = newState;
        Debug.Log("Entered state: " + newState); //testingstates
 
        switch (newState)
        {
            case GameState.Introduction:
                // tell the comic to play
                break;
            case GameState.Cutscene:
                // tell Enma's dialogue to play
                Debug.Log("set game state to cutscene");
                SceneManager.LoadScene("DayOverCutscene");
                break;
            case GameState.Interview:
                interviewController.BeginInterview(theDayCYCLE.dayCycleInstance.currentPerson);
                break;
            case GameState.Judgment:
                break;
            case GameState.StatReview:
                theDayCYCLE.dayCycleInstance.FinishedResults();
                break;
            case GameState.GameEnding:
                SceneManager.LoadScene("Ending"); // for the ending
                break;
            case GameState.Gameover:
                TriggerGameOver();
                break;
        }
    }


    public void TriggerGameOver()
        {
            //loads gameover
            SceneManager.LoadScene("GameOver");
        }
 
    public List<CharacterDetailsInspector> SelectInterviewees()
    {
        List<CharacterDetailsInspector> picks = new List<CharacterDetailsInspector>();

        int start = 0;
        int end = 0;

        if (day == 1) //changed this because days were actually taking me out
        { start = 0; end = 3; }
        else if (day == 2)
        { 
            for(int i = 3; i<5 && i < characters.Count; i++)
                {
                    picks.Add(characters[i]);
                    Debug.Log("adding character element:" +i);
                }
            if(sinnerSentToHell)
            {
                picks.Add(characters[5]); //supposed to be the sinner2human character
                Debug.Log("adding character element:" +5);
                return picks;
            } 
            picks.Add(characters[6]);
            Debug.Log("adding character element:" +6);
            return picks;

        }
        else if (day == 3) 
        { 
            start = 7; 
            end = 11;
            if(!yanagiyaSentToHell)
            {
                picks.Add(characters[7]);
                picks.Add(characters[9]);  //supposed to be the yanagiya2human character
                picks.Add(characters[10]);
                return picks;
            }
            else
            {
                picks.Add(characters[7]);
                picks.Add(characters[8]); //the yanagiya2hell character
                picks.Add(characters[10]);
                return picks;
            }
        }
        else if (day == 4) 
        { start = 11; end = 13; }

        for (int i = start; i < end && i < characters.Count; i++)
            picks.Add(characters[i]);

        return picks;
    }

    //stats <3 <3 <3
 
    //interview controller calls this when a realm button gets clicked

    public void RealmChosen(Realm choice)
    {
        SetGameState(GameState.Judgment);
 
        CharacterDetailsInspector person = theDayCYCLE.dayCycleInstance.currentPerson;
 
        // count where the soul went
        if (choice == Realm.Hell) 
            soulsSentToHell++;

        if (choice == Realm.Human)
            soulsSentToHuman++;

        if (choice == Realm.Heaven) 
            soulsSentToHeaven++;
            //tell tara that we should make characters a queue. or that day cycle shouldn't be handling the current person

        HandleReoccurringCharacters(person, choice);
    }

    void HandleReoccurringCharacters(CharacterDetailsInspector person, Realm choice)
    {
        if(person.caseFile.characterName== "Ado Matagoro")
        {
            if(choice == Realm.Hell)
            {
                sinnerSentToHell = true;
            } else
            {
                sinnerSentToHell = false;
            }
        } else if (person.caseFile.characterName == "Lady Yanagiya")
        {
            if(choice == Realm.Hell)
            {
                yanagiyaSentToHell = true;
            } else
            {
                yanagiyaSentToHell = false;
            }
        }
    }


 
    //THIS STUFF IS AFTER THINGS ARE OVER <3
    public void AfterJudgment()
    {
        if (CurrentState != GameState.Judgment)
            return;

        if (theDayCYCLE.dayCycleInstance.TryPlayFlashback())
            return;

        ContinueAfterJudgment();
    }

    public void ContinueAfterJudgment()
    {
        if (theDayCYCLE.dayCycleInstance.NextPerson())
        {
            SetGameState(GameState.Interview);
        }
        else if (day == 4)
        {
            if (lives <= 0 || reputationValue <= 0)
                SetGameState(GameState.Gameover);
            else
                SetGameState(GameState.GameEnding);
        }
        else
        {
            SetGameState(GameState.StatReview);
        }
    }
 
    //
    public void AfterStatReview()
    {
        if (CurrentState != GameState.StatReview) 
            return;
 
        if (lives <= 0)
        {
            ExitReason = "tengulives";
            SetGameState(GameState.Gameover);
            return;
        }
        if (reputationValue <= 0)
        {
            ExitReason = "reputationValue";
            SetGameState(GameState.Gameover);
            return;
        }
        else
        {
           SetGameState(GameState.Cutscene);
        }

    }

}
 
public enum GameState
{
    Introduction, //comic cutscene <3
    Cutscene, //any enma dialogue/intro or after
    Interview,//obvs Judgment, //decision made so animation can play
    StatReview, //after the stats and stuff
    GameEnding, //Overall game ending

    Judgment,//obvs Judgment, //decision made so animation can play
    Gameover //like if you lose all your lives, tengu live lost after stats
}
 
public enum Realm
{
    Hell,
    Human,
    Heaven,
    Unjudged
}

public enum TempleState
{
    GoodTemple,
    MidTemple,
    BadTemple,
}