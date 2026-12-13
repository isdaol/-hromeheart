using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class TurretProjectile : MonoBehaviour
{
    [Header("Настройки снаряда")]
    [SerializeField] private float speed = 10f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float lifetime = 4f;

    private Vector2 direction;

    public void SetTarget(Transform target)
    {
        if (target == null)
            return;

        direction = ((Vector2)target.position - (Vector2)transform.position).normalized;

        // Поворачиваем пулю в сторону полёта (полезно для спрайтов пуль вытянутой формы)
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        HandleCollision(other.gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        HandleCollision(collision.gameObject);
    }

    void HandleCollision(GameObject target)
    {
        // Игнорируем турель, чтобы пуля не взрывалась внутри неё при вылете
        if (target.CompareTag("Enemy") || target.GetComponentInParent<Turret>() != null)
            return;

        if (target.CompareTag("Player"))
        {
            Health health = target.GetComponentInParent<Health>();
            if (health != null)
            {
                health.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
        else if (target.CompareTag("Ground")) // Уничтожение о стены/пол
        {
            Destroy(gameObject);
        }
    }
}