#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
#define CHROMEHEART_MOBILE_ADS
#endif

using System;
using UnityEngine;

#if CHROMEHEART_MOBILE_ADS
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using GoogleMobileAds.Ump.Api;
using System.Collections;
using UnityEngine.SceneManagement;
#endif

public sealed class ReleaseAds : MonoBehaviour
{
    public static event Action AvailabilityChanged;

    private static void NotifyAvailabilityChanged()
    {
        AvailabilityChanged?.Invoke();
    }

    public static bool RewardAvailable
    {
        get
        {
#if CHROMEHEART_MOBILE_ADS
            return instance != null && !instance.showingFullscreen &&
                   instance.rewarded != null && instance.rewarded.CanShowAd();
#else
            return false;
#endif
        }
    }

    public static bool TryShowReward(Action grantReward)
    {
#if CHROMEHEART_MOBILE_ADS
        if (RewardAvailable)
        {
            instance.ShowReward(grantReward);
            return true;
        }
#endif
        return false;
    }

    public static bool TryShowBetweenLevels(Action continueToMenu)
    {
#if CHROMEHEART_MOBILE_ADS
        return instance != null && instance.ShowLevelBreak(continueToMenu);
#else
        return false;
#endif
    }

    public static void OpenPrivacyOptions()
    {
#if CHROMEHEART_MOBILE_ADS
        if (ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required)
            ConsentForm.ShowPrivacyOptionsForm(error =>
            {
                if (error != null)
                    Debug.LogWarning("Ad privacy options: " + error.Message);
            });
#endif
    }

    public static bool PrivacyOptionsRequired
    {
        get
        {
#if CHROMEHEART_MOBILE_ADS
            return ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;
#else
            return false;
#endif
        }
    }

#if CHROMEHEART_MOBILE_ADS
    // Google test ad units for the current platform.
#if UNITY_IOS
    private const string BannerUnit = "ca-app-pub-3940256099942544/2934735716";
    private const string InterstitialUnit = "ca-app-pub-3940256099942544/4411468910";
    private const string RewardedUnit = "ca-app-pub-3940256099942544/1712485313";
#else
    private const string BannerUnit = "ca-app-pub-3940256099942544/6300978111";
    private const string InterstitialUnit = "ca-app-pub-3940256099942544/1033173712";
    private const string RewardedUnit = "ca-app-pub-3940256099942544/5224354917";
#endif
    private const string LastInterstitialKey = "Chromeheart.LastInterstitialUtc";
    private const int InterstitialDelaySeconds = 180;

    private static ReleaseAds instance;
    private BannerView banner;
    private InterstitialAd interstitial;
    private RewardedAd rewarded;
    private bool initialized;
    private bool showingFullscreen;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        var service = new GameObject("Release Ads");
        DontDestroyOnLoad(service);
        instance = service.AddComponent<ReleaseAds>();
    }

    private void Start()
    {
        MobileAdsEventExecutor.Initialize();
        SceneManager.sceneLoaded += OnSceneLoaded;
        ConsentInformation.Update(new ConsentRequestParameters(), error => OnMainThread(() =>
        {
            if (error != null)
            {
                Debug.LogWarning("Ad consent update: " + error.Message);
                InitializeIfAllowed();
                return;
            }

            ConsentForm.LoadAndShowConsentFormIfRequired(_ =>
                OnMainThread(InitializeIfAllowed));
        }));
    }

    private void InitializeIfAllowed()
    {
        NotifyAvailabilityChanged();
        if (!ConsentInformation.CanRequestAds())
            return;

        MobileAds.Initialize(_ => OnMainThread(() =>
        {
            initialized = true;
            RefreshBanner();
            LoadInterstitial();
            LoadReward();
        }));
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        DestroyBanner();
        interstitial?.Destroy();
        rewarded?.Destroy();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        RefreshBanner();
    }

    private void RefreshBanner()
    {
        if (!initialized)
            return;

        if (SceneManager.GetActiveScene().name != "Main menu")
        {
            DestroyBanner();
            return;
        }

        if (banner != null)
            return;

        var menuBanner = new BannerView(BannerUnit, AdSize.Banner, AdPosition.bottom);
        banner = menuBanner;
        menuBanner.OnBannerAdLoadFailed += error => OnMainThread(() =>
        {
            if (banner != menuBanner)
                return;

            Debug.LogWarning("Test banner failed to load: " + error.GetMessage());
            DestroyBanner();
            StartCoroutine(RetryLoad(RefreshBanner));
        });
        menuBanner.LoadAd(new AdRequest());
    }

    private void DestroyBanner()
    {
        var previousBanner = banner;
        banner = null;
        previousBanner?.Destroy();
    }

    private void LoadInterstitial()
    {
        InterstitialAd.Load(InterstitialUnit, new AdRequest(), (ad, error) => OnMainThread(() =>
        {
            if (error != null || ad == null)
            {
                StartCoroutine(RetryLoad(LoadInterstitial));
                return;
            }
            interstitial = ad;
        }));
    }

    private void LoadReward()
    {
        RewardedAd.Load(RewardedUnit, new AdRequest(), (ad, error) => OnMainThread(() =>
        {
            if (error != null || ad == null)
            {
                StartCoroutine(RetryLoad(LoadReward));
                return;
            }
            rewarded = ad;
            NotifyAvailabilityChanged();
        }));
    }

    private static void OnMainThread(Action action)
    {
        MobileAdsEventExecutor.ExecuteInUpdate(action);
    }

    private IEnumerator RetryLoad(Action load)
    {
        yield return new WaitForSecondsRealtime(30f);
        load();
    }

    private bool ShowLevelBreak(Action continueToMenu)
    {
        long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        if (long.TryParse(PlayerPrefs.GetString(LastInterstitialKey), out long previous) &&
            now - previous < InterstitialDelaySeconds)
            return false;

        if (showingFullscreen || interstitial == null || !interstitial.CanShowAd())
            return false;

        var ad = interstitial;
        interstitial = null;
        showingFullscreen = true;
        PlayerPrefs.SetString(LastInterstitialKey, now.ToString());
        PlayerPrefs.Save();

        bool finished = false;
        void Finish()
        {
            if (finished)
                return;
            finished = true;
            ad.Destroy();
            showingFullscreen = false;
            LoadInterstitial();
            continueToMenu();
        }

        ad.OnAdFullScreenContentClosed += () => OnMainThread(Finish);
        ad.OnAdFullScreenContentFailed += _ => OnMainThread(Finish);
        ad.Show();
        return true;
    }

    private void ShowReward(Action grantReward)
    {
        var ad = rewarded;
        rewarded = null;
        showingFullscreen = true;
        NotifyAvailabilityChanged();

        bool finished = false;
        bool granted = false;
        void Finish()
        {
            if (finished)
                return;
            finished = true;
            ad.Destroy();
            showingFullscreen = false;
            LoadReward();
        }

        ad.OnAdFullScreenContentClosed += () => OnMainThread(Finish);
        ad.OnAdFullScreenContentFailed += _ => OnMainThread(Finish);
        ad.Show(_ => OnMainThread(() =>
        {
            if (granted)
                return;
            granted = true;
            grantReward();
        }));
    }
#endif
}
