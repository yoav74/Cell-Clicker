#if UNITY_ANDROID
using System;
using System.Threading.Tasks;
using Unity.Notifications.Android;
using UnityEngine;

namespace CellClicker.Platform
{
    /// <summary>
    /// <see cref="INotificationService"/> on Unity's Mobile Notifications package, with one "Reminders" channel
    /// (Android shows nothing without a channel, and the player can mute it on its own).
    /// </summary>
    public class AndroidNotifications : INotificationService
    {
        /// <summary>Id of the small icon in Project Settings > Mobile Notifications (Create Notification Icon sets it).</summary>
        public const string SmallIconId = "reminder_icon";

        private const string ChannelId = "reminders"; // never rename after release: players' channel settings belong to it

        public AndroidNotifications()
        {
            AndroidNotificationCenter.RegisterNotificationChannel(new AndroidNotificationChannel(
                ChannelId, "Reminders", "When your Offline Earnings are full", Importance.Default));
        }

        public async Task<bool> RequestPermissionAsync()
        {
            // After two "Don't allow" Android stays silent, and only the phone's settings can turn notifications on.
            PermissionStatus before = AndroidNotificationCenter.UserPermissionToPost;
            bool canShowDialog = before == PermissionStatus.NotRequested || AndroidNotificationCenter.ShouldShowPermissionToPostRationale;
            if (before != PermissionStatus.Allowed && !canShowDialog)
            {
                AndroidNotificationCenter.OpenNotificationSettings();
                return false;
            }

            var request = new PermissionRequest();
            while (request.Status == PermissionStatus.RequestPending) await Awaitable.NextFrameAsync();
            return request.Status == PermissionStatus.Allowed;
        }

        public void Schedule(string title, string text, DateTime localTime)
        {
            var notification = new AndroidNotification(title, text, localTime)
            {
                SmallIcon = SmallIconId,
                ShouldAutoCancel = true, // tapping it opens the game and removes it
            };
            AndroidNotificationCenter.SendNotification(notification, ChannelId);
        }

        public void CancelAll() => AndroidNotificationCenter.CancelAllNotifications();
    }
}
#endif
