using System;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private ProjectileStats stats;

    private Rigidbody2D body;
    private Action<Bullet> returnToPool;
    private float expiresAt;
    private bool flying;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    public void Launch(Vector3 position, Quaternion rotation, Action<Bullet> release)
    {
        returnToPool = release;
        if (stats == null)
        {
            Debug.LogError("ProjectileStats is not assigned.", this);
            returnToPool(this);
            return;
        }

        transform.SetPositionAndRotation(position, rotation);
        expiresAt = Time.time + stats.lifetime;
        flying = true;
        gameObject.SetActive(true);

        if (body != null)
        {
            body.linearVelocity = transform.right * stats.speed;
            body.angularVelocity = 0f;
        }
    }

    void Update()
    {
        if (flying && Time.time >= expiresAt)
            Release();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!flying)
            return;

        BossHealth boss = other.GetComponentInParent<BossHealth>();
        if (boss != null)
        {
            Vector2 contact = other.ClosestPoint(transform.position);
            boss.TakeDamage(stats.damage, new Vector3(contact.x, contact.y, transform.position.z));
            Release();
            return;
        }

        // Обычный враг со здоровьем: получает урон и умирает при 0 HP
        EnemyHealth enemyHealth = other.GetComponentInParent<EnemyHealth>();
        if (enemyHealth != null)
        {
            Vector2 contact = other.ClosestPoint(transform.position);
            enemyHealth.TakeDamage(stats.damage, new Vector3(contact.x, contact.y, transform.position.z));
            Release();
            return;
        }

        // Запасной вариант, если на враге висит только EnemyHitFlash без EnemyHealth
        EnemyHitFlash enemy = other.GetComponentInParent<EnemyHitFlash>();
        if (enemy != null)
        {
            Vector2 contact = other.ClosestPoint(transform.position);
            enemy.TakeHit(new Vector3(contact.x, contact.y, transform.position.z));
            Release();
        }
    }

    private void Release()
    {
        flying = false;
        returnToPool(this);
    }
}