using System.Collections.Generic;
using UnityEngine;

public static class LeaderboardManager
{
    public const int MaxEntriesPerDifficulty = 5;

    private static string GetCountKey(GameDifficulty difficulty)
    {
        return $"Leaderboard_{difficulty}_Count";
    }

    private static string GetEntryKey(GameDifficulty difficulty, int index)
    {
        return $"Leaderboard_{difficulty}_Time_{index}";
    }

    /// <summary>
    /// Lưu thời gian sống sót mới vào bảng xếp hạng của độ khó đang chọn.
    /// </summary>
    public static void RecordTime(float survivalTime)
    {
        RecordTime(survivalTime, MapSelectionManager.SelectedDifficulty);
    }

    /// <summary>
    /// Lưu thời gian sống sót mới vào bảng xếp hạng theo từng độ khó (giữ top 5 cao nhất, dài nhất đứng #1).
    /// </summary>
    public static void RecordTime(float survivalTime, GameDifficulty difficulty)
    {
        if (survivalTime <= 0f) return;

        List<float> times = GetTopTimes(difficulty);
        times.Add(survivalTime);
        times.Sort((a, b) => b.CompareTo(a));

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
    /// Lấy danh sách tối đa 5 thời gian chơi cao nhất của độ khó đang chọn.
    /// </summary>
    public static List<float> GetTopTimes()
    {
        return GetTopTimes(MapSelectionManager.SelectedDifficulty);
    }

    /// <summary>
    /// Lấy danh sách tối đa 5 thời gian chơi cao nhất theo từng độ khó (giảm dần).
    /// </summary>
    public static List<float> GetTopTimes(GameDifficulty difficulty)
    {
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

        times.Sort((a, b) => b.CompareTo(a));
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
