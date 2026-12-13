using UnityEngine;

public class Turret : MonoBehaviour
{
    [Header("Зона действия и стрельба")]
    [SerializeField] private float detectionRadius = 8f;
    [SerializeField] private float fireRate = 1.5f;
    [SerializeField] private float rotationSpeed = 8f;

    [Header("Ссылки на объекты")]
    [SerializeField] private Transform rotatingPart;       // Вращающаяся голова/дуло турели
    [SerializeField] private Transform firePoint;          // Точка, откуда вылетает пуля (на конце дула)
    [SerializeField] private GameObject projectilePrefab;  // Префаб TurretProjectile

    [Header("Настройки поиска игрока")]
    [SerializeField] private string playerTag = "Player";

    private Transform playerTransform;
    private float fireTimer;

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag(playerTag);
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    void Update()
    {
        if (playerTransform == null) return;

        float distance = Vector2.Distance(transform.position, playerTransform.position);

        if (distance <= detectionRadius)
        {
            AimAtPlayer();

            fireTimer -= Time.deltaTime;
            if (fireTimer <= 0f)
            {
                Shoot();
                fireTimer = fireRate;
            }
        }
    }

    void AimAtPlayer()
    {
        if (rotatingPart == null) return;

        Vector2 direction = (Vector2)playerTransform.position - (Vector2)rotatingPart.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Поворачиваем только вращающуюся голову турели к игроку
        Quaternion targetRotation = Quaternion.Euler(0f, 0f, angle);
        rotatingPart.rotation = Quaternion.Slerp(rotatingPart.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }

    void Shoot()
    {
        if (projectilePrefab == null || firePoint == null) return;

        GameObject bulletObj = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);

        TurretProjectile projectile = bulletObj.GetComponent<TurretProjectile>();
        if (projectile != null)
        {
            projectile.SetTarget(playerTransform);
        }
    }

    // Визуальное отображение радиуса действия турели в окне Scene
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}