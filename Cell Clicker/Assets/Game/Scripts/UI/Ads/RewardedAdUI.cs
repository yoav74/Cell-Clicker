using CellClicker.Core;
using CellClicker.Platform;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CellClicker.UI
{
    /// <summary>
    /// The Level's "Watch ad" offer. Hidden until the player makes DNA/sec, tappable only while an ad is ready,
    /// and paid only when the ads service says the reward was earned, never on the tap.
    /// </summary>
    public class RewardedAdUI : MonoBehaviour
    {
        [SerializeField] private DnaBank bank;
        [SerializeField] private DnaGenerator generator;
        [SerializeField] private SaveSystem saveSystem;
        [SerializeField] private FloatingTextSpawner popups;
        [SerializeField] private Button button;
        [SerializeField] private TMP_Text label;
        [Tooltip("Seconds between checks for a loaded ad. Each check calls into Android, so not every frame.")]
        [SerializeField] private float checkInterval = 0.5f;
        [Tooltip("Leave empty to use the placeholder chime made in code.")]
        [SerializeField] private AudioClip rewardSound;

        private RewardedAdSettings settings;
        private AudioClip reward;
        private double offer;
        private bool ready;
        private float nextCheck;

        private void Awake()
        {
            reward = rewardSound != null ? rewardSound : ProceduralSounds.Get(ProceduralSoundKind.Buy);
            settings = Services.Config.Economy()?.RewardedAd;
            button.onClick.AddListener(Watch);
            button.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            generator.RateChanged += OnRateChanged;
            OnRateChanged(generator.DnaPerSecond);
        }

        private void OnDisable() => generator.RateChanged -= OnRateChanged;

        private void Update()
        {
            if (offer <= 0 || Time.unscaledTime < nextCheck) return;

            nextCheck = Time.unscaledTime + checkInterval;
            bool nowReady = Services.Ads?.IsRewardedReady == true;
            if (nowReady != ready) SetReady(nowReady);
        }

        private void OnRateChanged(double dnaPerSecond)
        {
            offer = settings != null ? settings.Reward(dnaPerSecond) : 0;
            button.gameObject.SetActive(offer > 0);
            SetReady(ready);
        }

        private void SetReady(bool value)
        {
            ready = value;
            button.interactable = value;
            label.text = value ? $"Watch ad\n+{NumberFormatter.Format(offer)} DNA" : "No ad ready";
        }

        private void Watch()
        {
            double promised = offer; // pay what the button said
            SetReady(false);
            Services.Ads?.ShowRewarded(() => GiveReward(promised));
        }

        private void GiveReward(double dna)
        {
            if (this == null) return; // the Level closed under the ad

            bank.Add(dna);
            saveSystem.Save(); // at once: the player paid for this with their time
            popups.Spawn($"+{NumberFormatter.Format(dna)} DNA", button.transform.position, null);
            Services.Sound?.Play(reward);
            Services.Haptics?.Pulse(HapticStrength.Medium);
        }
    }
}
