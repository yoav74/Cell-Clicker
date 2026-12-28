using System;
using CellClicker.Platform;
using UnityEngine;

namespace CellClicker.Core
{
    /// <summary>
    /// The return reminder: when the player leaves, schedules one notification for the moment their Offline
    /// Earnings are full, and cancels it when they come back. Created by Bootstrap and kept across scenes,
    /// because the player can leave from any screen.
    /// </summary>
    public class ReturnReminder : MonoBehaviour
    {
        private const string Title = "Your Offline Earnings are full";

        // The game was killed and opened again: the old reminder isn't true any more.
        private void Start() => Services.Notifications.CancelAll();

        // Pause is the last message Android promises before it may kill the game.
        private void OnApplicationPause(bool paused)
        {
            Services.Notifications.CancelAll(); // also before scheduling, so reminders never pile up
            if (paused) ScheduleReminder();
        }

        private static void ScheduleReminder()
        {
            if (!Services.Settings.RemindersOn) return;

            OfflineEarningsSettings offline = Services.Config.Economy()?.OfflineEarnings;
            if (offline == null || !ProgressSummaryReader.TryRead(Services.Save, out ProgressSummaryData summary, out _)) return;

            double full = offline.Calculate(summary.dnaPerSecond, offline.MaxAway);
            if (full <= 0) return; // no Organisms yet: nothing true to say

            Services.Notifications.Schedule(Title, "+" + NumberFormatter.Format(full) + " DNA is waiting in your Hive",
                ReminderTime.InAwakeHours(DateTime.Now + offline.MaxAway));
        }
    }
}
