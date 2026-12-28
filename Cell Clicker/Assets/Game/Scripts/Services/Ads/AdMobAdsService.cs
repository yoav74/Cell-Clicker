#if UNITY_ANDROID
using System;
using System.Collections.Concurrent;
using GoogleMobileAds.Api;
using UnityEngine;

namespace CellClicker.Platform
{
    /// <summary>
    /// <see cref="IAdsService"/> on Google Mobile Ads, the only file that knows Google's SDK. Keeps one rewarded ad
    /// loaded: a new one after each show, and when the loaded one gets too old. Google raises its events on a
    /// background thread, so each one goes into a queue that Update runs on the main thread.
    /// </summary>
    public class AdMobAdsService : MonoBehaviour, IAdsService
    {
        // Google's public test unit. A real ad unit id must never be committed.
        private const string RewardedUnitId = "ca-app-pub-3940256099942544/5224354917";

        private const int MaxRetries = 3;
        private const float RetrySeconds = 30f;

        // Google's docs: "ads expire after an hour". Replace them a little earlier.
        private static readonly TimeSpan AdLifetime = TimeSpan.FromMinutes(55);

        private readonly ConcurrentQueue<Action> mainThread = new ConcurrentQueue<Action>();
        private RewardedAd rewarded;
        private DateTime loadedUtc;
        private bool started;
        private bool loading;
        private int retries;

        public bool IsRewardedReady => !IsShowing && rewarded != null && rewarded.CanShowAd();
        public bool IsShowing { get; private set; }

        public void Initialize() => MobileAds.Initialize(_ => mainThread.Enqueue(() =>
        {
            started = true;
            LoadRewarded();
        }));

        public void ShowRewarded(Action onReward)
        {
            if (!IsRewardedReady) return;

            IsShowing = true;
            rewarded.Show(_ => mainThread.Enqueue(() =>
            {
                Debug.Log("Ads: reward earned.");
                onReward?.Invoke();
            }));
        }

        private void Update()
        {
            while (mainThread.TryDequeue(out Action action)) action();

            if (rewarded != null && !IsShowing && DateTime.UtcNow - loadedUtc > AdLifetime) LoadRewarded();
        }

        // Back in the game: the network may have returned after the retries ran out.
        private void OnApplicationPause(bool paused)
        {
            if (paused || !started || rewarded != null) return;

            retries = 0;
            LoadRewarded();
        }

        private void LoadRewarded()
        {
            if (loading) return;

            CancelInvoke(nameof(LoadRewarded));
            rewarded?.Destroy(); // an ad shows only once, and leaks memory if it isn't destroyed
            rewarded = null;
            loading = true;
            RewardedAd.Load(RewardedUnitId, new AdRequest(), (ad, error) => mainThread.Enqueue(() => OnLoaded(ad, error)));
        }

        private void OnLoaded(RewardedAd ad, LoadAdError error)
        {
            loading = false;
            if (error != null || ad == null)
            {
                Debug.LogWarning($"Ads: rewarded ad failed to load: {error?.GetMessage()}");
                // A few slow retries, never an endless loop (Google warns against it).
                if (retries++ < MaxRetries) Invoke(nameof(LoadRewarded), RetrySeconds);
                return;
            }

            Debug.Log("Ads: rewarded ad loaded.");
            retries = 0;
            rewarded = ad;
            loadedUtc = DateTime.UtcNow;
            ad.OnAdFullScreenContentClosed += () => mainThread.Enqueue(OnFinished);
            ad.OnAdFullScreenContentFailed += adError => mainThread.Enqueue(() =>
            {
                Debug.LogWarning($"Ads: rewarded ad failed to show: {adError.GetMessage()}");
                OnFinished();
            });
        }

        private void OnFinished()
        {
            IsShowing = false;
            LoadRewarded();
        }
    }
}
#endif
