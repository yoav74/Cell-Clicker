using System;

namespace CellClicker.Platform
{
    /// <summary>The player's on/off preferences. Changes are kept right away and survive closing the app.</summary>
    public interface ISettingsService
    {
        bool SoundOn { get; set; }
        bool HapticsOn { get; set; }

        /// <summary>The return reminder. Off until the player says yes and allows notifications.</summary>
        bool RemindersOn { get; set; }

        /// <summary>The game doesn't show its "Want a reminder?" question before this time.</summary>
        DateTime ReminderAskAfterUtc { get; set; }

        /// <summary>
        /// The account last signed in on this phone (never the password), or null for a guest. Lets the game
        /// show who is logged in while offline, before the server can say.
        /// </summary>
        string AccountUsername { get; set; }

        /// <summary>Fired after any setting changes, so toggles and services can update.</summary>
        event Action Changed;
    }
}
