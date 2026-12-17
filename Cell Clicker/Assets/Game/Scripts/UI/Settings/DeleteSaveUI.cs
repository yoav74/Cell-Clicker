using System.Threading.Tasks;
using TMPro;
using CellClicker.Platform;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CellClicker.UI
{
    /// <summary>
    /// "Delete save" in Settings: erases all progress on the phone and in the cloud, then reopens Home.
    /// Needs a second tap within a few seconds, because it can't be undone.
    /// </summary>
    public class DeleteSaveUI : AccountFormUI
    {
        [SerializeField] private Button deleteButton;
        [SerializeField] private TMP_Text label;
        [SerializeField] private string idleText = "Delete save";
        [SerializeField] private string confirmText = "Tap again to delete";
        [Tooltip("Seconds the second tap is accepted before the button goes back to normal.")]
        [SerializeField] private float confirmWindow = 3f;

        private float confirmUntil = -1f;

        protected override Button[] ActionButtons => new[] { deleteButton };

        private void OnEnable()
        {
            deleteButton.onClick.AddListener(OnDelete);
            ResetConfirm();
        }

        private void OnDisable() => deleteButton.onClick.RemoveListener(OnDelete);

        private void Update()
        {
            if (confirmUntil >= 0f && Time.unscaledTime > confirmUntil) ResetConfirm();
        }

        private void OnDelete()
        {
            if (confirmUntil < 0f)
            {
                confirmUntil = Time.unscaledTime + confirmWindow;
                label.text = confirmText;
                ShowError("This erases all your progress, also in the cloud.");
                return;
            }
            ResetConfirm();
            _ = RunAsync(DeleteAsync, "Save deleted.");
        }

        // Online only: deleting just the phone's copy would let the cloud copy come back at the next sync.
        private static async Task<string> DeleteAsync()
        {
            if (!await Auth.EnsureSignedInAsync()) return "Connect to the internet to delete your save (it's also in the cloud).";

            Services.Save.DeleteAll();
            await Services.Save.SyncAsync();
            if (Services.Save.HasUnsyncedChanges) return "Deleted on this phone, but the cloud didn't answer. Try again.";

            SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Home again, from zero
            return null;
        }

        private void ResetConfirm()
        {
            confirmUntil = -1f;
            label.text = idleText;
        }
    }
}
