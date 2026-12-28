using System;
using System.Threading.Tasks;
using CellClicker.Hive;
using CellClicker.Platform;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CellClicker.Core
{
    /// <summary>
    /// The only script in the Bootstrap scene (first in the Scene List). Applies app settings, creates
    /// every service in order, goes online (sign-in, Remote Config, Cloud Save), then opens Home.
    /// Nothing else in the game creates services.
    /// </summary>
    public class Bootstrap : MonoBehaviour
    {
        [Tooltip("Android defaults to 30 FPS. 60 makes tapping feel much smoother.")]
        [SerializeField] private int targetFrameRate = 60;
        [Tooltip("The first screen, opened once every service is ready.")]
        [SerializeField] private string firstScene = "Home";
        [Tooltip("Every economy number. Services are plain classes with no Inspector, so Bootstrap holds the asset and hands it over.")]
        [SerializeField] private EconomyConfig economy;

        [Header("Backend (Unity Gaming Services)")]
        [Tooltip("UGS environment, exactly as on the Dashboard. Test builds use development; only a store build uses production.")]
        [SerializeField] private string environment = "development";
        [Tooltip("Seconds to wait for sign-in, Remote Config and Cloud Save before playing offline. The network never stops the player.")]
        [SerializeField] private float onlineTimeout = 5f;
        [Tooltip("Seconds between cloud uploads while playing. Pausing the app and leaving the Level upload at once.")]
        [SerializeField] private float cloudPushInterval = 60f;

        private bool firstSceneOpened;

        private void Awake()
        {
            Application.targetFrameRate = targetFrameRate;

            // Order matters: Sound, Haptics and Auth read the Settings, and the Save needs Auth to reach the cloud.
            Services.Settings = new PlayerPrefsSettings();
            Services.Auth = new UgsAuth(environment, Services.Settings);
            Services.Save = new CloudSave(new JsonFileSave(), Services.Auth, new MostProgressRule(), cloudPushInterval);
            Services.Config = new ScriptableObjectConfigService(economy);
            Services.Sound = new AudioSourceSound(Services.Settings);
            Services.Haptics = new AndroidHaptics(Services.Settings);
#if UNITY_ANDROID && !UNITY_EDITOR
            Services.Notifications = new AndroidNotifications();
#else
            Services.Notifications = new LogNotifications();
#endif
            Services.Analytics = new UgsAnalytics();
            Services.Ads = CreateAds();
            Services.Ads.Initialize();

            DontDestroyOnLoad(new GameObject("Return Reminder", typeof(ReturnReminder)));
        }

        // Ads services are components (they need Update), on their own object that outlives this scene.
        private static IAdsService CreateAds()
        {
            var ads = new GameObject("Ads");
            DontDestroyOnLoad(ads);
#if UNITY_ANDROID && !UNITY_EDITOR
            return ads.AddComponent<AdMobAdsService>();
#else
            return ads.AddComponent<DummyAdsService>();
#endif
        }

        // Offline is normal: give the network a few seconds, then play with the local save and the built-in values.
        // If it answers later, the Save merges the cloud copy then (and raises Replaced).
        private async void Start()
        {
            await Task.WhenAny(GoOnlineAsync(), Task.Delay(TimeSpan.FromSeconds(onlineTimeout)));
            firstSceneOpened = true;
            SceneManager.LoadScene(firstScene);
        }

        // Order matters: consent before the first event, and Remote Config and Cloud Save need a signed-in player.
        private async Task GoOnlineAsync()
        {
            if (!await Services.Auth.EnsureSignedInAsync()) return;

            // Granted for every player while testing in development; a "Share analytics" toggle in Settings comes later.
            Services.Analytics.SetConsent(true);

            var remote = new UgsRemoteConfig();
            // Read once, before any screen: values must not change under a running game.
            if (await remote.FetchAsync())
            {
                if (!firstSceneOpened && economy != null)
                {
                    Services.Config = new ScriptableObjectConfigService(economy.WithRemoteValues(remote));
                }
                ReportConfigAssigned(remote);
            }

            await Services.Save.SyncAsync();
        }

        // Tells Analytics which Game Override group this player is in, so every event can be split by group.
        // Sends the value this session really plays with: a late fetch doesn't change the running game.
        private void ReportConfigAssigned(IRemoteConfigService remote)
        {
            TapPowerDefinition tapPower = Services.Config.Economy()?.TapPower;
            float tapBasePower = tapPower != null ? (float)tapPower.TapPowerAt(0) : 0f;
            Services.Analytics.ConfigAssigned(remote.AssignmentId, tapBasePower);
        }
    }
}
