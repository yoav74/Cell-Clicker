namespace CellClicker.Platform
{
    /// <summary>play_pressed: the player pressed Play on the Home screen.</summary>
    public class PlayPressedEvent : Unity.Services.Analytics.Event
    {
        public PlayPressedEvent() : base("play_pressed") { }

        public double DnaPerSecond { set => SetParameter("dna_per_sec", value); }
    }
}
