namespace CellClicker.Platform
{
    /// <summary>
    /// The one door to analytics: screens and systems call these methods and never the SDK, so event names
    /// and parameters live in one place (see EVENTS.md) and the backend can be swapped in Bootstrap.
    /// </summary>
    public interface IAnalyticsService
    {
        /// <summary>Nothing leaves the phone until consent is granted; denying stops collection at once.</summary>
        void SetConsent(bool granted);

        /// <summary>The player pressed Play on the Home screen.</summary>
        void PlayPressed(double dnaPerSecond);

        /// <summary>A shop popup opened ("organisms" or "upgrades").</summary>
        void ShopOpened(string shop);

        void TapPowerBought(int level, double price);

        /// <summary><paramref name="level"/> is the level after buying: 1 means the Organism was just recruited.</summary>
        void OrganismLevelledUp(string organismName, int level);

        void UpgradeBought(string upgradeId, int level, double price);

        void OfflineEarningsCollected(double dna, int minutesAway);

        /// <summary>Which Game Override (if any) this player got, and the value it set.</summary>
        void ConfigAssigned(string assignmentId, float tapBasePower);
    }
}
