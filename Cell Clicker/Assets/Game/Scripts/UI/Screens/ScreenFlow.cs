using CellClicker.Core;
using CellClicker.Platform;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CellClicker.UI
{
    /// <summary>Buttons that change screens. Wire a button's On Click () to Play or Back.</summary>
    public class ScreenFlow : MonoBehaviour
    {
        [Tooltip("Exact scene names; both must be in File > Build Profiles > Scene List.")]
        [SerializeField] private string levelScene = "Level";
        [SerializeField] private string homeScene = "Home";

        // The Level's SaveSystem saves in OnDestroy, so leaving the Level never loses progress.
        public void Play()
        {
            Services.Analytics?.PlayPressed(SavedDnaPerSecond());
            SceneManager.LoadScene(levelScene);
        }

        public void Back() => SceneManager.LoadScene(homeScene);

        // DNA/sec from the save: tells a brand-new player (0) apart from a returning one.
        private static double SavedDnaPerSecond() =>
            ProgressSummaryReader.TryRead(Services.Save, out ProgressSummaryData summary, out _) ? summary.dnaPerSecond : 0;
    }
}
