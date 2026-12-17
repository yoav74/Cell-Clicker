namespace CellClicker.Platform
{
    /// <summary>offline_earnings_collected: DNA paid for the time the app was closed.</summary>
    public class OfflineEarningsCollectedEvent : Unity.Services.Analytics.Event
    {
        public OfflineEarningsCollectedEvent() : base("offline_earnings_collected") { }

        public double Dna { set => SetParameter("dna", value); }
        public int MinutesAway { set => SetParameter("minutes_away", value); }
    }
}
