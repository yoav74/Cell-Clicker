using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Services.CloudSave;
using Unity.Services.CloudSave.Models;
using UnityEngine;

namespace CellClicker.Platform
{
    /// <summary>
    /// <see cref="ISaveService"/> with a copy in UGS Cloud Save. Local first: every save goes to the phone's
    /// file at once, and the whole file goes to the cloud (one key) only at checkpoints, because each upload
    /// is a network request and a paid write. The first sync for a player downloads their cloud save and
    /// keeps whichever save the <see cref="ISaveConflictRule"/> picks.
    /// </summary>
    public class CloudSave : ISaveService
    {
        public const string CloudKey = "progress";

        private readonly JsonFileSave local;
        private readonly IAuthService auth;
        private readonly ISaveConflictRule rule;
        private readonly float pushInterval;

        private string mergedPlayerId;  // the player whose cloud save is already merged into the local one
        private bool dirty;             // the local save has changes the cloud doesn't have yet
        private int version;            // counts local writes, so a write during an upload keeps the save dirty
        private float nextPushTime;
        private Task syncing;

        public event Action Replaced;

        /// <param name="pushInterval">Seconds between uploads while playing; pause and leaving the Level upload at once.</param>
        public CloudSave(JsonFileSave local, IAuthService auth, ISaveConflictRule rule, float pushInterval)
        {
            this.local = local;
            this.auth = auth;
            this.rule = rule;
            this.pushInterval = pushInterval;
        }

        public DateTime? LastSavedUtc => local.LastSavedUtc;

        public DateTime? LastSyncedUtc { get; private set; }

        public bool HasUnsyncedChanges => dirty || mergedPlayerId == null || mergedPlayerId != auth.PlayerId;

        public string Load(string key) => local.Load(key);

        public void Store(string key, string json) => local.Store(key, json);

        public bool Flush()
        {
            bool written = local.Flush();
            dirty = true;
            version++;
            if (Time.realtimeSinceStartup >= nextPushTime) _ = SyncAsync();
            return written;
        }

        // The empty save is uploaded too: a cloud copy left behind would come back at the next sync.
        public void DeleteAll()
        {
            local.DeleteAll();
            dirty = true;
            version++;
            _ = SyncAsync();
        }

        // One sync at a time; a checkpoint during a sync is covered by the next one (the save stays dirty).
        public Task SyncAsync()
        {
            if (syncing == null || syncing.IsCompleted) syncing = SyncNowAsync();
            return syncing;
        }

        private async Task SyncNowAsync()
        {
            nextPushTime = Time.realtimeSinceStartup + pushInterval;
            try
            {
                // Offline (or sign-in failed): keep playing on the local save, stay dirty, retry next checkpoint.
                if (!await auth.EnsureSignedInAsync()) return;

                string player = auth.PlayerId;
                if (mergedPlayerId != player) await PullAsync(player);
                if (dirty && mergedPlayerId == player) await PushAsync();
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Cell Clicker: cloud sync failed, will retry at the next checkpoint ({e.Message})");
            }
        }

        private async Task PullAsync(string player)
        {
            var keys = new HashSet<string> { CloudKey };
            Dictionary<string, Item> items = await CloudSaveService.Instance.Data.Player.LoadAsync(keys);
            if (auth.PlayerId != player) return; // switched account during the download: the next sync merges that one

            SaveFile phone = local.Snapshot();
            SaveFile cloud = items.TryGetValue(CloudKey, out Item item) ? item.Value.GetAs<SaveFile>() : null;
            mergedPlayerId = player;

            if (cloud == null)
            {
                dirty = true; // a new player in the cloud: upload what the phone has
                Debug.Log($"Cell Clicker: no cloud save for {player} yet, uploading the phone's");
            }
            else if (rule.KeepCloud(phone, cloud))
            {
                local.Replace(cloud);
                dirty = false;
                LastSyncedUtc = DateTime.UtcNow;
                Debug.Log($"Cell Clicker: loaded the cloud save of {player}");
                Replaced?.Invoke();
            }
            else
            {
                dirty = cloud.savedAtUtcTicks != phone.savedAtUtcTicks;
                if (!dirty) LastSyncedUtc = DateTime.UtcNow;
                Debug.Log($"Cell Clicker: kept the phone's save for {player}" + (dirty ? ", uploading it" : ", already in the cloud"));
            }
        }

        private async Task PushAsync()
        {
            int sending = version;
            var data = new Dictionary<string, object> { { CloudKey, local.Snapshot() } };
            await CloudSaveService.Instance.Data.Player.SaveAsync(data);

            if (version == sending) dirty = false;
            LastSyncedUtc = DateTime.UtcNow;
            Debug.Log($"Cell Clicker: save uploaded to the cloud for {auth.PlayerId}");
        }
    }
}
