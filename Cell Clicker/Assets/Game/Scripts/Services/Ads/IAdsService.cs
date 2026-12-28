using System;

namespace CellClicker.Platform
{
    /// <summary>
    /// The one door to ads: screens offer and show ads through this and never call an ad SDK, so the network
    /// can be swapped in Bootstrap.
    /// </summary>
    public interface IAdsService
    {
        /// <summary>True while a rewarded ad is loaded and can be shown. Offers stay off until then.</summary>
        bool IsRewardedReady { get; }

        /// <summary>True from the moment an ad is asked to open until it has closed.</summary>
        bool IsShowing { get; }

        /// <summary>Starts the SDK and loads the first ad. Call once.</summary>
        void Initialize();

        /// <summary>Shows the ad. <paramref name="onReward"/> runs on the main thread, only if the player earned the reward.</summary>
        void ShowRewarded(Action onReward);
    }
}
