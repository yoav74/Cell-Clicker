using System;
using System.Collections;
using UnityEngine;

namespace CellClicker.Platform
{
    /// <summary><see cref="IAdsService"/> for the Editor: no SDK and no ad, just a short wait that always pays.</summary>
    public class DummyAdsService : MonoBehaviour, IAdsService
    {
        private const float LoadSeconds = 1f;
        private const float AdSeconds = 2f;

        public bool IsRewardedReady { get; private set; }
        public bool IsShowing { get; private set; }

        public void Initialize() => StartCoroutine(Load());

        public void ShowRewarded(Action onReward)
        {
            if (IsRewardedReady) StartCoroutine(Show(onReward));
        }

        private IEnumerator Load()
        {
            yield return new WaitForSecondsRealtime(LoadSeconds);
            IsRewardedReady = true;
        }

        private IEnumerator Show(Action onReward)
        {
            IsRewardedReady = false;
            IsShowing = true;
            Debug.Log("Ads: showing a pretend rewarded ad");
            yield return new WaitForSecondsRealtime(AdSeconds);
            IsShowing = false;
            StartCoroutine(Load()); // before the reward, so an error in it can't stop the next ad
            onReward?.Invoke();
        }
    }
}
