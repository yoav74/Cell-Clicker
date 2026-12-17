using UnityEngine;

namespace CellClicker.UI
{
    /// <summary>
    /// The Bootstrap scene's loading screen, seen after Unity's splash while the game signs in on a slow
    /// network. Pulses the cell so the screen never looks frozen. Unscaled time: nothing else runs yet.
    /// </summary>
    public class LoadingScreenUI : MonoBehaviour
    {
        [SerializeField] private RectTransform pulseTarget;
        [Tooltip("Pulses per second, in radians (3 = about one beat every 2 s).")]
        [SerializeField] private float pulseSpeed = 3f;
        [Tooltip("How much bigger the cell gets at the top of a pulse (0.06 = 6%).")]
        [SerializeField] private float pulseAmount = 0.06f;

        private void Update()
        {
            float scale = 1f + Mathf.Sin(Time.unscaledTime * pulseSpeed) * pulseAmount;
            pulseTarget.localScale = new Vector3(scale, scale, 1f);
        }
    }
}
