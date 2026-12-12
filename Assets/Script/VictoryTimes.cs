using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class VictoryTimes : MonoBehaviour
{
    [SerializeField] private TMP_Text clearTime;
    [SerializeField] private TMP_Text bestTime;

    [Header("Stars (1–3 за уровень)")]
    [SerializeField] private Image[] stars;
    [SerializeField] private Sprite fullStar;
    [SerializeField] private Sprite emptyStar;
    [SerializeField] private Color emptyColor = new Color(1f, 1f, 1f, 0.45f);

    [Tooltip("Пауза перед появлением каждой звезды (секунды, без учёта паузы игры)")]
    [SerializeField] private float starDelay = 0.25f;

    [Tooltip("Длительность «выпрыгивания» одной звезды")]
    [SerializeField] private float popDuration = 0.25f;

    private int earnedStars;

    public void SetResult(LevelProgress.Result result)
    {
        clearTime.text = FormatStat("clear_time", result.Time, "#F7EFFF");

        string recordLabel = result.IsNewRecord ? "new_record" : "best_time";
        string recordColor = result.IsNewRecord ? "#FFE098" : "#8CE7FF";
        bestTime.text = FormatStat(recordLabel, result.BestTime, recordColor);

        earnedStars = Mathf.Clamp(result.Stars, 0, 3);
        PrepareStars();
    }

    // Окно победы включается после SetResult — тогда и запускаем анимацию
    void OnEnable()
    {
        if (HasStars() && earnedStars > 0)
            StartCoroutine(AnimateStars());
    }

    private bool HasStars()
    {
        return stars != null && stars.Length > 0;
    }

    private void PrepareStars()
    {
        if (!HasStars())
            return;

        // Если звёзды не посчитались (уровень не из списка) — прячем их
        Transform row = stars[0] != null ? stars[0].transform.parent : null;
        if (row != null)
            row.gameObject.SetActive(earnedStars > 0);

        for (int i = 0; i < stars.Length; i++)
        {
            if (stars[i] == null)
                continue;

            bool earned = i < earnedStars;
            stars[i].sprite = earned ? fullStar : emptyStar;
            stars[i].color = earned ? Color.white : emptyColor;
            stars[i].transform.localScale = Vector3.zero;
        }
    }

    // Игра на паузе (timeScale = 0), поэтому время берём unscaled
    private IEnumerator AnimateStars()
    {
        for (int i = 0; i < stars.Length; i++)
        {
            if (stars[i] == null)
                continue;

            yield return new WaitForSecondsRealtime(starDelay);

            Transform star = stars[i].transform;
            float elapsed = 0f;

            while (elapsed < popDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / popDuration);
                // Немного больше 1 в середине — эффект «выпрыгивания»
                float scale = t < 0.6f
                    ? Mathf.Lerp(0f, 1.25f, t / 0.6f)
                    : Mathf.Lerp(1.25f, 1f, (t - 0.6f) / 0.4f);
                star.localScale = Vector3.one * scale;
                yield return null;
            }

            star.localScale = Vector3.one;
        }
    }

    private static string FormatStat(string key, int centiseconds, string color)
    {
        string label = GameLocalization.Get(key);
        string time = LevelProgress.FormatTime(centiseconds);
        return $"<color=#D8C6EF>{label}</color>\n<size=42><color={color}><b>{time}</b></color></size>";
    }
}
