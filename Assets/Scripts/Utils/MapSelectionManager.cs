using UnityEngine;

public enum GameDifficulty
{
    Easy = 0,
    Normal = 1,
    Hard = 2
}

public static class MapSelectionManager
{
    private const string MapIndexKey = "SelectedMapIndex";
    private const string DifficultyKey = "SelectedDifficulty";

    public static int SelectedMapIndex
    {
        get => Mathf.Clamp(PlayerPrefs.GetInt(MapIndexKey, 0), 0, 2);
        set
        {
            PlayerPrefs.SetInt(MapIndexKey, Mathf.Clamp(value, 0, 2));
            PlayerPrefs.Save();
        }
    }

    public static GameDifficulty SelectedDifficulty
    {
        get => (GameDifficulty)Mathf.Clamp(PlayerPrefs.GetInt(DifficultyKey, (int)GameDifficulty.Normal), 0, 2);
        set
        {
            PlayerPrefs.SetInt(DifficultyKey, Mathf.Clamp((int)value, 0, 2));
            PlayerPrefs.Save();
        }
    }

    public static void GetDifficultyMultipliers(
        out float healthMult,
        out float damageMult,
        out float speedMult,
        out float expMult)
    {
        switch (SelectedDifficulty)
        {
            case GameDifficulty.Easy:
                healthMult = 0.65f;
                damageMult = 0.65f;
                speedMult = 0.85f;
                expMult = 1.4f;
                break;
            case GameDifficulty.Hard:
                healthMult = 1.25f;
                damageMult = 1.25f;
                speedMult = 1.1f;
                expMult = 1.25f;
                break;
            default:
                healthMult = 0.85f;
                damageMult = 0.85f;
                speedMult = 0.95f;
                expMult = 1.15f;
                break;
        }
    }
}
