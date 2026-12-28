using System;
using System.Threading.Tasks;
using UnityEngine;

namespace CellClicker.Platform
{
    /// <summary><see cref="INotificationService"/> for the Editor, which has no notifications: says in the Console what the phone would do.</summary>
    public class LogNotifications : INotificationService
    {
        public Task<bool> RequestPermissionAsync()
        {
            Debug.Log("Notifications: permission dialog (allowed in the Editor)");
            return Task.FromResult(true);
        }

        public void Schedule(string title, string text, DateTime localTime) =>
            Debug.Log($"Notifications: \"{title}\" / \"{text}\" at {localTime:g}");

        public void CancelAll() => Debug.Log("Notifications: all cancelled");
    }
}
