using System;
using System.Threading.Tasks;
using CellClicker.Platform;

namespace CellClicker.Core
{
    /// <summary>
    /// The player's answer to "Want a reminder?". The question comes back only after a "Not now"; once the player
    /// said yes or used the Settings toggle, they know where it is and are never asked again.
    /// </summary>
    public static class ReminderConsent
    {
        public static bool ShouldAsk =>
            Services.Settings != null && !Services.Settings.RemindersOn && DateTime.UtcNow >= Services.Settings.ReminderAskAfterUtc;

        public static void AskAgainIn(TimeSpan delay) => Services.Settings.ReminderAskAfterUtc = DateTime.UtcNow + delay;

        /// <summary>Asks the phone for permission; reminders are on only if the player allows them there too.</summary>
        public static async Task TurnOnAsync()
        {
            NeverAskAgain();
            Services.Settings.RemindersOn = await Services.Notifications.RequestPermissionAsync();
        }

        public static void TurnOff()
        {
            NeverAskAgain();
            Services.Settings.RemindersOn = false;
        }

        private static void NeverAskAgain() => Services.Settings.ReminderAskAfterUtc = DateTime.MaxValue;
    }
}
