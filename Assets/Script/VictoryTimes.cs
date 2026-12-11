using TMPro;
using UnityEngine;

public sealed class VictoryTimes : MonoBehaviour
{
    [SerializeField] private TMP_Text clearTime;
    [SerializeField] private TMP_Text bestTime;

    public void SetResult(LevelProgress.Result result)
    {
        clearTime.text = FormatStat("clear_time", result.Time, "#F7EFFF");

        string recordLabel = result.IsNewRecord ? "new_record" : "best_time";
        string recordColor = result.IsNewRecord ? "#FFE098" : "#8CE7FF";
        bestTime.text = FormatStat(recordLabel, result.BestTime, recordColor);
    }

    private static string FormatStat(string key, int centiseconds, string color)
    {
        string label = GameLocalization.Get(key);
        string time = LevelProgress.FormatTime(centiseconds);
        return $"<color=#D8C6EF>{label}</color>\n<size=42><color={color}><b>{time}</b></color></size>";
    }
}
