using System;
using System.Threading.Tasks;
using Unity.Services.RemoteConfig;
using UnityEngine;

namespace CellClicker.Platform
{
    /// <summary>
    /// <see cref="IRemoteConfigService"/> on UGS Remote Config. Fetch after sign-in, in the environment the
    /// player signed in to; keys and values are set and published on the Dashboard.
    /// </summary>
    public class UgsRemoteConfig : IRemoteConfigService
    {
        // Empty: the Game Override targets a random % of all players (JEXL true), so it needs no attributes.
        private struct UserAttributes { }
        private struct AppAttributes { }

        private bool fetched;

        public async Task<bool> FetchAsync()
        {
            try
            {
                await RemoteConfigService.Instance.FetchConfigsAsync(new UserAttributes(), new AppAttributes());
                fetched = true;
                Debug.Log("Cell Clicker: Remote Config fetched");
            }
            // Any failure (no network, not published yet) just means the game's own values are used.
            catch (Exception e)
            {
                Debug.LogWarning($"Cell Clicker: Remote Config offline, using the built-in values ({e.Message})");
            }
            return fetched;
        }

        public string AssignmentId => fetched ? RemoteConfigService.Instance.appConfig.assignmentId : "";

        public float GetFloat(string key, float fallback) =>
            fetched ? RemoteConfigService.Instance.appConfig.GetFloat(key, fallback) : fallback;
    }
}
