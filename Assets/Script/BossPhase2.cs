using UnityEngine;

public class BossPhase2 : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private LevelData levelData;

    [Header("References")]
    [SerializeField] private BossHealth health;
    [SerializeField] private BossShooter shooter;
    [SerializeField] private SpriteRenderer bodyRenderer;

    [Header("Look")]
    [SerializeField] private Color phase2Tint = new Color(1f, 0.55f, 0.55f);

    private bool phase2Started;

    void Awake()
    {
        if (health == null) health = GetComponent<BossHealth>();
        if (shooter == null) shooter = GetComponent<BossShooter>();
        if (bodyRenderer == null) bodyRenderer = GetComponent<SpriteRenderer>();

        if (levelData == null || health == null || shooter == null)
        {
            Debug.LogError("BossPhase2: assign LevelData, BossHealth and BossShooter.", this);
            enabled = false;
        }
    }

    void Update()
    {
        if (phase2Started || Time.timeScale == 0f)
            return;

        float healthPercent = health.HealthPercent;
        if (healthPercent > 0f && healthPercent <= levelData.bossPhase2HealthPercent)
            StartPhase2();
    }

    void StartPhase2()
    {
        phase2Started = true;

        shooter.FireRateMultiplier = levelData.bossPhase2FireRateMultiplier;

        if (bodyRenderer != null)
            bodyRenderer.color = phase2Tint;

        GameSounds.WarnShot();
        Debug.Log("Boss phase 2: fire rate x" + levelData.bossPhase2FireRateMultiplier);
    }
}
