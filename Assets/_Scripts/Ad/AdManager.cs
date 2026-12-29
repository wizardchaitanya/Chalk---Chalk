using System;
using System.Collections.Concurrent;
using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;
using UnityEngine;

// Rewarded ads + consent. Put ONE on a root object in MainMenu; it survives scene loads.
public class AdManager : MonoBehaviour
{
    public static AdManager Instance { get; private set; }

    [Header("Keep ticked until release")]
    public bool useTestAds = true;
    public string rewardedAdUnitId = "";     // your real ID (the one with /) ca-app-pub-7919790814125185/3155532243

    const string TestId = "ca-app-pub-3940256099942544/5224354917";
    string UnitId => useTestAds ? TestId : rewardedAdUnitId;

    // ad callbacks can arrive off the main thread: queue them and run in Update
    readonly ConcurrentQueue<Action> mainThread = new ConcurrentQueue<Action>();

    RewardedAd ad;
    bool started, loading, showing;
    float loadedAt, nextTry;

    public bool Ready => !showing && ad != null && ad.CanShowAd();
    public bool PrivacyOptionsRequired =>
        ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;

    void Awake()
    {
        if (Instance) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        // consent first, then ads
        ConsentInformation.Update(new ConsentRequestParameters(), error => mainThread.Enqueue(() =>
        {
            if (error != null) { Debug.LogWarning("Consent: " + error.Message); StartAds(); return; }
            ConsentForm.LoadAndShowConsentFormIfRequired(formError => mainThread.Enqueue(() =>
            {
                if (formError != null) Debug.LogWarning("Consent form: " + formError.Message);
                StartAds();
            }));
        }));

        StartAds();     // uses consent saved from a previous session, if any
    }

    void StartAds()
    {
        if (started || !ConsentInformation.CanRequestAds()) return;
        started = true;
        MobileAds.Initialize(status => mainThread.Enqueue(Load));
    }

    void Load()
    {
        if (loading || showing) return;
        loading = true;
        nextTry = Time.unscaledTime + 60f;      // if this fails, try again in a minute
        ad?.Destroy();
        ad = null;

        RewardedAd.Load(UnitId, new AdRequest(), (loaded, error) => mainThread.Enqueue(() =>
        {
            loading = false;
            if (error != null || loaded == null) { Debug.LogWarning("Ad load failed: " + error); return; }
            ad = loaded;
            loadedAt = Time.unscaledTime;
            ad.OnAdFullScreenContentClosed += () => mainThread.Enqueue(AfterShow);
            ad.OnAdFullScreenContentFailed += e => mainThread.Enqueue(AfterShow);
        }));
    }

    void AfterShow()
    {
        showing = false;
        Load();
    }

    public void ShowForStar()
    {
        if (!Ready || !Wallet.CanEarnAdStar) return;
        showing = true;
        ad.Show(reward => mainThread.Enqueue(Wallet.GrantAdStar));
    }

    public void ShowPrivacyOptions()
    {
        ConsentForm.ShowPrivacyOptionsForm(error =>
        {
            if (error != null) Debug.LogWarning("Privacy form: " + error.Message);
        });
    }

    void Update()
    {
        while (mainThread.TryDequeue(out var action)) action();

        if (!started || loading || showing || Time.unscaledTime < nextTry) return;
        bool expired = ad != null && Time.unscaledTime - loadedAt > 3300f;   // ads expire after 1 hour
        if (ad == null || expired) Load();
    }
}
