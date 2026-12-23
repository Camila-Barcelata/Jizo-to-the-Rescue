using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

[System.Serializable]
public class FlashbackLine
{
    public string personTalking;
    public string character_text;
    public Sprite baseSprite;
}

public class FlashbackPlayer : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] TMP_Text textBox;
    [SerializeField] TMP_Text nameTag;
    [SerializeField] Image baseImage;
    [SerializeField] Button continueButton;
    [SerializeField] HandwritingText handwritingText;
    [SerializeField] List<FlashbackLine> lines;

    int currentLine;

    void Awake()
    {
        continueButton.onClick.AddListener(NextLine);
        panel.SetActive(false);
    }

    public void StartFlashback()
    {
        currentLine = 0;
        panel.SetActive(true);
        ShowLine();
    }

    void ShowLine()
    {
        handwritingText.StartHandwritingText(lines[currentLine].character_text, textBox);
        nameTag.text = lines[currentLine].personTalking;
        baseImage.sprite = lines[currentLine].baseSprite;
    }

    void NextLine()
    {
        currentLine++;

        if (currentLine >= lines.Count)
        {
            panel.SetActive(false);
            theGAMEMANAGER.Instance.ContinueAfterJudgment();
        }
        else
        {
            ShowLine();
        }
    }
}