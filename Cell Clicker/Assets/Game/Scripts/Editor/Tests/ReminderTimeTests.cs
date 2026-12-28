using System;
using CellClicker.Core;
using NUnit.Framework;

namespace CellClicker.Tests
{
    /// <summary>The reminder must never wake anyone up: from 21:00 (Android can be an hour late) it moves to the next 09:00.</summary>
    public class ReminderTimeTests
    {
        [TestCase("2026-12-28 09:00", "2026-12-28 09:00")]
        [TestCase("2026-12-28 18:30", "2026-12-28 18:30")]
        [TestCase("2026-12-28 20:59", "2026-12-28 20:59")]
        [TestCase("2026-12-28 21:00", "2026-12-29 09:00")]
        [TestCase("2026-12-31 23:30", "2027-01-01 09:00")]
        [TestCase("2026-12-28 00:00", "2026-12-28 09:00")]
        [TestCase("2026-12-28 08:59", "2026-12-28 09:00")]
        public void StaysInAwakeHours(string wanted, string expected) =>
            Assert.AreEqual(DateTime.Parse(expected), ReminderTime.InAwakeHours(DateTime.Parse(wanted)));
    }
}
