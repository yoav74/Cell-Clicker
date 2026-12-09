using System.Threading.Tasks;
using CellClicker.Platform;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CellClicker.UI
{
    /// <summary>
    /// The account part of the Settings popup. A guest sees a log-in form and a Register button (which opens
    /// the Register popup); a logged-in player sees their username and a Log out button. The Player ID is always shown.
    /// </summary>
    public class AccountUI : AccountFormUI
    {
        [SerializeField] private TMP_Text playerIdText;

        [Header("Guest")]
        [SerializeField] private GameObject guestGroup;
        [SerializeField] private TMP_InputField usernameInput;
        [SerializeField] private TMP_InputField passwordInput;
        [SerializeField] private Button logInButton;
        [SerializeField] private Button registerButton;
        [SerializeField] private PopupPanel registerPopup;

        [Header("Logged in")]
        [SerializeField] private GameObject loggedInGroup;
        [SerializeField] private TMP_Text usernameText;
        [SerializeField] private Button logOutButton;

        protected override Button[] ActionButtons => new[] { logInButton, registerButton, logOutButton };

        private void OnEnable()
        {
            logInButton.onClick.AddListener(OnLogIn);
            registerButton.onClick.AddListener(OnRegister);
            logOutButton.onClick.AddListener(OnLogOut);
            if (Auth != null) Auth.Changed += Refresh;
            Refresh();
            ShowStatus(Auth?.Username != null ? "Your progress is saved to your account." : "Log in to get your progress back.");
        }

        private void OnDisable()
        {
            logInButton.onClick.RemoveListener(OnLogIn);
            registerButton.onClick.RemoveListener(OnRegister);
            logOutButton.onClick.RemoveListener(OnLogOut);
            if (Auth != null) Auth.Changed -= Refresh;
        }

        private void OnLogIn() => _ = LogInAsync();

        private void OnRegister() => registerPopup.Open();

        private void OnLogOut() => _ = RunAsync(LogOutAsync, "Logged out.");

        private async Task LogInAsync()
        {
            bool loggedIn = await RunAsync(() => Auth.SignInAsync(usernameInput.text.Trim(), passwordInput.text), "Logged in. Welcome back!");
            if (this != null) passwordInput.text = string.Empty;

            // Brings the account's progress down; Home refreshes itself when the save is replaced.
            if (loggedIn) await Services.Save.SyncAsync();
        }

        // The phone's save belongs to the account, so it is erased and a fresh guest starts; refuse while the
        // latest progress isn't in the cloud yet, or logging out would lose it.
        private static async Task<string> LogOutAsync()
        {
            await Services.Save.SyncAsync();
            if (Services.Save.HasUnsyncedChanges) return "Can't log out while offline: your latest progress isn't saved to the cloud yet.";

            // Sign out first, so the erased save is uploaded to the new guest, never over the account's.
            await Auth.SignOutAsync();
            Services.Save.DeleteAll();
            await Services.Save.SyncAsync();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Home again, with the fresh save
            return null;
        }

        private void Refresh()
        {
            bool signedIn = Auth != null && Auth.IsSignedIn;
            string username = Auth?.Username;

            playerIdText.text = signedIn ? Auth.PlayerId : "Offline: not signed in";
            guestGroup.SetActive(username == null);
            loggedInGroup.SetActive(username != null);
            if (username != null)
            {
                usernameText.text = "Logged in as " + username;
                usernameInput.text = string.Empty;
                passwordInput.text = string.Empty;
            }
        }
    }
}
