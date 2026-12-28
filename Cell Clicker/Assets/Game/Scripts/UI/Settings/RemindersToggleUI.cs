using CellClicker.Core;

namespace CellClicker.UI
{
    /// <summary>Turns the return reminder on (asking the phone for permission) or off.</summary>
    public class RemindersToggleUI : SettingToggleUI
    {
        protected override bool Value
        {
            get => Settings.RemindersOn;
            set
            {
                // Turning on waits for the permission dialog; Settings.Changed refreshes the button after it.
                if (value) _ = ReminderConsent.TurnOnAsync();
                else ReminderConsent.TurnOff();
            }
        }
    }
}
