using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class QuestionData
{
    [TextArea] public string promptText;   
    public Sprite flagSprite;
    public List<string> options;        
    public int correctIndex;               
}

[System.Serializable]
public class LevelData
{
    public List<QuestionData> questions;
    public Sprite levelBanner;
}

public class GameManager : MonoBehaviour
{
    [Header("Level Data")]
    public List<LevelData> levels;

    [Header("Question Panels")]
    public GameObject questionPanel;
    public Text promptText;
    public Image flagImage;
    public Button[] answerButtons;    
    public Text[] answerButtonLabels;
    public Image levelBannerImage;

    [Header("Feedback Panels")]
    public GameObject correctFeedbackPanel;   
    public GameObject wrongFeedbackPanel;
    public Text correctAnswerText;
    public Image correctFlagImage;

    [Header("Level Complete Panels")]
    public GameObject levelCompletePanel;
    public Text levelCompleteTitle;     
    public Image[] starIcons;           
    public Sprite starFilled;
    public Sprite starEmpty;
    public Button continueButton;  
    public Text continueButtonLabel;
    public Button backToHomeButton;     

    [Header("References")]
    public MenuManager menuManager;

    private int currentLevelIndex;
    private int currentQuestionIndex;
    private int correctCount;

    public void StartAtLevel(int levelIndex)
    {
        currentLevelIndex = levelIndex;
        currentQuestionIndex = 0;
        correctCount = 0;
        ShowQuestion();
    }

    void ShowQuestion()
    {
        questionPanel.SetActive(true);
        correctFeedbackPanel.SetActive(false);
        wrongFeedbackPanel.SetActive(false);
        levelCompletePanel.SetActive(false);

        QuestionData q = levels[currentLevelIndex].questions[currentQuestionIndex];
        promptText.text = q.promptText;
        flagImage.sprite = q.flagSprite;
        LevelData ld = levels[currentLevelIndex];
        levelBannerImage.sprite = ld.levelBanner;

        for (int i = 0; i < answerButtons.Length; i++)
        {
            int optionIndex = i;
            answerButtonLabels[i].text = q.options[i];

            answerButtons[i].onClick.RemoveAllListeners();
            answerButtons[i].onClick.AddListener(() => OnAnswerSelected(optionIndex));
        }
    }

    void OnAnswerSelected(int selectedIndex)
    {
        QuestionData q = levels[currentLevelIndex].questions[currentQuestionIndex];
        questionPanel.SetActive(false);
        if (selectedIndex == q.correctIndex)
        {
            correctCount++;
            if (correctAnswerText != null)
                correctAnswerText.text = "Itu adalah " + q.options[q.correctIndex];
            correctFeedbackPanel.SetActive(true);
            correctFlagImage.sprite = flagImage.sprite;
        }
        else
        {
            wrongFeedbackPanel.SetActive(true);
        }
    }

    public void OnClickLanjut()
    {
        correctFeedbackPanel.SetActive(false);
        wrongFeedbackPanel.SetActive(false);

        currentQuestionIndex++;

        if (currentQuestionIndex < levels[currentLevelIndex].questions.Count)
        {
            ShowQuestion();
        }
        else
        {
            ShowLevelComplete();
        }
    }

    void ShowLevelComplete()
    {
        questionPanel.SetActive(false);
        levelCompletePanel.SetActive(true);

        int levelNumber = currentLevelIndex + 1;
        int stars = Mathf.Clamp(correctCount, 0, starIcons.Length); 

        if (levelCompleteTitle != null)
            levelCompleteTitle.text = "Level " + levelNumber + " Selesai";

        for (int i = 0; i < starIcons.Length; i++)
            starIcons[i].sprite = (i < stars) ? starFilled : starEmpty;

        SaveLevelProgress(levelNumber, stars);

        bool hasNextLevel = levelNumber < levels.Count;
        continueButton.gameObject.SetActive(hasNextLevel);
        if (hasNextLevel && continueButtonLabel != null)
            continueButtonLabel.text = "LANJUT KE LEVEL " + (levelNumber + 1);

        continueButton.onClick.RemoveAllListeners();
        if (hasNextLevel)
            continueButton.onClick.AddListener(() => StartAtLevel(currentLevelIndex + 1));

        backToHomeButton.onClick.RemoveAllListeners();
        backToHomeButton.onClick.AddListener(() => menuManager.ShowMainMenu());
    }

    public int GetFurthestUnlockedLevel()
    {
        return ProgressUtil.GetFurthestUnlockedLevel(levels.Count);
    }

    void SaveLevelProgress(int completedLevelNumber, int starsEarned)
    {
        ProgressUtil.SaveStars(completedLevelNumber, starsEarned);
    }
}