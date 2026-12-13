using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private PlayerStats stats;

    [Header("Heart UI")]
    public Image[] heartImages;
    public Sprite fullHeart;
    public Sprite emptyHeart;

    [Header("Sounds")]
    public AudioClip damageSound;

    private int currentHealth;
    private bool isInvincible;

    private SpriteRenderer spriteRenderer;

    public int CurrentHealth => currentHealth;
    public bool CanHeal => stats != null && currentHealth > 0 && currentHealth < stats.maxHealth;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (stats == null)
        {
            Debug.LogError("PlayerStats is not assigned.", this);
            enabled = false;
            return;
        }

        currentHealth = stats.maxHealth;
        UpdateHearts();
    }

    public void TakeDamage(int damage)
    {
        if (isInvincible || currentHealth <= 0)
            return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        Debug.Log(
            "HP: " + currentHealth + " / " + stats.maxHealth
        );

        UpdateHearts();

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        if (damage > 0)
            GameParticles.PlayHit(transform.position);

        bool lastHeartHit = damage > 0 && currentHealth == 1;
        if (lastHeartHit)
            LastHeartFeedback.Play();

        GameSounds.PlayGameplayEffect(damageSound);
        StartCoroutine(InvincibilityCoroutine(lastHeartHit));
    }

    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(
            currentHealth + amount,
            stats.maxHealth
        );

        Debug.Log(
            "HP restored: " + currentHealth + " / " + stats.maxHealth
        );

        UpdateHearts();
    }

    void UpdateHearts()
    {
        if (heartImages == null)
            return;

        for (int i = 0; i < heartImages.Length; i++)
        {
            if (heartImages[i] == null)
                continue;

            heartImages[i].sprite =
                i < currentHealth ? fullHeart : emptyHeart;
        }
    }

    IEnumerator InvincibilityCoroutine(bool lastHeartHit)
    {
        isInvincible = true;
        if (lastHeartHit && Time.timeScale == 0f)
            yield return new WaitUntil(() => Time.timeScale > 0f);

        float elapsed = 0f;

        while (elapsed < stats.invincibilityDuration)
        {
            if (spriteRenderer != null)
                spriteRenderer.enabled = !spriteRenderer.enabled;

            yield return new WaitForSeconds(stats.blinkInterval);
            elapsed += stats.blinkInterval;
        }

        if (spriteRenderer != null)
            spriteRenderer.enabled = true;

        isInvincible = false;
    }

    void Die()
    {
        if (ReviveController.Instance != null && ReviveController.Instance.TryOfferRevive(transform.position))
            return;

        Debug.Log("Game Over! Restarting level.");
        GameSounds.RestartAfterDefeat(transform.position);
    }

    public void ReviveWithOneHeart()
    {
        currentHealth = 1;
        UpdateHearts();
        StopAllCoroutines();
        StartCoroutine(InvincibilityCoroutine(false));
    }
}
