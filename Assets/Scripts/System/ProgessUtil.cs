using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

#if UNITY_EDITOR
[InitializeOnLoad]
#endif
public static class ProgressUtil
{
    public const int MinStars = 2; // Minimal stars buat unlock next level

#if UNITY_EDITOR
    // ---- EDITOR-ONLY: auto-reset saved progress when you press Stop ----
    // This block is compiled out entirely from real builds (Android, etc.)
    // thanks to "#if UNITY_EDITOR" — it only ever runs inside the Unity Editor.

    // Set this to false if you want to test that progress actually persists
    // across sessions, like a real player would experience.
    private const bool ResetProgressOnStop = true;

    static ProgressUtil()
    {
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (!ResetProgressOnStop) return;

        // Fires right when you press Stop, before the Editor returns to Edit mode.
        if (state == PlayModeStateChange.ExitingPlayMode)
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            Debug.Log("ProgressUtil: cleared saved progress (stars/unlocks) after stopping Play Mode.");
        }
    }
#endif

    public static int GetStars(int levelNumber)
    {
        return PlayerPrefs.GetInt("Stars_Level" + levelNumber, 0);
    }

    public static bool IsUnlocked(int levelNumber)
    {
        if (levelNumber <= 1) return true;
        return GetStars(levelNumber - 1) >= MinStars;
    }

    public static void SaveStars(int levelNumber, int starsEarned)
    {
        int previousBest = GetStars(levelNumber);
        if (starsEarned > previousBest)
        {
            PlayerPrefs.SetInt("Stars_Level" + levelNumber, starsEarned);
            PlayerPrefs.Save();
        }
    }

    public static int GetFurthestUnlockedLevel(int totalLevels)
    {
        int furthest = 1;
        for (int level = 2; level <= totalLevels; level++)
        {
            if (IsUnlocked(level))
                furthest = level;
            else
                break;
        }
        return furthest;
    }
}