using CellClicker.Core;
using CellClicker.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using static CellClicker.EditorTools.UiFactory;

namespace CellClicker.EditorTools
{
    /// <summary>
    /// Menu: Cell Clicker > Add Rewarded Ad Button.
    /// Adds the "Watch ad" button to Level without rebuilding it. Safe to rerun. Build Hive Scene adds the same button.
    /// </summary>
    public static class RewardedAdBuilder
    {
        private const string ButtonName = "Watch Ad Button";

        // Fits between the two shop buttons, where the "Tap the DNA Hive" hint was: that one is gone by the first Organism.
        private static readonly Vector2 ButtonSize = new Vector2(480f, 150f);
        private const float ButtonBottom = 40f;

        [MenuItem("Cell Clicker/Add Rewarded Ad Button")]
        public static void AddToLevel()
        {
            // Opening the scene closes the open one, so let the user save it first.
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            TmpSetup.RunWhenReady(AddNow);
        }

        [MenuItem("Cell Clicker/Add Rewarded Ad Button", true)]
        private static bool CanAdd() => !EditorApplication.isPlaying;

        private static void AddNow()
        {
            EconomyConfigDefaults.GetOrCreate(); // the reward's asset
            var level = EditorSceneManager.OpenScene(ProjectPaths.Scenes + "/Level.unity");
            Transform canvas = Object.FindAnyObjectByType<DnaCounterUI>().transform;
            Build(canvas, canvas.Find("Safe Area"), Object.FindAnyObjectByType<DnaBank>(), Object.FindAnyObjectByType<DnaGenerator>(),
                Object.FindAnyObjectByType<SaveSystem>(), Object.FindAnyObjectByType<FloatingTextSpawner>());
            EditorSceneManager.SaveScene(level);
            Debug.Log("Cell Clicker: Watch ad button added to Level.");
        }

        public static void Build(Transform canvas, Transform safeArea, DnaBank bank, DnaGenerator generator, SaveSystem saveSystem,
            FloatingTextSpawner popups)
        {
            Transform old = safeArea.Find(ButtonName);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            if (canvas.TryGetComponent(out RewardedAdUI oldOffer)) Object.DestroyImmediate(oldOffer);

            RectTransform rect = Pin(Create(ButtonName, safeArea), new Vector2(0.5f, 0f), ButtonSize, new Vector2(0f, ButtonBottom));
            Image image = AddRounded(rect.gameObject, ShopPopupBuilder.Gold, 48f, raycast: true);
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;

            RectTransform text = Create("Label", rect);
            Stretch(text);

            // On the canvas, not on the button: the button is inactive until there is something to offer.
            var offer = canvas.gameObject.AddComponent<RewardedAdUI>();
            Wire(offer, "bank", bank);
            Wire(offer, "generator", generator);
            Wire(offer, "saveSystem", saveSystem);
            Wire(offer, "popups", popups);
            Wire(offer, "button", button);
            Wire(offer, "label", AddText(text.gameObject, "Watch ad\n+0 DNA", 46, new Color32(30, 22, 10, 255), null));
        }
    }
}
