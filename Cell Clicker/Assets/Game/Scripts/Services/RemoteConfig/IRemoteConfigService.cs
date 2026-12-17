using System.Threading.Tasks;

namespace CellClicker.Platform
{
    /// <summary>
    /// Tuning values from the server that override the ones built into the game, so numbers can change
    /// without a new build. Every read takes a fallback: the game's own value, used when offline.
    /// </summary>
    public interface IRemoteConfigService
    {
        /// <summary>Downloads the values once. False when offline; reads then return their fallback.</summary>
        Task<bool> FetchAsync();

        float GetFloat(string key, float fallback);

        /// <summary>Which Game Override this player got (empty when none, or when offline).</summary>
        string AssignmentId { get; }
    }
}
