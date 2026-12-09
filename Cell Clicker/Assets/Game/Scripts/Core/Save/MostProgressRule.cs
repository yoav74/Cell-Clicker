using System;
using CellClicker.Platform;
using UnityEngine;

namespace CellClicker.Core
{
    /// <summary>
    /// The save conflict rule (DECISIONS.md): keep the save with the most progress, measured as DNA/sec,
    /// which only grows as Organisms and Upgrades are bought. On a tie the newer save wins.
    /// </summary>
    public class MostProgressRule : ISaveConflictRule
    {
        public bool KeepCloud(SaveFile local, SaveFile cloud)
        {
            double localRate = DnaPerSecond(local);
            double cloudRate = DnaPerSecond(cloud);
            if (localRate != cloudRate) return cloudRate > localRate;
            return cloud.savedAtUtcTicks > local.savedAtUtcTicks;
        }

        // -1 for a save without a summary (a new player), so any real save beats it.
        private static double DnaPerSecond(SaveFile save)
        {
            string json = save?.Find(ProgressSummary.Key);
            if (json == null) return -1;

            try
            {
                ProgressSummaryData summary = JsonUtility.FromJson<ProgressSummaryData>(json);
                return summary != null && double.IsFinite(summary.dnaPerSecond) ? summary.dnaPerSecond : -1;
            }
            catch (ArgumentException)
            {
                return -1;
            }
        }
    }
}
