using CellClicker.Platform;
using UnityEngine;
using UnityEngine.UI;

namespace CellClicker.UI
{
    /// <summary>
    /// Pauses the Level when the app goes to the background, so the player comes back to a "Paused" screen and
    /// continues when they are ready. The Level runs on game time (Time.deltaTime), so timeScale 0 stops all of it.
    /// Pulling down the notification shade doesn't pause: the game is still on screen. A rewarded ad doesn't either:
    /// Android pauses the game under it, but the player never left.
    /// </summary>
    public class PauseScreenUI : MonoBehaviour
    {
        [Tooltip("Covers the whole Level and blocks taps. Inactive while playing.")]
        [SerializeField] private GameObject screen;
        [SerializeField] private Button resumeButton;
        [Tooltip("Leave empty to use the placeholder click made in code.")]
        [SerializeField] private AudioClip clickSound;

        private AudioClip click;

        private void Awake()
        {
            click = clickSound != null ? clickSound : ProceduralSounds.Get(ProceduralSoundKind.Click);
            resumeButton.onClick.AddListener(Resume);
        }

        // On the way out, not on return: the screen is already there in the first frame the player sees.
        private void OnApplicationPause(bool paused)
        {
            if (paused && Services.Ads?.IsShowing != true) SetPaused(true);
        }

        // timeScale is global: never leave the next scene frozen.
        private void OnDestroy() => Time.timeScale = 1f;

        private void Resume()
        {
            SetPaused(false);
            Services.Sound?.Play(click);
            Services.Haptics?.Pulse(HapticStrength.Light);
        }

        private void SetPaused(bool paused)
        {
            Time.timeScale = paused ? 0f : 1f;
            screen.SetActive(paused);
        }
    }
}
