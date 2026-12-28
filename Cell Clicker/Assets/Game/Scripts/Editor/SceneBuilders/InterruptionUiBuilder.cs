using CellClicker.UI;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using static CellClicker.EditorTools.HomeSceneBuilder;
using static CellClicker.EditorTools.UiFactory;

namespace CellClicker.EditorTools
{
    /// <summary>
    /// Menu: Cell Clicker > Add Pause and Reminder UI.
    /// Adds the pause screen to Level, and the "Want a reminder?" popup and Reminders toggle to Home, without
    /// rebuilding the scenes. Safe to rerun. Build Hive Scene and Build Home Scene add the same pieces.
    /// </summary>
    public static class InterruptionUiBuilder
    {
        private const string PauseName = "Pause Screen";
        private const string PromptName = "Reminder Popup";
        private const float PromptHeight = 0.42f;

        private static readonly Color Dim = new Color32(6, 12, 22, 235);

        [MenuItem("Cell Clicker/Add Pause and Reminder UI")]
        public static void AddToScenes()
        {
            // Opening the scenes closes the open one, so let the user save it first.
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            TmpSetup.RunWhenReady(AddNow);
        }

        [MenuItem("Cell Clicker/Add Pause and Reminder UI", true)]
        private static bool CanAdd() => !EditorApplication.isPlaying;

        private static void AddNow()
        {
            var level = EditorSceneManager.OpenScene(ProjectPaths.Scenes + "/Level.unity");
            BuildPauseScreen(Object.FindAnyObjectByType<DnaCounterUI>().transform);
            EditorSceneManager.SaveScene(level);

            var home = EditorSceneManager.OpenScene(ProjectPaths.Scenes + "/Home.unity");
            BuildReminderPrompt(Object.FindAnyObjectByType<HomeScreenUI>().transform);
            AddRemindersToggle(Object.FindAnyObjectByType<HapticsToggleUI>(FindObjectsInactive.Include));
            EditorSceneManager.SaveScene(home);
            Debug.Log("Cell Clicker: pause screen added to Level, reminder question and toggle added to Home.");
        }

        /// <summary>Full-screen "Paused" cover over the HUD and the popups; Resume sits in the thumb zone.</summary>
        public static void BuildPauseScreen(Transform canvas)
        {
            RemovePrevious(canvas, PauseName);
            if (canvas.TryGetComponent(out PauseScreenUI old)) Object.DestroyImmediate(old);

            RectTransform root = Create(PauseName, canvas); // last child, so it draws and blocks taps over everything
            Stretch(root);
            root.gameObject.AddComponent<Canvas>();
            root.gameObject.AddComponent<GraphicRaycaster>();
            AddImage(root.gameObject, Dim, raycast: true);

            RectTransform safe = Create("Safe Area", root);
            Stretch(safe);
            safe.gameObject.AddComponent<CellClicker.UI.SafeArea>(); // full name: Unity has its own SafeArea type

            RectTransform title = Pin(Create("Title", safe), new Vector2(0.5f, 0.62f), new Vector2(960f, 200f), Vector2.zero);
            AddText(title.gameObject, "Paused", 150, Color.white, TmpSetup.GlowPreset);

            RectTransform resume = Pin(Create("Resume Button", safe), new Vector2(0.5f, 0.25f), new Vector2(620f, 200f), Vector2.zero);
            Button button = AddTextButton(resume, "RESUME", ShopPopupBuilder.Gold, Ink);
            resume.GetComponentInChildren<TMP_Text>().fontSize = 96;

            // On the canvas, not on the screen itself: an inactive object gets no pause message.
            var pause = canvas.gameObject.AddComponent<PauseScreenUI>();
            Wire(pause, "screen", root.gameObject);
            Wire(pause, "resumeButton", button);
            root.gameObject.SetActive(false);
        }

        /// <summary>The game's own question, shown before Android's permission dialog.</summary>
        public static void BuildReminderPrompt(Transform canvas)
        {
            RemovePrevious(canvas, PromptName);
            if (canvas.TryGetComponent(out ReminderPromptUI old)) Object.DestroyImmediate(old);

            PopupPanel popup = ShopPopupBuilder.BuildPopup(canvas, PromptName, "Want a reminder?",
                "When your Offline Earnings are full", out RectTransform content, PromptHeight);

            TMP_Text body = AddText(ContentRow(content, "Body", 150f).gameObject,
                "Your Organisms keep making DNA while you're away. We'll send one notification when it's time to collect.",
                42, Color.white, TmpSetup.SoftShadowPreset);
            body.textWrappingMode = TextWrappingModes.Normal;

            RectTransform buttons = ContentRow(content, "Buttons", MinTapSize);
            AddRowLayout(buttons);
            Button notNow = AddTextButton(Create("Not Now Button", buttons), "Not now", new Color(1f, 1f, 1f, 0.12f), Color.white);
            Button yes = AddTextButton(Create("Yes Button", buttons), "Yes, remind me", ShopPopupBuilder.Gold, Ink);
            UnityEventTools.AddPersistentListener(notNow.onClick, popup.Close);

            var prompt = canvas.gameObject.AddComponent<ReminderPromptUI>();
            Wire(prompt, "popup", popup);
            Wire(prompt, "yesButton", yes);
        }

        // An older Home has two toggles, and calls the second one "Haptics".
        private static void AddRemindersToggle(HapticsToggleUI vibration)
        {
            var row = (RectTransform)vibration.transform.parent;
            RemovePrevious(row, RemindersToggleName);
            BuildSettingToggle<RemindersToggleUI>(row, RemindersToggleName, RemindersTitle, Vector2.zero, on: false);

            var so = new SerializedObject(vibration);
            so.FindProperty("title").stringValue = VibrationTitle;
            so.ApplyModifiedPropertiesWithoutUndo();
            vibration.GetComponentInChildren<TMP_Text>(true).text = VibrationTitle + "\nON";
        }

        private static void RemovePrevious(Transform parent, string name)
        {
            Transform old = parent.Find(name);
            if (old != null) Object.DestroyImmediate(old.gameObject);
        }
    }
}
