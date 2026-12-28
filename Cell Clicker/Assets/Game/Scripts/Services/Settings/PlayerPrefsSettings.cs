using System;
using UnityEngine;

namespace CellClicker.Platform
{
    /// <summary>
    /// <see cref="ISettingsService"/> stored in PlayerPrefs: settings belong to the device, so they
    /// survive Delete Save and a future cloud-save restore. Only this class touches PlayerPrefs.
    /// </summary>
    public class PlayerPrefsSettings : ISettingsService
    {
        private const string SoundKey = "settings.soundOn";
        private const string HapticsKey = "settings.hapticsOn";
        private const string RemindersKey = "settings.remindersOn";
        private const string ReminderAskKey = "settings.reminderAskAfterUtc";
        private const string AccountKey = "account.username";

        private bool soundOn;
        private bool hapticsOn;
        private bool remindersOn;
        private string accountUsername;

        public event Action Changed;

        public PlayerPrefsSettings()
        {
            // New players get sound and haptics on; reminders only after they say yes.
            soundOn = Read(SoundKey, true);
            hapticsOn = Read(HapticsKey, true);
            remindersOn = Read(RemindersKey, false);
            accountUsername = PlayerPrefs.HasKey(AccountKey) ? PlayerPrefs.GetString(AccountKey) : null;
        }

        public bool SoundOn
        {
            get => soundOn;
            set => Write(ref soundOn, value, SoundKey);
        }

        public bool HapticsOn
        {
            get => hapticsOn;
            set => Write(ref hapticsOn, value, HapticsKey);
        }

        public bool RemindersOn
        {
            get => remindersOn;
            set => Write(ref remindersOn, value, RemindersKey);
        }

        // PlayerPrefs has no long, so the ticks are kept as text.
        public DateTime ReminderAskAfterUtc
        {
            get => long.TryParse(PlayerPrefs.GetString(ReminderAskKey), out long ticks) ? new DateTime(ticks, DateTimeKind.Utc) : DateTime.MinValue;
            set
            {
                PlayerPrefs.SetString(ReminderAskKey, value.Ticks.ToString());
                PlayerPrefs.Save();
            }
        }

        public string AccountUsername
        {
            get => accountUsername;
            set
            {
                if (accountUsername == value) return;

                accountUsername = value;
                if (value == null) PlayerPrefs.DeleteKey(AccountKey);
                else PlayerPrefs.SetString(AccountKey, value);
                PlayerPrefs.Save();
                Changed?.Invoke();
            }
        }

        private static bool Read(string key, bool defaultValue) => PlayerPrefs.GetInt(key, defaultValue ? 1 : 0) == 1;

        private void Write(ref bool field, bool value, string key)
        {
            if (field == value) return;

            field = value;
            PlayerPrefs.SetInt(key, value ? 1 : 0);
            PlayerPrefs.Save(); // write now: the phone may close us any time
            Changed?.Invoke();
        }
    }
}
