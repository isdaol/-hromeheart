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

        Vector2 contact = other.ClosestPoint(transform.position);
        Vector3 hitPoint = new Vector3(contact.x, contact.y, transform.position.z);

        BossHealth boss = other.GetComponentInParent<BossHealth>();

        if (boss != null)
        {
            boss.TakeDamage(stats.damage, hitPoint);
            Release();
            return;
        }


        EnemyHitStun enemy = other.GetComponentInParent<EnemyHitStun>();

        if (enemy != null)
        {
            enemy.TakeHit(hitPoint);
            Release();
        }
    }

    private void Release()
    {
        flying = false;
        returnToPool(this);
    }
}