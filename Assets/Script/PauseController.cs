using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseController : MonoBehaviour
{
    [SerializeField] private GameObject pauseOverlay;
    [SerializeField] private GameObject pauseButton;
    [SerializeField] private GameObject rewardButton;
    [SerializeField] private Health playerHealth;

    private void Awake()
    {
        Time.timeScale = 1f;

        if (pauseOverlay != null)
            pauseOverlay.SetActive(false);

        if (pauseButton != null)
            pauseButton.SetActive(true);
    }

    private void OnEnable()
    {
        ReleaseAds.AvailabilityChanged += RefreshRewardButton;
    }

    private void OnDisable()
    {
        ReleaseAds.AvailabilityChanged -= RefreshRewardButton;
    }

    public void Pause()
    {
        if (pauseOverlay == null)
        {
            Debug.LogError("Pause overlay is not assigned.", this);
            return;
        }

        LastHeartFeedback.Cancel();
        pauseOverlay.SetActive(true);
        RefreshRewardButton();
        if (pauseButton != null)
            pauseButton.SetActive(false);
        Time.timeScale = 0f;
        GameSounds.SetPaused(true);
    }

    public void Resume()
    {
        Time.timeScale = 1f;
        GameSounds.SetPaused(false);

        if (pauseOverlay != null)
            pauseOverlay.SetActive(false);

        if (pauseButton != null)
            pauseButton.SetActive(true);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        GameSounds.SetPaused(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        GameSounds.SetPaused(false);
        SceneManager.LoadScene("Main menu");
    }

    public void WatchAdForHeart()
    {
        if (playerHealth == null || !playerHealth.CanHeal)
            return;

        ReleaseAds.TryShowReward(() =>
        {
            if (playerHealth != null && playerHealth.CanHeal)
                playerHealth.Heal(1);
            RefreshRewardButton();
        });
    }

    private void RefreshRewardButton()
    {
        if (rewardButton != null)
            rewardButton.SetActive(playerHealth != null && playerHealth.CanHeal && ReleaseAds.RewardAvailable);
    }
}
