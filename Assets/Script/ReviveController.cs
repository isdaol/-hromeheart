using UnityEngine;
using UnityEngine.UI;

public class ReviveController : MonoBehaviour
{
    public static ReviveController Instance { get; private set; }

    [Header("UI")]
    [SerializeField] private GameObject revivePanel;
    [SerializeField] private Button watchAdButton;
    [SerializeField] private Button restartButton;

    [Header("Player")]
    [SerializeField] private Health playerHealth;
    [SerializeField] private Transform playerTransform;

    private bool usedReviveThisRun;
    private Vector3 pendingDeathPosition;
    private Vector3 lastSafePosition;
    private bool hasSafePosition;

    private void Awake()
    {
        Instance = this;
        if (revivePanel != null)
            revivePanel.SetActive(false);

        if (watchAdButton != null)
            watchAdButton.onClick.AddListener(OnWatchAdClicked);

        if (restartButton != null)
            restartButton.onClick.AddListener(DeclineRevive);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void RecordSafePosition(Vector3 position)
    {
        lastSafePosition = position;
        hasSafePosition = true;
    }

    /// <summary>
    /// Возвращает true, если показано окно возрождения за рекламу.
    /// Возвращает false, если возрождение недоступно (можно сразу перезапускать уровень).
    /// </summary>
    public bool TryOfferRevive(Vector3 deathPosition)
    {
        if (usedReviveThisRun || revivePanel == null || playerHealth == null)
            return false;

    #if !UNITY_EDITOR
        if (!ReleaseAds.RewardAvailable)
            return false;
    #endif

        pendingDeathPosition = deathPosition;
        LastHeartFeedback.Cancel();
        Time.timeScale = 0f;
        GameSounds.SetPaused(true);
        revivePanel.SetActive(true);
        return true;
    }

    private void OnWatchAdClicked()
    {
    #if UNITY_EDITOR
        usedReviveThisRun = true;
        if (revivePanel != null)
            revivePanel.SetActive(false);

        Time.timeScale = 1f;
        GameSounds.SetPaused(false);
        RevivePlayer();
        return;
    #endif

        bool started = ReleaseAds.TryShowReward(() =>
        {
            usedReviveThisRun = true;
            if (revivePanel != null)
                revivePanel.SetActive(false);

            Time.timeScale = 1f;
            GameSounds.SetPaused(false);
            RevivePlayer();
        });

        if (!started)
            DeclineRevive();
    }

    public void DeclineRevive()
    {
        if (revivePanel != null)
            revivePanel.SetActive(false);

        Time.timeScale = 1f;
        GameSounds.SetPaused(false);
        GameSounds.RestartAfterDefeat(pendingDeathPosition);
    }

    private void RevivePlayer()
    {
        if (playerTransform != null)
        {
            if (hasSafePosition)
                playerTransform.position = lastSafePosition;

            if (playerTransform.TryGetComponent<Rigidbody2D>(out var rb))
                rb.linearVelocity = Vector2.zero;
        }

        playerHealth.ReviveWithOneHeart();
    }
}