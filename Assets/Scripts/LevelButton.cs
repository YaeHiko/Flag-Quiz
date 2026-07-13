using UnityEngine;
using UnityEngine.UI;

public class LevelButton : MonoBehaviour
{
    [Header("UI")]
    public Text levelLabel;     
    public Image[] starIcons; 
    public Sprite starFilled;
    public Sprite starEmpty;
    public GameObject lockIcon; 
    public Button button;

    public MenuManager menuManager;

    private int levelNumber;

    public void Setup(int levelNumber, bool isUnlocked, int starsEarned)
    {
        this.levelNumber = levelNumber;
        levelLabel.text = "LEVEL " + levelNumber;

        for (int i = 0; i < starIcons.Length; i++)
            starIcons[i].sprite = (i < starsEarned) ? starFilled : starEmpty;

        lockIcon.SetActive(!isUnlocked);
        button.interactable = isUnlocked;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnClickLevel);
    }

    void OnClickLevel()
    {
        menuManager.StartGameplay(levelNumber);
    }
}