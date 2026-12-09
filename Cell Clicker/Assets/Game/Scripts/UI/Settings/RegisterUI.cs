using System.Threading.Tasks;
using CellClicker.Platform;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CellClicker.UI
{
    /// <summary>
    /// The Register popup: adds a username and password to the current player, so the progress made so far
    /// becomes the account's. Closes itself when it worked; Settings then shows the logged-in state.
    /// </summary>
    public class RegisterUI : AccountFormUI
    {
        [SerializeField] private PopupPanel popup;
        [SerializeField] private TMP_InputField usernameInput;
        [SerializeField] private TMP_InputField passwordInput;
        [SerializeField] private Button createButton;

        protected override Button[] ActionButtons => new[] { createButton };

        private void OnEnable()
        {
            createButton.onClick.AddListener(OnCreate);
            usernameInput.text = string.Empty;
            passwordInput.text = string.Empty;
            ShowStatus("Password: 8-30 characters with upper and lower case, a digit and a symbol.");
        }

        private void OnDisable() => createButton.onClick.RemoveListener(OnCreate);

        private void OnCreate() => _ = CreateAsync();

        private async Task CreateAsync()
        {
            bool created = await RunAsync(() => Auth.SignUpAsync(usernameInput.text.Trim(), passwordInput.text), "Account created!");
            if (!created) return;

            await Services.Save.SyncAsync(); // make sure the account's cloud save has the progress right away
            if (this != null) popup.Close();
        }
    }
}
