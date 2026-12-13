using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.Pool;

public class Player2D : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private PlayerStats stats;

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public AudioClip shootSound;
    public AudioClip coinSound;
    public GameObject victoryOverlay;

    [Header("Landing Dust")]
    [Tooltip("Height above the bottom of the current sprite, as a fraction of its height.")]
    [SerializeField, Range(0f, 1f)] private float landingDustHeight = 0.05f;

    private float nextShotTime;
    private ObjectPool<Bullet> bullets;
    private System.Action<Bullet> returnBullet;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private DoubleJump doubleJump;
    private WallJump wallJump;
    private SurvivalTimer survivalTimer;
    private GameObject exitPortal;

    private readonly HashSet<Collider2D> groundContacts = new HashSet<Collider2D>();
    private float nextLandingEffectTime;
    private double levelStartedAt;
    private int coins;
    private readonly HashSet<GameObject> remainingCoins = new HashSet<GameObject>();

    public int CurrentScore => coins;
    public int ElapsedCentiseconds => (int)Math.Clamp(
        Math.Round((Time.timeAsDouble - levelStartedAt) * 100), 1, int.MaxValue);

    private Vector2 moveInput;
    private bool jumpRequested;
    private bool fireRequested;
    private bool completingLevel;
    private bool leavingLevel;
    private bool portalOpened;
    private float horizontalLockUntil;

    void Awake()
    {
        if (stats == null)
        {
            Debug.LogError("PlayerStats is not assigned.", this);
            enabled = false;
            return;
        }

        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        doubleJump = GetComponent<DoubleJump>();

        wallJump = GetComponent<WallJump>();
        if (wallJump == null)
            wallJump = gameObject.AddComponent<WallJump>();

        if (bulletPrefab != null && bulletPrefab.TryGetComponent(out Bullet prototype))
        {
            bullets = new ObjectPool<Bullet>(
                () => Instantiate(prototype),
                // При рестарте сцены пули уничтожаются раньше игрока,
                // поэтому проверяем, что пуля ещё существует
                actionOnRelease: bullet =>
                {
                    if (bullet != null)
                        bullet.gameObject.SetActive(false);
                },
                actionOnDestroy: bullet =>
                {
                    if (bullet != null)
                        Destroy(bullet.gameObject);
                },
                defaultCapacity: 16,
                maxSize: 64);
            returnBullet = ReturnBullet;
        }
    }

    void OnDestroy()
    {
        if (survivalTimer != null)
            survivalTimer.Expired -= TryOpenPortal;

        bullets?.Dispose();
        bullets = null;
    }

    private void ReturnBullet(Bullet bullet)
    {
        if (bullet == null)
            return;

        if (bullets != null)
            bullets.Release(bullet);
        else
            Destroy(bullet.gameObject);
    }

    void Start()
    {
        PlayerProfile.ShowNameAbove(spriteRenderer);
        levelStartedAt = Time.timeAsDouble;
        GameParticles.Prepare();
        ReviveController.Instance?.RecordSafePosition(transform.position);
        remainingCoins.UnionWith(GameObject.FindGameObjectsWithTag("Coin"));
        Debug.Log("Coins in this level: " + remainingCoins.Count);

        exitPortal = GameObject.FindWithTag("Exit");
        if (exitPortal == null)
            return;

        survivalTimer = FindAnyObjectByType<SurvivalTimer>();
        if (survivalTimer != null)
            survivalTimer.Expired += TryOpenPortal;

        TryOpenPortal();
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnJump()
    {
        if (!completingLevel && Time.timeScale > 0f)
            jumpRequested = true;
    }

    public void OnFire()
    {
        fireRequested = true;
    }

    // WallJump на короткое время отключает управление по X
    public void LockHorizontalControl(float seconds)
    {
        horizontalLockUntil = Time.time + seconds;
    }

    void Update()
    {
        if (completingLevel || Time.timeScale == 0f)
            return;

        float x = moveInput.x;

        if (x != 0f && Time.time >= horizontalLockUntil)
            spriteRenderer.flipX = x < 0f;

        if (jumpRequested)
            TryJump();

        jumpRequested = false;

        if (fireRequested && Time.time >= nextShotTime)
            Shoot();

        fireRequested = false;

        if (transform.position.y < -6f)
        {
            if (ReviveController.Instance != null && ReviveController.Instance.TryOfferRevive(transform.position))
                return;

            Debug.Log("Player fell!");
            GameSounds.RestartAfterDefeat(transform.position);
        }
    }

    private void TryJump()
    {
        if (groundContacts.Count > 0)
        {
            groundContacts.Clear();
            Jump(stats.jumpForce);
            return;
        }

        if (wallJump != null && wallJump.TryJump())
            return;

        if (doubleJump != null && doubleJump.TryConsumeAirJump(out float jumpForce))
        {
            Jump(jumpForce);
            GameParticles.PlayLanding(transform.position);
        }
    }

    private void Jump(float jumpForce)
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        animator.SetBool("IsJumping", true);
        GameSounds.PlayJump();
    }

    void FixedUpdate()
    {
        if (completingLevel)
            return;

        float x = moveInput.x;

        // После прыжка от стены даём отталкиванию сработать
        if (Time.time >= horizontalLockUntil)
        {
            rb.linearVelocity = new Vector2(
                x * stats.speed,
                rb.linearVelocity.y
            );
        }

        animator.SetFloat("Speed", Mathf.Abs(x));
    }

    void Shoot()
    {
        if (bullets == null)
        {
            Debug.LogWarning("Bullet Prefab is missing its Bullet component.");
            return;
        }

        bool facingLeft = spriteRenderer.flipX;

        Vector3 direction = facingLeft
            ? Vector3.left
            : Vector3.right;

        Vector3 spawnPosition =
            transform.position + direction * stats.bulletOffset;

        Quaternion rotation = facingLeft
            ? Quaternion.Euler(0f, 0f, 180f)
            : Quaternion.identity;

        bullets.Get().Launch(spawnPosition, rotation, returnBullet);

        GameSounds.PlayGameplayEffect(shootSound);

        nextShotTime = Time.time + stats.shootCooldown;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (completingLevel)
            return;

        if (remainingCoins.Remove(other.gameObject))
        {
            GameSounds.PlayGameplayEffect(coinSound);
            GameParticles.PlayPickup(other.bounds.center);

            Destroy(other.gameObject);
            coins++;

            Debug.Log($"Coins: {coins} / {coins + remainingCoins.Count}");
            TryOpenPortal();
        }
        else if (portalOpened && other.gameObject == exitPortal)
        {
            ShowVictory();
        }
    }

    private void TryOpenPortal()
    {
        if (portalOpened || exitPortal == null)
            return;

        bool timerExpired = survivalTimer != null && survivalTimer.HasExpired;
        if (remainingCoins.Count != 0 && !timerExpired)
            return;

        portalOpened = true;
        if (exitPortal.TryGetComponent(out Animator portalAnimator))
            portalAnimator.SetBool("IsOpen", true);

        if (survivalTimer != null)
            survivalTimer.ShowPortalOpened();

        Debug.Log("Exit portal opened.");
    }

    void ShowVictory()
    {
        if (completingLevel)
            return;

        completingLevel = true;

        LevelProgress.Result result = LevelProgress.CompleteScene(
            SceneManager.GetActiveScene().name
        );

        if (victoryOverlay == null)
        {
            Debug.LogError(
                "Cannot show victory screen: VictoryOverlay is not assigned."
            );
            completingLevel = false;
            return;
        }

        LastHeartFeedback.Cancel();
        Time.timeScale = 0f;
        victoryOverlay.GetComponentInChildren<VictoryTimes>(true)?.SetResult(result);
        victoryOverlay.SetActive(true);
        GameParticles.PlayVictory(victoryOverlay);
        GameSounds.PlayVictory();
    }

    public void ReturnToMainMenu()
    {
        LeaveLevel(() => SceneManager.LoadScene("Main menu"));
    }

    public void LeaveLevel(Action loadScene)
    {
        if (leavingLevel)
            return;
        leavingLevel = true;

        void ResumeAndLoad()
        {
            Time.timeScale = 1f;
            loadScene();
        }

        if (!ReleaseAds.TryShowBetweenLevels(ResumeAndLoad))
            ResumeAndLoad();
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground") && HasGroundContact(other))
        {
            groundContacts.Add(other.collider);
            doubleJump?.ResetAirJumps();
            animator.SetBool("IsJumping", false);
            PlayLandingEffect(other);
            ReviveController.Instance?.RecordSafePosition(transform.position);
        }

        if (other.gameObject.CompareTag("Enemy"))
        {
            if (ReviveController.Instance != null && ReviveController.Instance.TryOfferRevive(transform.position))
                return;

            Debug.Log("Game over");
            GameSounds.RestartAfterDefeat(transform.position);
        }

        if (other.gameObject.CompareTag("Spikes"))
        {
            if (ReviveController.Instance != null && ReviveController.Instance.TryOfferRevive(transform.position))
                return;

            Debug.Log("You hit the spikes!");
            GameSounds.RestartAfterDefeat(transform.position);
        }
    }

    void OnCollisionExit2D(Collision2D other)
    {
        groundContacts.Remove(other.collider);
    }

    private static bool HasGroundContact(Collision2D collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
                return true;
        }

        return false;
    }

    private void PlayLandingEffect(Collision2D collision)
    {
        if (Time.time < nextLandingEffectTime)
            return;

        for (int i = 0; i < collision.contactCount; i++)
        {
            ContactPoint2D contact = collision.GetContact(i);
            float impactSpeed = Mathf.Abs(Vector2.Dot(collision.relativeVelocity, contact.normal));
            if (contact.normal.y < 0.55f || impactSpeed < 1.25f)
                continue;

            // The collider sits well above the robot's feet in the first three levels.
            Bounds spriteBounds = spriteRenderer.bounds;
            float feetY = Mathf.Lerp(spriteBounds.min.y, spriteBounds.max.y, landingDustHeight);
            Vector3 feet = new Vector3(spriteBounds.center.x, feetY, transform.position.z);
            nextLandingEffectTime = Time.time + 0.12f;
            GameParticles.PlayLanding(feet);
            break;
        }
    }
}
