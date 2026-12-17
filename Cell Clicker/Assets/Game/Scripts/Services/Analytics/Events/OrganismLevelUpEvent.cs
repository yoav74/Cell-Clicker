namespace CellClicker.Platform
{
    /// <summary>organism_level_up: an Organism was recruited (level 1) or levelled up.</summary>
    public class OrganismLevelUpEvent : Unity.Services.Analytics.Event
    {
        public OrganismLevelUpEvent() : base("organism_level_up") { }

        // Names exactly as defined in Event Manager (case matters).
        public string OrganismName { set => SetParameter("Organism_name", value); }
        public int OrganismLevel { set => SetParameter("Organism_level", value); }
    }
}
