namespace CellClicker.Platform
{
    /// <summary>tap_power_bought: a Tap Power level was bought.</summary>
    public class TapPowerBoughtEvent : Unity.Services.Analytics.Event
    {
        public TapPowerBoughtEvent() : base("tap_power_bought") { }

        public int TapPowerLevel { set => SetParameter("tap_power_level", value); }
        public double Price { set => SetParameter("price", value); }
    }
}
