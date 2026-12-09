using System;
using System.Threading.Tasks;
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
        }

        // Offline is normal: give the network a few seconds, then play with the local save and the built-in values.
        // If it answers later, the Save merges the cloud copy then (and raises Replaced).
        private async void Start()
        {
            await Task.WhenAny(GoOnlineAsync(), Task.Delay(TimeSpan.FromSeconds(onlineTimeout)));
            firstSceneOpened = true;
            SceneManager.LoadScene(firstScene);
        }

        // Order matters: Remote Config and Cloud Save need a signed-in player.
        private async Task GoOnlineAsync()
        {
            if (!await Services.Auth.EnsureSignedInAsync()) return;

            var remote = new UgsRemoteConfig();
            // Read once, before any screen: values must not change under a running game.
            if (await remote.FetchAsync() && !firstSceneOpened && economy != null)
            {
                Services.Config = new ScriptableObjectConfigService(economy.WithRemoteValues(remote));
            }

            await Services.Save.SyncAsync();
        }
    }
}
