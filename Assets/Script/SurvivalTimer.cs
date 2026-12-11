using System;
using UnityEngine;
using TMPro;

public class SurvivalTimer : MonoBehaviour
{
    [Header("Level Data")]
    public LevelData levelData;

    public TMP_Text timerText;
    public event Action Expired;

    private float timeLeft;
    public bool HasExpired { get; private set; }

    void Start()
    {
        if (levelData == null)
        {
            Debug.LogError("LevelData is not assigned.", this);
            enabled = false;
            return;
        }

        if (levelData.goalType != LevelGoalType.SurviveTimer)
        {
            enabled = false;
            return;
        }

        if (levelData.survivalTime <= 0f)
        {
            Debug.LogError(
                "Survival Timer goal requires a positive Survival Time.",
                this
            );
            enabled = false;
            return;
        }

        timeLeft = levelData.survivalTime;
        UpdateTimerText();
    }

    void Update()
    {
        if (HasExpired)
            return;

        timeLeft -= Time.deltaTime;

        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            HasExpired = true;
            UpdateTimerText();
            Debug.Log($"{levelData.survivalTime} seconds survived.");
            Expired?.Invoke();
            return;
        }

        UpdateTimerText();
    }

    public void ShowPortalOpened()
    {
        enabled = false;
        if (timerText != null)
            timerText.text = GameLocalization.Get("enter_portal");
    }

    void UpdateTimerText()
    {
        if (timerText == null)
            return;

        int seconds = Mathf.CeilToInt(timeLeft);
        timerText.text = string.Format(GameLocalization.Get("timer"), seconds);
    }
}
