using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "EnmaDialogueObject", menuName = "Scriptable Objects/EnmaDialogueObject")]
public class EnmaDialogueObject : ScriptableObject
{
    [Header("Day Over Cutscene lines")]
    public List<CutsceneLineDayOver> introLines = new(); //always plays at the beginning (e.g. a greeting)
    public List<CutsceneLineDayOver> finalLines = new(); //always plays at the end (e.g. "Good luck!")
 
    public List<CutsceneLineDayOver> person1BadLines = new(); //hell
    public List<CutsceneLineDayOver> person1GoodLines = new(); //human/heaven
    public List<CutsceneLineDayOver> person2BadLines = new(); 
    public List<CutsceneLineDayOver> person2GoodLines = new(); 
    public List<CutsceneLineDayOver> person3BadLines = new(); 
    public List<CutsceneLineDayOver> person3GoodLines = new();

    public TutorialSet dayTutorialSet = new();

    


}
