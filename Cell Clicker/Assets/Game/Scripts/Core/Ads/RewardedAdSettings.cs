using UnityEngine;

namespace CellClicker.Core
{
    /// <summary>What watching a rewarded ad pays: some minutes of the player's DNA/sec, so it stays worth it as they grow.</summary>
    [CreateAssetMenu(fileName = "Rewarded Ad", menuName = "Cell Clicker/Rewarded Ad Settings")]
    public class RewardedAdSettings : ScriptableObject
    {
        [Tooltip("The reward, in minutes of the player's current DNA/sec.")]
        [Min(0f)]
        [SerializeField] private float minutesOfDna = 5f;

        /// <summary>Zero without any DNA/sec: there is nothing to offer before the first Organism.</summary>
        public double Reward(double dnaPerSecond)
        {
            double reward = dnaPerSecond * minutesOfDna * 60;
            return double.IsFinite(reward) && reward > 0 ? reward : 0;
        }
    }
}
