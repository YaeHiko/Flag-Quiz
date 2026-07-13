using UnityEngine;

public class MenuManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject levelSelectPanel;
    public GameObject profilePanel;

    [Header("Gameplay panels")]
    public GameObject gameplayPanel;
    public GameManager gameManager; 

    void Start()
    {
        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        levelSelectPanel.SetActive(false);
        profilePanel.SetActive(false);
        gameplayPanel.SetActive(false);
    }

    public void ShowLevelSelect()
    {
        mainMenuPanel.SetActive(false);
        levelSelectPanel.SetActive(true);
        profilePanel.SetActive(false);
        gameplayPanel.SetActive(false);
    }

    public void ShowProfile()
    {
        mainMenuPanel.SetActive(false);
        levelSelectPanel.SetActive(false);
        profilePanel.SetActive(true);
        gameplayPanel.SetActive(false);
    }

    public void OnClickStart()
    {
        int furthestLevel = gameManager.GetFurthestUnlockedLevel();
        StartGameplay(furthestLevel);
    }

    public void StartGameplay(int levelNumber)
    {
        mainMenuPanel.SetActive(false);
        levelSelectPanel.SetActive(false);
        profilePanel.SetActive(false);
        gameplayPanel.SetActive(true);

        gameManager.StartAtLevel(levelNumber - 1);
    }
}