using System;
using System.Threading.Tasks;

namespace CellClicker.Platform
{
    /// <summary>
    /// Who the player is. Starts as an anonymous player (no login screen); a username and password can be
    /// added later so the same player, and their Cloud Save, comes back after a reinstall or on a new phone.
    /// </summary>
    public interface IAuthService
    {
        /// <summary>Fires when the player signs in, switches account or adds a username.</summary>
        event Action Changed;

        bool IsSignedIn { get; }

        /// <summary>The player's ID, or null while not signed in (offline).</summary>
        string PlayerId { get; }

        /// <summary>The account's username, or null for an anonymous player.</summary>
        string Username { get; }

        /// <summary>Starts the services and signs in (anonymously, or with the cached account). False when offline.</summary>
        Task<bool> EnsureSignedInAsync();

        /// <summary>Adds a username and password to the current player. Null on success, else a message for the player.</summary>
        Task<string> SignUpAsync(string username, string password);

        /// <summary>Switches to the player behind this username. Null on success, else a message for the player.</summary>
        Task<string> SignInAsync(string username, string password);

        /// <summary>
        /// Leaves the account: forgets it on this phone and starts a new anonymous player. The account and its
        /// cloud save stay on the server for the next sign-in. False if the new player couldn't sign in (offline).
        /// </summary>
        Task<bool> SignOutAsync();
    }
}
