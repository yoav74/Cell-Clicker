using System;
using CellClicker.Platform;
using TMPro;
using UnityEngine;

namespace CellClicker.UI
{
    /// <summary>
    /// "Cloud save: synced 14:05:32" in Settings, or that progress is waiting to upload (offline). Opening
    /// Settings is also a sync checkpoint, so turning the network back on and opening Settings shows the sync.
    /// </summary>
    public class CloudSyncStatusUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text statusText;
        [Tooltip("Seconds between refreshes while Settings is open.")]
        [SerializeField] private float refreshInterval = 1f;
        [SerializeField] private Color syncedColor = new Color32(110, 235, 195, 255);
        [SerializeField] private Color waitingColor = new Color32(255, 196, 64, 255);

        private float nextRefresh;

        private void OnEnable()
        {
            _ = Services.Save?.SyncAsync();
            Refresh();
        }

        // Polled, not event-driven: a once-a-second string while a popup is open costs nothing.
        private void Update()
        {
            if (Time.unscaledTime >= nextRefresh) Refresh();
        }

        private void Refresh()
        {
            nextRefresh = Time.unscaledTime + refreshInterval;
            ISaveService save = Services.Save;
            if (save == null) return;

            DateTime? synced = save.LastSyncedUtc;
            bool waiting = save.HasUnsyncedChanges;
            string time = synced.HasValue ? synced.Value.ToLocalTime().ToString("HH:mm:ss") : null;

            if (!waiting) statusText.text = "Cloud save: synced " + (time ?? "");
            else if (time != null) statusText.text = $"Cloud save: synced {time}, new progress waiting to upload";
            else statusText.text = "Cloud save: waiting to upload (offline)";
            statusText.color = waiting ? waitingColor : syncedColor;
        }
    }
}
