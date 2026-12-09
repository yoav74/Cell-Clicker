using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Core.Environments;
using UnityEngine;

namespace CellClicker.Platform
{
    /// <summary>
    /// <see cref="IAuthService"/> on Unity Gaming Services Authentication. Every call catches its own
    /// network errors: being offline is normal and must never stop the player from playing.
    /// </summary>
    public class UgsAuth : IAuthService
    {
        // UGS rules, checked here so the player gets a clear message instead of a server error.
        private static readonly Regex UsernameRule = new Regex(@"^[A-Za-z0-9.\-@_]{3,20}$");
        private static readonly Regex PasswordRule = new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).{8,30}$");

        private readonly string environment;
        private readonly ISettingsService settings;
        private Task<bool> signingIn;

        public event Action Changed;

        /// <param name="environment">UGS environment name, exactly as on the Dashboard (e.g. "development").</param>
        /// <param name="settings">Remembers the account's username on the phone, for showing it while offline.</param>
        public UgsAuth(string environment, ISettingsService settings)
        {
            this.environment = environment;
            this.settings = settings;
        }

        public bool IsSignedIn => UnityServices.State == ServicesInitializationState.Initialized && Auth.IsSignedIn;

        public string PlayerId => IsSignedIn ? Auth.PlayerId : null;

        // Read from the phone, so it's known offline too; the server's answer updates it after sign-in.
        public string Username
        {
            get => settings.AccountUsername;
            private set => settings.AccountUsername = value;
        }

        private static IAuthenticationService Auth => AuthenticationService.Instance;

        // One sign-in at a time: Bootstrap and an early checkpoint may both ask.
        public Task<bool> EnsureSignedInAsync()
        {
            if (IsSignedIn) return Task.FromResult(true);
            if (signingIn == null || signingIn.IsCompleted) signingIn = SignInAnonymouslyAsync();
            return signingIn;
        }

        public async Task<string> SignUpAsync(string username, string password)
        {
            string invalid = Validate(username, password);
            if (invalid != null) return invalid;
            if (!await EnsureSignedInAsync()) return OfflineMessage;

            try
            {
                // Adds the password to this same player, so the progress already in the cloud stays theirs.
                await Auth.AddUsernamePasswordAsync(username, password);
                Username = username;
                Debug.Log($"Cell Clicker: account '{username}' added to player {Auth.PlayerId}");
                Changed?.Invoke();
                return null;
            }
            catch (RequestFailedException e)
            {
                Debug.LogWarning($"Cell Clicker: sign-up failed: {e.Message}");
                return IsOffline ? OfflineMessage : "Couldn't create the account. Try another username.";
            }
        }

        public async Task<string> SignInAsync(string username, string password)
        {
            string invalid = Validate(username, password);
            if (invalid != null) return invalid;
            if (!await InitializeAsync()) return OfflineMessage;

            // Signed in already (anonymously, on a new install): switch players. Keeps the cached token, so a
            // failed sign-in can fall back to the same anonymous player below.
            if (Auth.IsSignedIn) Auth.SignOut();

            try
            {
                await Auth.SignInWithUsernamePasswordAsync(username, password);
                Username = username;
                Debug.Log($"Cell Clicker: signed in as '{username}', player {Auth.PlayerId}");
                Changed?.Invoke();
                return null;
            }
            catch (RequestFailedException e)
            {
                Debug.LogWarning($"Cell Clicker: sign-in failed: {e.Message}");
                await EnsureSignedInAsync();
                return IsOffline ? OfflineMessage : "Wrong username or password.";
            }
        }

        public Task<bool> SignOutAsync()
        {
            // Clear the cached token too, or the next launch would sign back in to the account.
            if (IsSignedIn) Auth.SignOut(clearCredentials: true);
            Username = null;
            Debug.Log("Cell Clicker: signed out of the account");
            Changed?.Invoke();
            return EnsureSignedInAsync();
        }

        private async Task<bool> SignInAnonymouslyAsync()
        {
            if (!await InitializeAsync()) return false;

            try
            {
                // With a cached session token this signs back in to the same player (or the account last used).
                if (!Auth.IsSignedIn) await Auth.SignInAnonymouslyAsync();
                Debug.Log($"Cell Clicker: signed in, Player ID {Auth.PlayerId}");
                await LoadUsernameAsync();
                Changed?.Invoke();
                return true;
            }
            catch (RequestFailedException e)
            {
                Debug.LogWarning($"Cell Clicker: offline, playing with the local save ({e.Message})");
                return false;
            }
        }

        private async Task<bool> InitializeAsync()
        {
            if (UnityServices.State == ServicesInitializationState.Initialized) return true;

            try
            {
                var options = new InitializationOptions().SetEnvironmentName(environment);
                await UnityServices.InitializeAsync(options);
                return true;
            }
            catch (Exception e) when (e is ServicesInitializationException || e is RequestFailedException)
            {
                Debug.LogWarning($"Cell Clicker: could not start Unity Gaming Services: {e.Message}");
                return false;
            }
        }

        // The cached token may belong to an account, so ask who it is; the name is only shown, never required.
        private async Task LoadUsernameAsync()
        {
            try
            {
                Username = (await Auth.GetPlayerInfoAsync()).Username;
            }
            catch (RequestFailedException e)
            {
                Debug.LogWarning($"Cell Clicker: could not read the account name: {e.Message}");
            }
        }

        private static string Validate(string username, string password)
        {
            if (username == null || !UsernameRule.IsMatch(username))
                return "Username: 3-20 letters, digits or . - @ _";
            if (password == null || !PasswordRule.IsMatch(password))
                return "Password: 8-30 characters with an upper-case letter, a lower-case letter, a digit and a symbol.";
            return null;
        }

        private static bool IsOffline => Application.internetReachability == NetworkReachability.NotReachable;

        private const string OfflineMessage = "No connection. Try again when you're online.";
    }
}
