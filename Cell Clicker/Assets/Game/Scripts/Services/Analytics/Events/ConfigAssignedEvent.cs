namespace CellClicker.Platform
{
    /// <summary>config_assigned: Remote Config was fetched; carries the Game Override group (assignmentId).</summary>
    public class ConfigAssignedEvent : Unity.Services.Analytics.Event
    {
        public ConfigAssignedEvent() : base("config_assigned") { }

        public string AssignmentId { set => SetParameter("assignment_id", value); }
        public float TapBasePower { set => SetParameter("tap_base_power", value); }
    }
}
