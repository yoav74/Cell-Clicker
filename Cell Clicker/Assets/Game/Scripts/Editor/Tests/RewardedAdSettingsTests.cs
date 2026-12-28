using CellClicker.Core;
using NUnit.Framework;
using UnityEngine;

namespace CellClicker.Tests
{
    /// <summary>The ad pays 5 minutes of DNA/sec, and never a broken amount that could poison the bank.</summary>
    public class RewardedAdSettingsTests
    {
        [TestCase(10, 3000)]
        [TestCase(0.5, 150)]
        [TestCase(0, 0)]
        [TestCase(-1, 0)]
        [TestCase(double.NaN, 0)]
        [TestCase(double.MaxValue, 0)]
        public void PaysFiveMinutes(double dnaPerSecond, double expected)
        {
            var settings = ScriptableObject.CreateInstance<RewardedAdSettings>();
            Assert.AreEqual(expected, settings.Reward(dnaPerSecond));
            Object.DestroyImmediate(settings);
        }
    }
}
