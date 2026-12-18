using System.Collections.Generic;
using UnityEngine;

public static class LeaderboardManager
{
    public const int MaxEntriesPerDifficulty = 5;
    private const string VictoryOnlyMigrationKey = "Leaderboard_VictoryOnly_V1";

    private static string GetCountKey(GameDifficulty difficulty)
    {
        return $"Leaderboard_{difficulty}_Count";
    }

    private static string GetEntryKey(GameDifficulty difficulty, int index)
    {
        return $"Leaderboard_{difficulty}_Time_{index}";
    }

    /// <summary>
    /// Xóa dữ liệu xếp hạng cũ (từng lưu cả lượt thua) một lần duy nhất khi chuyển sang chế độ chỉ tính chiến thắng.
    /// </summary>
    private static void EnsureVictoryLeaderboardMigrated()
    {
        if (PlayerPrefs.GetInt(VictoryOnlyMigrationKey, 0) == 1) return;

        foreach (GameDifficulty difficulty in System.Enum.GetValues(typeof(GameDifficulty)))
        {
            for (int i = 0; i < MaxEntriesPerDifficulty; i++)
            {
                PlayerPrefs.DeleteKey(GetEntryKey(difficulty, i));
            }
            PlayerPrefs.DeleteKey(GetCountKey(difficulty));
        }

        PlayerPrefs.SetInt(VictoryOnlyMigrationKey, 1);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Lưu thời gian hoàn thành khi chiến thắng vào bảng xếp hạng của độ khó đang chọn.
    /// </summary>
    public static void RecordTime(float completionTime)
    {
        RecordTime(completionTime, MapSelectionManager.SelectedDifficulty);
    }

    /// <summary>
    /// Lưu thời gian hoàn thành khi chiến thắng theo từng độ khó (giữ top 5 nhanh nhất, nhỏ nhất đứng #1).
    /// </summary>
    public static void RecordTime(float completionTime, GameDifficulty difficulty)
    {
        EnsureVictoryLeaderboardMigrated();
        if (completionTime <= 0f) return;

        List<float> times = GetTopTimes(difficulty);
        times.Add(completionTime);
        times.Sort((a, b) => a.CompareTo(b));

        if (times.Count > MaxEntriesPerDifficulty)
        {
            times.RemoveRange(MaxEntriesPerDifficulty, times.Count - MaxEntriesPerDifficulty);
        }

        PlayerPrefs.SetInt(GetCountKey(difficulty), times.Count);
        for (int i = 0; i < times.Count; i++)
        {
            PlayerPrefs.SetFloat(GetEntryKey(difficulty, i), times[i]);
        }
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Lấy danh sách tối đa 5 thời gian chiến thắng nhanh nhất của độ khó đang chọn.
    /// </summary>
    public static List<float> GetTopTimes()
    {
        return GetTopTimes(MapSelectionManager.SelectedDifficulty);
    }

    /// <summary>
    /// Lấy danh sách tối đa 5 thời gian chiến thắng nhanh nhất theo từng độ khó (tăng dần: nhanh nhất #1).
    /// </summary>
    public static List<float> GetTopTimes(GameDifficulty difficulty)
    {
        EnsureVictoryLeaderboardMigrated();
        int count = Mathf.Clamp(PlayerPrefs.GetInt(GetCountKey(difficulty), 0), 0, MaxEntriesPerDifficulty);
        List<float> times = new List<float>(count);

        for (int i = 0; i < count; i++)
        {
            float value = PlayerPrefs.GetFloat(GetEntryKey(difficulty, i), 0f);
            if (value > 0f)
            {
                times.Add(value);
            }
        }

        times.Sort((a, b) => a.CompareTo(b));
        return times;
    }

    /// <summary>
    /// Định dạng thời gian (giây) thành mm:ss giống đồng hồ trong game.
    /// </summary>
    public static string FormatTime(float timeInSeconds)
    {
        int totalSeconds = Mathf.FloorToInt(Mathf.Max(0f, timeInSeconds));
        int min = totalSeconds / 60;
        int sec = totalSeconds % 60;
        return $"{min}:{sec:00}";
    }
}
