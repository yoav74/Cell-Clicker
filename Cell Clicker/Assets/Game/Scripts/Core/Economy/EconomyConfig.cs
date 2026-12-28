using System;
using CellClicker.Hive;
using CellClicker.Organisms;
using CellClicker.Platform;
using UnityEngine;

namespace CellClicker.Core
{
    /// <summary>
    /// The economy in one place, read through <c>Services.Config</c>: points at the Tap Power, Organism,
    /// Upgrade, Offline Earnings and Rewarded Ad assets, so a designer finds all the tuning from here. Some values can be
    /// overridden by Remote Config (<see cref="WithRemoteValues"/>). Values match the economy sheet (linked in the README).
    /// </summary>
    [CreateAssetMenu(fileName = "Economy Config", menuName = "Cell Clicker/Economy Config")]
    public class EconomyConfig : ScriptableObject
    {
        [Header("Sources and per-session sinks")]
        [SerializeField] private TapPowerDefinition tapPower;
        [Tooltip("In unlock order: each Organism is revealed once the one before it is recruited.")]
        [SerializeField] private OrganismDefinition[] organisms = Array.Empty<OrganismDefinition>();
        [SerializeField] private OfflineEarningsSettings offlineEarnings;
        [SerializeField] private RewardedAdSettings rewardedAd;

        [Header("Upgrades, the big sink")]
        [Tooltip("In shop order. Each is an asset (Create > Cell Clicker > Upgrades).")]
        [SerializeField] private UpgradeDefinition[] upgrades = Array.Empty<UpgradeDefinition>();

        public TapPowerDefinition TapPower => tapPower;
        public OrganismDefinition[] Organisms => organisms;
        public OfflineEarningsSettings OfflineEarnings => offlineEarnings;
        public RewardedAdSettings RewardedAd => rewardedAd;
        public UpgradeDefinition[] Upgrades => upgrades;

        /// <summary>
        /// A runtime copy with Remote Config values on top. Copies instead of changing the assets, because
        /// assets changed in Play mode stay changed in the Editor, and the assets are the offline defaults.
        /// </summary>
        public EconomyConfig WithRemoteValues(IRemoteConfigService remote)
        {
            EconomyConfig copy = Instantiate(this);
            if (tapPower != null) copy.tapPower = tapPower.WithRemoteValues(remote);
            if (offlineEarnings != null) copy.offlineEarnings = offlineEarnings.WithRemoteValues(remote);
            return copy;
        }
    }
}
