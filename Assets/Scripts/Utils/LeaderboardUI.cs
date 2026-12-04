using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

public class LeaderboardUI : MonoBehaviour
{
    [Header("Top Entries Per Difficulty")]
    [SerializeField] private TMP_Text easyEntriesText;
    [SerializeField] private TMP_Text normalEntriesText;
    [SerializeField] private TMP_Text hardEntriesText;

    private void OnEnable()
    {
        Refresh();
    }

    public void Refresh()
    {
        UpdateColumn(easyEntriesText, GameDifficulty.Easy);
        UpdateColumn(normalEntriesText, GameDifficulty.Normal);
        UpdateColumn(hardEntriesText, GameDifficulty.Hard);
    }

    private void UpdateColumn(TMP_Text targetText, GameDifficulty difficulty)
    {
        if (targetText == null) return;

        List<float> topTimes = LeaderboardManager.GetTopTimes(difficulty);
        StringBuilder sb = new StringBuilder();

        for (int i = 0; i < LeaderboardManager.MaxEntriesPerDifficulty; i++)
        {
            string rankLabel = $"#{i + 1}";
            string timeLabel = i < topTimes.Count
                ? LeaderboardManager.FormatTime(topTimes[i])
                : "--:--";

            sb.AppendLine($"{rankLabel}  {timeLabel}");
        }

        targetText.text = sb.ToString().TrimEnd();
    }
}
