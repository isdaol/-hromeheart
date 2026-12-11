using UnityEngine;

public enum LevelGoalType
{
    CollectAllCoins,
    SurviveTimer
}

[CreateAssetMenu(
    fileName = "LevelData",
    menuName = "Chromeheart/Data/Level Data"
)]
public class LevelData : ScriptableObject
{
    [Header("Level")]
    public string displayName;
    public string sceneName;

    [Header("Goal")]
    public LevelGoalType goalType = LevelGoalType.CollectAllCoins;

    [Header("Timer")]
    [Min(0f)] public float survivalTime;

    [Header("Hazard Spawner")]
    public bool useSpawner;
    public Hazard[] hazards;
    public float spawnInterval;
    public float sidePadding;
    public float topOffset;

    [Tooltip("Позиции появления в пределах фона: X и Y от 0 до 1.")]
    public Vector2[] normalizedSpawnPoints;

    [Header("Player Abilities")]
    [Tooltip("Сколько дополнительных прыжков в воздухе. 0 = двойного прыжка нет на этом уровне.")]
    [Min(0)] public int extraAirJumps = 0;

    [Tooltip("Сила прыжка в воздухе (скорость вверх).")]
    [Min(0f)] public float airJumpForce = 8f;

    [Header("Boss Phase 2")]
    [Tooltip("При какой доле здоровья начинается вторая фаза: 0.5 = 50%.")]
    [Range(0f, 1f)] public float bossPhase2HealthPercent = 0.5f;

    [Tooltip("Во сколько раз быстрее стреляет босс во второй фазе. 1.5 = на 50% чаще.")]
    [Min(1f)] public float bossPhase2FireRateMultiplier = 1.5f;
}