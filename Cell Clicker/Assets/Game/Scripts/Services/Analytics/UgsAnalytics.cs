using System;
using Unity.Services.Analytics;
using Unity.Services.Core;
using UnityEngine;
using UnityEngine.UnityConsent;

namespace CellClicker.Platform
{
    /// <summary>
    /// <see cref="IAnalyticsService"/> on UGS Analytics. Events go to the environment UGS was started in
    /// (development while testing) and must be defined and enabled in Event Manager, or they arrive as invalid.
    /// </summary>
    public class UgsAnalytics : IAnalyticsService
    {
        public void SetConsent(bool granted)
        {
            EndUserConsent.SetConsentState(new ConsentState
            {
                AnalyticsIntent = granted ? ConsentStatus.Granted : ConsentStatus.Denied
            });
        }

        public void PlayPressed(double dnaPerSecond) =>
            Record(new PlayPressedEvent { DnaPerSecond = dnaPerSecond });

        public void ShopOpened(string shop) =>
            Record(new ShopOpenedEvent { Shop = shop });

        public void TapPowerBought(int level, double price) =>
            Record(new TapPowerBoughtEvent { TapPowerLevel = level, Price = price });

        public void OrganismLevelledUp(string organismName, int level) =>
            Record(new OrganismLevelUpEvent { OrganismName = organismName, OrganismLevel = level });

        public void UpgradeBought(string upgradeId, int level, double price) =>
            Record(new UpgradeBoughtEvent { UpgradeId = upgradeId, UpgradeLevel = level, Price = price });

        public void OfflineEarningsCollected(double dna, int minutesAway) =>
            Record(new OfflineEarningsCollectedEvent { Dna = dna, MinutesAway = minutesAway });

        public void ConfigAssigned(string assignmentId, float tapBasePower) =>
            Record(new ConfigAssignedEvent { AssignmentId = assignmentId ?? "", TapBasePower = tapBasePower });

        // Offline or before UGS starts there is nothing to record into: skip quietly, the game never waits for analytics.
        private static void Record(Unity.Services.Analytics.Event e)
        {
            if (UnityServices.State != ServicesInitializationState.Initialized) return;

            try
            {
                AnalyticsService.Instance.RecordEvent(e);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"Cell Clicker: analytics event not recorded ({ex.Message})");
            }
        }
    }
}
