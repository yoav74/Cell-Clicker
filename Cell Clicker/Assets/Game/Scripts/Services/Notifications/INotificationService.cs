using System;
using System.Threading.Tasks;

namespace CellClicker.Platform
{
    /// <summary>
    /// Local notifications: the phone keeps and shows them, even after the game is killed. No server.
    /// What to say and when is the game's decision (see ReturnReminder); this only talks to the phone.
    /// </summary>
    public interface INotificationService
    {
        /// <summary>
        /// Shows the phone's permission dialog, or opens the phone's notification settings if it can't be shown
        /// any more. Only call it after the player said yes to the game's own question.
        /// </summary>
        /// <returns>True if notifications are allowed.</returns>
        Task<bool> RequestPermissionAsync();

        /// <param name="localTime">When to show it, in the phone's local time.</param>
        void Schedule(string title, string text, DateTime localTime);

        /// <summary>Removes every notification of the game: the ones still waiting and the ones on screen.</summary>
        void CancelAll();
    }
}
