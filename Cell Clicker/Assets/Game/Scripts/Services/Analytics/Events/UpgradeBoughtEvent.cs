namespace CellClicker.Platform
{
    /// <summary>upgrade_bought: an Upgrade level was bought.</summary>
    public class UpgradeBoughtEvent : Unity.Services.Analytics.Event
    {
        public UpgradeBoughtEvent() : base("upgrade_bought") { }

        public string UpgradeId { set => SetParameter("upgrade_id", value); }
        public int UpgradeLevel { set => SetParameter("upgrade_level", value); }
        public double Price { set => SetParameter("price", value); }
    }
}
