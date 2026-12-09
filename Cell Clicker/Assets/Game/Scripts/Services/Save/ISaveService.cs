using System;
using System.Threading.Tasks;

namespace CellClicker.Platform
{
    /// <summary>
    /// Where the game keeps progress between sessions. Systems store their own JSON under their own key;
    /// the service decides where it lives (a local file, plus a copy in the cloud).
    /// </summary>
    public interface ISaveService
    {
        /// <summary>When the save was last written to storage, or null for a new player. For Offline Earnings.</summary>
        DateTime? LastSavedUtc { get; }

        /// <summary>The JSON stored under <paramref name="key"/>, or null if there is none.</summary>
        string Load(string key);

        /// <summary>Keeps the JSON in memory; call <see cref="Flush"/> to write it to storage.</summary>
        void Store(string key, string json);

        /// <summary>Writes everything stored so far. False if writing failed; the game keeps playing and tries again later.</summary>
        bool Flush();

        /// <summary>
        /// Fires when a newer save from the cloud replaced the one in memory (e.g. after signing in to an
        /// account). Anything showing or holding progress must reload it, and must not save its old state over it.
        /// </summary>
        event Action Replaced;

        /// <summary>
        /// Checkpoint: brings the save and the cloud copy in line (if there is a cloud). Never throws and never
        /// blocks the game; when offline it does nothing and the next checkpoint tries again.
        /// </summary>
        Task SyncAsync();

        /// <summary>True while the cloud doesn't have the latest save yet (offline, or not uploaded so far).</summary>
        bool HasUnsyncedChanges { get; }

        /// <summary>When the cloud last confirmed it has this save (upload or download), or null if not yet this session.</summary>
        DateTime? LastSyncedUtc { get; }

        /// <summary>Erases all progress, in memory and in storage (including the cloud copy, at the next sync).</summary>
        void DeleteAll();
    }
}
