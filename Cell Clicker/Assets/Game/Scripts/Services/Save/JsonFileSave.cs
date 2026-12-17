using System;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

namespace CellClicker.Platform
{
    /// <summary>
    /// <see cref="ISaveService"/> backed by <c>save.json</c> in <see cref="Application.persistentDataPath"/>.
    /// Reads the file once when created and keeps it in memory, so every scene sees the same, latest data.
    /// </summary>
    public class JsonFileSave : ISaveService
    {
        public const string FileName = "save.json";

        private readonly SaveFileStore store;
        private SaveFile file;

        public static string DefaultPath => Path.Combine(Application.persistentDataPath, FileName);

        public DateTime? LastSavedUtc { get; private set; }

        // A local file is never replaced from outside and has nothing to sync.
        public event Action Replaced { add { } remove { } }

        public Task SyncAsync() => Task.CompletedTask;

        public bool HasUnsyncedChanges => false;

        public DateTime? LastSyncedUtc => null;

        public JsonFileSave() : this(DefaultPath) { }

        public JsonFileSave(string path)
        {
            store = new SaveFileStore(path);
            file = store.TryLoad(out SaveFile saved) ? saved : new SaveFile();
            if (TryGetUtc(file.savedAtUtcTicks, out DateTime savedAt)) LastSavedUtc = savedAt;
        }

        public string Load(string key) => file.Find(key);

        public void Store(string key, string json) => file.Set(key, json);

        public bool Flush()
        {
            DateTime now = DateTime.UtcNow;
            file.version = SaveFile.CurrentVersion;
            file.savedAtUtcTicks = now.Ticks;

            try
            {
                store.Write(file);
                LastSavedUtc = now;
                return true;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Debug.LogWarning($"Cell Clicker: could not save: {e.Message}");
                return false;
            }
        }

        /// <summary>A deep copy of the save as it is now, safe to send while the game keeps changing the original.</summary>
        internal SaveFile Snapshot() => JsonUtility.FromJson<SaveFile>(JsonUtility.ToJson(file));

        /// <summary>Takes <paramref name="replacement"/> (a save from the cloud) as the save, and writes it to the file.</summary>
        internal void Replace(SaveFile replacement)
        {
            file = replacement;
            LastSavedUtc = TryGetUtc(file.savedAtUtcTicks, out DateTime savedAt) ? savedAt : null;

            try
            {
                store.Write(file);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Debug.LogWarning($"Cell Clicker: could not write the cloud save to the phone: {e.Message}");
            }
        }

        public void DeleteAll()
        {
            store.DeleteAll();
            file = new SaveFile();
            LastSavedUtc = null;
        }

        /// <summary>False if the saved ticks are missing or out of range (broken file).</summary>
        private static bool TryGetUtc(long ticks, out DateTime utc)
        {
            bool valid = ticks > DateTime.MinValue.Ticks && ticks <= DateTime.MaxValue.Ticks;
            utc = valid ? new DateTime(ticks, DateTimeKind.Utc) : default;
            return valid;
        }
    }
}
