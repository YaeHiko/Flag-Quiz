using UnityEngine;

public class LevelSelectManager : MonoBehaviour
{
    public LevelButton[] levelButtons;

    void OnEnable()
    {
        RefreshLevelButtons();
    }

    void RefreshLevelButtons()
    {
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int levelNumber = i + 1;
            bool isUnlocked = ProgressUtil.IsUnlocked(levelNumber);
            int stars = ProgressUtil.GetStars(levelNumber);

            try
            {
                levelButtons[i].Setup(levelNumber, isUnlocked, stars);
            }
            catch (System.Exception e)
            {
                Debug.LogError("LevelSelectManager: problem setting up level " + levelNumber
                    + " on '" + levelButtons[i].name + "' — " + e.Message, levelButtons[i]);
            }
        }
    }
}