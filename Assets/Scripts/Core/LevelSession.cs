using UnityEngine;

public static class LevelSession
{
    public static LevelData SelectedLevel { get; set; }

    public static bool IsCompleted(LevelData level)
    {
        if (level == null || string.IsNullOrEmpty(level.levelId)) return false;
        return PlayerPrefs.GetInt($"TD_Cleared_{level.levelId}", 0) == 1;
    }

    public static void MarkCompleted(LevelData level)
    {
        if (level == null || string.IsNullOrEmpty(level.levelId)) return;
        PlayerPrefs.SetInt($"TD_Cleared_{level.levelId}", 1);
        PlayerPrefs.Save();
    }
}