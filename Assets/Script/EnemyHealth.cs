using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;
    private int currentHealth;
    private EnemyHitFlash hitFlash;

    private void Awake()
    {
        currentHealth = maxHealth;
        hitFlash = GetComponent<EnemyHitFlash>();
    }

    public void TakeDamage(int damage, Vector3 hitPosition)
    {
        if (currentHealth <= 0 || damage <= 0) return;

        currentHealth -= damage;

        if (hitFlash != null)
            hitFlash.TakeHit(hitPosition);
        else
            GameParticles.PlayHit(hitPosition);

        if (currentHealth <= 0)
        {
            GameParticles.PlayDeath(transform.position);
            Destroy(gameObject);
        }
    }
}