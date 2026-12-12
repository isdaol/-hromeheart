using System;
using UnityEngine;

public static class LevelProgress
{
    public readonly struct Result
    {
        public int Time { get; }
        public int BestTime { get; }
        public bool IsNewRecord { get; }
        public int Stars { get; }

        public Result(int time, int bestTime = 0, bool isNewRecord = false, int stars = 0)
        {
            Time = time;
            BestTime = bestTime;
            IsNewRecord = isNewRecord;
            Stars = stars;
        }
    }

    private static LevelData[] levels;

    public static void Configure(LevelData[] levelData)
    {
        levels = levelData;
    }

    public static int LevelCount
    {
        get
        {
            return levels == null ? 0 : levels.Length;
        }
    }

    public static LevelData GetLevelData(int levelIndex)
    {
        if (levels == null ||
            levelIndex < 0 ||
            levelIndex >= levels.Length)
        {
            return null;
        }

        return levels[levelIndex];
    }

    public static string GetSceneName(int levelIndex)
    {
        LevelData level = GetLevelData(levelIndex);
        return level != null ? level.sceneName : null;
    }

    public static string GetDisplayName(int levelIndex)
    {
        LevelData level = GetLevelData(levelIndex);

        if (level != null && !string.IsNullOrEmpty(level.displayName))
            return level.displayName;

        return "Level " + (levelIndex + 1);
    }

    public static bool IsUnlocked(int levelIndex)
    {
        LevelData level = GetLevelData(levelIndex);
        SaveManager saveManager = SaveManager.Instance;

        if (level == null ||
            saveManager == null ||
            saveManager.Data == null)
        {
            return false;
        }

        return levelIndex < saveManager.Data.unlockedLevelCount;
    }

    public static int GetBestTime(int levelIndex)
    {
        string sceneName = GetSceneName(levelIndex);
        if (string.IsNullOrEmpty(sceneName))
            return 0;

        return FindTimeRecord(SaveManager.Instance?.Data, sceneName)?.centiseconds ?? 0;
    }

    public static string FormatTime(int centiseconds)
    {
        if (centiseconds <= 0)
            return "—";

        int minutes = centiseconds / 6000;
        int seconds = centiseconds / 100 % 60;
        int fraction = centiseconds % 100;
        return $"{minutes:00}:{seconds:00}.{fraction:00}";
    }

    public static Result CompleteScene(string sceneName)
    {
        Player2D player = UnityEngine.Object.FindAnyObjectByType<Player2D>();
        int time = player != null ? player.ElapsedCentiseconds : 0;

        if (levels == null || string.IsNullOrEmpty(sceneName))
            return new Result(time);

        SaveManager saveManager = SaveManager.Instance;

        if (saveManager == null || saveManager.Data == null)
        {
            Debug.LogError("SaveManager is not available.");
            return new Result(time);
        }

        int completedIndex = Array.FindIndex(
            levels,
            level => level != null && level.sceneName == sceneName
        );

        if (completedIndex < 0)
            return new Result(time);

        int nextUnlockedCount = Mathf.Min(
            completedIndex + 2,
            levels.Length
        );

        if (nextUnlockedCount > saveManager.Data.unlockedLevelCount)
        {
            saveManager.Data.unlockedLevelCount = nextUnlockedCount;
        }

        if (player != null)
        {
            saveManager.Data.bestScore = Mathf.Max(
                saveManager.Data.bestScore,
                player.CurrentScore
            );
        }

        // Звёзды уровня: считаем по оставшимся сердцам
        int stars = CalculateStars();
        saveManager.SaveLevelResult(sceneName, stars);

        LevelTimeRecord record = FindTimeRecord(saveManager.Data, sceneName);
        int bestTime = record?.centiseconds ?? 0;
        bool isNewRecord = time > 0 && (bestTime <= 0 || time < bestTime);
        if (isNewRecord)
        {
            if (record == null)
            {
                record = new LevelTimeRecord { sceneName = sceneName };
                saveManager.Data.levelBestTimes.Add(record);
            }

            bestTime = record.centiseconds = time;
        }

        saveManager.SaveNow();
        return new Result(time, bestTime, isNewRecord, stars);
    }

    private static LevelTimeRecord FindTimeRecord(SaveData data, string sceneName)
    {
        return data?.levelBestTimes?.Find(record => record != null && record.sceneName == sceneName);
    }

    // 3 звезды — ни одного потерянного сердца,
    // 2 — потеряно одно, 1 — уровень просто пройден.
    static int CalculateStars()
    {
        Health health = UnityEngine.Object.FindAnyObjectByType<Health>();

        if (health == null ||
            health.heartImages == null ||
            health.heartImages.Length == 0)
        {
            return 1;
        }

        int maxHearts = health.heartImages.Length;
        int lostHearts = maxHearts - health.CurrentHealth;

        if (lostHearts <= 0)
            return 3;

        if (lostHearts == 1)
            return 2;

        return 1;
    }
}