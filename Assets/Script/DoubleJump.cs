using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class DoubleJump : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private LevelData levelData;

    private Rigidbody2D rb;
    private Animator animator;
    private WallJump wallJump;

    private int groundContacts;
    private int airJumpsLeft;
    private bool jumpRequested;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        wallJump = GetComponent<WallJump>();

        if (levelData == null)
        {
            Debug.LogError("LevelData is not assigned on DoubleJump.", this);
            enabled = false;
        }
    }

    // Можно вызывать из UI-кнопки или Unity Input System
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

        // Поддержка нажатия Space с клавиатуры
        if (Input.GetKeyDown(KeyCode.Space))
        {
            jumpRequested = true;
        }

        bool inAir = groundContacts == 0;

        // У стены прыжок делает WallJump, двойной прыжок не тратим
        if (wallJump == null)
            wallJump = GetComponent<WallJump>();

        if (jumpRequested && wallJump != null && wallJump.CanWallJump)
        {
            jumpRequested = false;
            return;
        }

        if (jumpRequested && inAir && airJumpsLeft > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, levelData.airJumpForce);
            airJumpsLeft--;

            if (animator != null)
                animator.SetBool("IsJumping", true);

            GameSounds.PlayJump();
            GameParticles.PlayLanding(transform.position);
        }

        jumpRequested = false;
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (levelData == null || !other.gameObject.CompareTag("Ground"))
            return;

        // Проверяем, что персонаж приземлился на пол сверху, а не ударился головой или боком
        foreach (ContactPoint2D contact in other.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                groundContacts++;
                airJumpsLeft = levelData.extraAirJumps;
                break;
            }
        }
    }

    void OnCollisionExit2D(Collision2D other)
    {
        if (!other.gameObject.CompareTag("Ground"))
            return;

        groundContacts = Mathf.Max(0, groundContacts - 1);
    }
}