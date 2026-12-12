using UnityEngine;

// Прыжок от стены и скольжение по стене.
// Компонент добавляется на игрока автоматически из Player2D.Awake,
// поэтому ничего вешать в сценах не нужно.
[RequireComponent(typeof(Rigidbody2D))]
public class WallJump : MonoBehaviour
{
    [Header("Wall Jump")]
    [Tooltip("Скорость вверх при прыжке от стены")]
    [SerializeField] private float jumpUpForce = 9f;

    [Tooltip("Скорость в сторону от стены")]
    [SerializeField] private float pushAwayForce = 6f;

    [Tooltip("Сколько секунд управление по X не перебивает отталкивание")]
    [SerializeField] private float controlLockTime = 0.18f;

    [Header("Wall Slide")]
    [Tooltip("Максимальная скорость падения, пока игрок прижат к стене")]
    [SerializeField] private float maxSlideSpeed = 2.5f;

    [Header("Detection")]
    [Tooltip("Насколько вертикальной должна быть поверхность, чтобы считаться стеной (0..1)")]
    [SerializeField] private float wallNormalThreshold = 0.7f;

    [Tooltip("Сколько секунд после касания стены ещё можно оттолкнуться")]
    [SerializeField] private float graceTime = 0.1f;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Player2D player;

    private bool jumpRequested;
    private float lastWallTime = -10f;
    private float lastGroundTime = -10f;
    private float wallSide;          // +1 = стена справа, -1 = стена слева
    private int wallJumpFrame = -1;

    // Касается стены в воздухе — DoubleJump в этот момент не срабатывает
    public bool CanWallJump =>
        wallJumpFrame == Time.frameCount ||
        (Time.time - lastWallTime <= graceTime &&
         Time.time - lastGroundTime > graceTime);

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        player = GetComponent<Player2D>();
    }

    // Вызывается PlayerInput (так же, как OnJump в Player2D и DoubleJump)
    public void OnJump()
    {
        jumpRequested = true;
    }

    void Update()
    {
        if (Time.timeScale == 0f)
        {
            jumpRequested = false;
            return;
        }

        if (jumpRequested && CanWallJump)
        {
            float direction = -wallSide;

            rb.linearVelocity = new Vector2(
                direction * pushAwayForce,
                jumpUpForce
            );

            if (player != null)
                player.LockHorizontalControl(controlLockTime);

            if (spriteRenderer != null)
                spriteRenderer.flipX = direction < 0f;

            if (animator != null)
                animator.SetBool("IsJumping", true);

            GameSounds.PlayJump();

            // Чтобы не оттолкнуться от той же стены два раза подряд
            lastWallTime = -10f;
            wallJumpFrame = Time.frameCount;
        }

        jumpRequested = false;
    }

    void FixedUpdate()
    {
        // Скольжение: у стены в воздухе падаем медленно
        bool touchingWall = Time.time - lastWallTime <= Time.fixedDeltaTime * 2f;
        bool inAir = Time.time - lastGroundTime > Time.fixedDeltaTime * 2f;

        if (touchingWall && inAir && rb.linearVelocity.y < -maxSlideSpeed)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                -maxSlideSpeed
            );
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.collider.isTrigger)
            return;

        for (int i = 0; i < collision.contactCount; i++)
        {
            Vector2 normal = collision.GetContact(i).normal;

            if (normal.y > 0.5f)
            {
                lastGroundTime = Time.time;
            }
            else if (Mathf.Abs(normal.x) >= wallNormalThreshold)
            {
                lastWallTime = Time.time;
                // Нормаль смотрит от стены к игроку, стена с обратной стороны
                wallSide = -Mathf.Sign(normal.x);
            }
        }
    }
}
