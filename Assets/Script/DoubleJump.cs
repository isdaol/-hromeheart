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

        groundContacts++;
        airJumpsLeft = levelData.extraAirJumps; 
    }

    void OnCollisionExit2D(Collision2D other)
    {
        if (!other.gameObject.CompareTag("Ground"))
            return;

        groundContacts = Mathf.Max(0, groundContacts - 1);
    }
}
