using System;
using System.Threading.Tasks;
using CellClicker.Platform;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CellClicker.UI
{
    /// <summary>
    /// Shared by the account forms (Settings, Register): a status line, click feedback, and running one
    /// server call at a time with the buttons locked so a double tap can't send it twice.
    /// </summary>
    public abstract class AccountFormUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text statusText;

        [Header("Look")]
        [SerializeField] private Color okColor = new Color32(110, 235, 195, 255);
        [SerializeField] private Color errorColor = new Color32(255, 120, 110, 255);
        [Tooltip("Leave empty to use the placeholder click made in code.")]
        [SerializeField] private AudioClip clickSound;

        private AudioClip click;
        private bool busy;

        protected static IAuthService Auth => Services.Auth;

        /// <summary>Every button that starts a server call; locked while one runs.</summary>
        protected abstract Button[] ActionButtons { get; }

        protected virtual void Awake() => click = clickSound != null ? clickSound : ProceduralSounds.Get(ProceduralSoundKind.Click);

        /// <summary>Runs <paramref name="action"/> (null = success, else a message), then shows the result.</summary>
        protected async Task<bool> RunAsync(Func<Task<string>> action, string success)
        {
            if (busy || Auth == null) return false;

            Services.Sound?.Play(click);
            Services.Haptics?.Pulse(HapticStrength.Light);
            SetBusy(true);
            ShowStatus("Connecting...");

            string error = await action();

            if (this == null) return error == null; // the screen closed while waiting
            SetBusy(false);
            if (error == null) ShowStatus(success);
            else ShowError(error);
            return error == null;
        }

        protected void ShowStatus(string message) => SetStatus(message, okColor);

        protected void ShowError(string message) => SetStatus(message, errorColor);

        private void SetStatus(string message, Color color)
        {
            statusText.text = message;
            statusText.color = color;
        }

        private void SetBusy(bool value)
        {
            busy = value;
            foreach (Button button in ActionButtons) button.interactable = !value;
        }
    }
}
