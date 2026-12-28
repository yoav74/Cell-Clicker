using System;
using CellClicker.Core;
using CellClicker.Platform;
using UnityEngine;
using UnityEngine.UI;

namespace CellClicker.UI
{
    /// <summary>
    /// The game's own "Want a reminder?" question on Home, before Android's permission dialog. Shown when the
    /// player comes back from the Level with an Organism working for them, never at launch.
    /// </summary>
    public class ReminderPromptUI : MonoBehaviour
    {
        [SerializeField] private PopupPanel popup;
        [SerializeField] private Button yesButton;
        [Tooltip("Days before asking again after \"Not now\" (or closing the popup).")]
        [SerializeField] private float askAgainDays = 3f;

        private void Start()
        {
            yesButton.onClick.AddListener(Accept);
            if (!ScreenFlow.CameFromLevel || !ReminderConsent.ShouldAsk) return;
            if (!ProgressSummaryReader.TryRead(Services.Save, out ProgressSummaryData summary, out _) || summary.dnaPerSecond <= 0) return;

            // Counted as "Not now" until the player says yes: closing the popup or the game is an answer too.
            ReminderConsent.AskAgainIn(TimeSpan.FromDays(askAgainDays));
            popup.Open();
        }

        private void Accept()
        {
            popup.Close();
            Services.Haptics?.Pulse(HapticStrength.Light);
            _ = ReminderConsent.TurnOnAsync();
        }
    }
}
