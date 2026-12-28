using System;

namespace CellClicker.Core
{
    /// <summary>Keeps reminders inside awake hours: never between 22:00 and 09:00.</summary>
    public static class ReminderTime
    {
        private const int FirstHour = 9;
        private const int LastHour = 21; // Android may deliver up to an hour late, so 22:00 needs an hour of margin

        /// <summary>The same time if it will arrive in awake hours, otherwise the next 09:00.</summary>
        public static DateTime InAwakeHours(DateTime local)
        {
            if (local.Hour < FirstHour) return local.Date.AddHours(FirstHour);
            if (local.Hour >= LastHour) return local.Date.AddDays(1).AddHours(FirstHour);
            return local;
        }
    }
}
