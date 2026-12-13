using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BossHealth : MonoBehaviour
{
    private static readonly int HitTime = Shader.PropertyToID("_HitTime");

    [Header("Data")]
    [SerializeField] private BossStats stats;

    [Header("UI")]
    public Image healthFill;
    public GameObject victoryOverlay;

    [Header("Hit Flash")]
    [SerializeField] private SpriteRenderer hitFlashRenderer;

    private int currentHealth;
    private MaterialPropertyBlock hitFlashProperties;

    public float HealthPercent =>
        stats == null || stats.maxHealth <= 0
            ? 1f
            : (float)currentHealth / stats.maxHealth;

    void Start()
    {
        if (stats == null)
        {
            Debug.LogError("BossStats is not assigned.", this);
            enabled = false;
            return;
        }

        currentHealth = stats.maxHealth;
        UpdateHealthBar();
    }

    public void TakeDamage(int damage, Vector3 hitPosition)
    {
        if (currentHealth <= 0 || damage <= 0)
            return;

        currentHealth = Mathf.Clamp(
            currentHealth - damage,
            0,
            stats.maxHealth
        );

        UpdateHealthBar();
        GameParticles.PlayHit(hitPosition);
        if (hitFlashRenderer != null)
        {
            hitFlashProperties ??= new MaterialPropertyBlock();
            hitFlashRenderer.GetPropertyBlock(hitFlashProperties);
            hitFlashProperties.SetFloat(HitTime, Time.time);
            hitFlashRenderer.SetPropertyBlock(hitFlashProperties);
        }

        if (currentHealth <= 0)
        {
            LevelProgress.Result result = LevelProgress.CompleteScene(
                SceneManager.GetActiveScene().name
            );

            if (victoryOverlay != null)
            {
                LastHeartFeedback.Cancel();
                victoryOverlay.GetComponentInChildren<VictoryTimes>(true)?.SetResult(result);
                victoryOverlay.SetActive(true);
                GameParticles.PlayVictory(victoryOverlay);
                Time.timeScale = 0f;
                GameSounds.PlayVictory();
            }
            else
            {
                Debug.LogError(
                    "Cannot show victory screen: VictoryOverlay is not assigned."
                );
            }

            Destroy(gameObject);
        }
    }

    void UpdateHealthBar()
    {
        if (healthFill != null)
        {
            healthFill.fillAmount =
                (float)currentHealth / stats.maxHealth;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (ReviveController.Instance != null && ReviveController.Instance.TryOfferRevive(collision.transform.position))
                return;

            GameSounds.RestartAfterDefeat(collision.transform.position);
        }
    }
}