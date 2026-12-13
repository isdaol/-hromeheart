using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class WallBounceDrone : MonoBehaviour
{
    [Header("Движение и разворот от стен")]
    [SerializeField] private float speed = 4f;
    [SerializeField] private bool startMovingRight = true;
    [SerializeField] private float wallCheckDistance = 0.6f; // Дистанция луча перед дроном
    [SerializeField] private LayerMask wallLayer;            // Слой стен/препятствий

    [Header("Зона видимости и стрельба")]
    [SerializeField] private float detectionRadius = 8f;
    [SerializeField] private float fireRate = 1.5f;
    [SerializeField] private Transform firePoint;            // Точка вылета пули (на конце пушки)
    [SerializeField] private GameObject projectilePrefab;  // Префаб с компонентом TurretProjectile
    [SerializeField] private string playerTag = "Player";

    private Rigidbody2D rb;
    private Transform playerTransform;
    private int moveDirection; // 1 = вправо, -1 = влево
    private float fireTimer;
    private float flipCooldown; // Защита от двойного разворота за один кадр

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f; // Чтобы дрон не падал
        rb.freezeRotation = true;
    }

    void Start()
    {
        moveDirection = startMovingRight ? 1 : -1;
        UpdateFacingDirection();

        GameObject player = GameObject.FindGameObjectWithTag(playerTag);
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    void Update()
    {
        if (flipCooldown > 0f)
            flipCooldown -= Time.deltaTime;

        CheckForWall();
        HandleShooting();
    }

    void FixedUpdate()
    {
        // Летим строго горизонтально в текущем направлении
        rb.linearVelocity = new Vector2(moveDirection * speed, 0f);
    }

    void CheckForWall()
    {
        if (flipCooldown > 0f) return;

        // Пускаем луч вперёд по направлению полёта
        Vector2 rayDirection = Vector2.right * moveDirection;
        RaycastHit2D hit = Physics2D.Raycast(transform.position, rayDirection, wallCheckDistance, wallLayer);

        if (hit.collider != null)
        {
            FlipDirection();
        }
    }

    // Запасной вариант: если дрон врежется коллайдером в стену напрямую
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (flipCooldown > 0f) return;

        // Проверяем, что столкновение было боковым (со стеной)
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (Mathf.Abs(contact.normal.x) > 0.5f)
            {
                FlipDirection();
                break;
            }
        }
    }

    void FlipDirection()
    {
        moveDirection *= -1;
        flipCooldown = 0.2f;
        UpdateFacingDirection();
    }

    void UpdateFacingDirection()
    {
        // Отзеркаливаем спрайт дрона (и точку firePoint вместе с ним) по оси X
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * moveDirection;
        transform.localScale = scale;
    }

    void HandleShooting()
    {
        if (playerTransform == null) return;

        float distance = Vector2.Distance(transform.position, playerTransform.position);

        if (distance <= detectionRadius)
        {
            fireTimer -= Time.deltaTime;
            if (fireTimer <= 0f)
            {
                Shoot();
                fireTimer = fireRate;
            }
        }
    }

    void Shoot()
    {
        if (projectilePrefab == null || firePoint == null) return;

        GameObject bulletObj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

        TurretProjectile projectile = bulletObj.GetComponent<TurretProjectile>();
        if (projectile != null)
        {
            projectile.SetTarget(playerTransform);
        }
    }

    // Отрисовка радиуса видимости (красный) и луча проверки стены (жёлтый) в окне Scene
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.color = Color.yellow;
        int dir = Application.isPlaying ? moveDirection : (startMovingRight ? 1 : -1);
        Gizmos.DrawLine(transform.position, transform.position + Vector3.right * dir * wallCheckDistance);
    }
}