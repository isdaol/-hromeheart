using UnityEngine;

// Касание врага отнимает одно сердце и отбрасывает игрока.
// Физически игрок и враги не сталкиваются (слой Enemy),
// поэтому касание проверяем пересечением формы коллайдеров.
public class EnemyContactDamage : MonoBehaviour
{
    [Header("Contact Damage")]
    [SerializeField] private int damage = 1;

    [Tooltip("Отбрасывание игрока от врага: X — в сторону, Y — вверх")]
    [SerializeField] private Vector2 knockback = new Vector2(6f, 5f);

    [Tooltip("Сколько секунд игрок не управляет движением по X после отбрасывания")]
    [SerializeField] private float knockbackControlLock = 0.25f;

    private Collider2D[] enemyColliders;
    private Transform player;
    private Collider2D[] playerColliders;
    private Health playerHealth;
    private Rigidbody2D playerBody;
    private Player2D playerController;

    void Awake()
    {
        enemyColliders = GetComponents<Collider2D>();
    }

    void FixedUpdate()
    {
        if (!FindPlayer() || playerHealth.CurrentHealth <= 0)
            return;

        // Оглушённый (мигающий) враг не ранит касанием
        if (EnemyHitFlash.Stunned(this))
            return;

        if (!IsTouchingPlayer())
            return;

        int healthBefore = playerHealth.CurrentHealth;
        playerHealth.TakeDamage(damage);

        // Health сам даёт неуязвимость после удара: если сердце не отнялось,
        // значит игрок сейчас неуязвим — не отбрасываем повторно
        if (playerHealth.CurrentHealth < healthBefore)
            Knockback();
    }

    bool FindPlayer()
    {
        if (player != null)
            return playerHealth != null && playerColliders.Length > 0;

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject == null)
            return false;

        player = playerObject.transform;
        playerColliders = playerObject.GetComponentsInChildren<Collider2D>();
        playerHealth = playerObject.GetComponentInParent<Health>();
        playerBody = playerObject.GetComponent<Rigidbody2D>();
        playerController = playerObject.GetComponent<Player2D>();

        return playerHealth != null && playerColliders.Length > 0;
    }

    bool IsTouchingPlayer()
    {
        foreach (Collider2D enemyCollider in enemyColliders)
        {
            if (enemyCollider == null || !enemyCollider.enabled)
                continue;

            foreach (Collider2D playerCollider in playerColliders)
            {
                if (playerCollider == null ||
                    !playerCollider.enabled ||
                    playerCollider.isTrigger)
                {
                    continue;
                }

                if (enemyCollider.Distance(playerCollider).isOverlapped)
                    return true;
            }
        }

        return false;
    }

    void Knockback()
    {
        if (playerBody == null)
            return;

        float direction = Mathf.Sign(player.position.x - transform.position.x);

        if (direction == 0f)
            direction = 1f;

        playerBody.linearVelocity = new Vector2(
            direction * knockback.x,
            knockback.y
        );

        if (playerController != null)
            playerController.LockHorizontalControl(knockbackControlLock);
    }
}
