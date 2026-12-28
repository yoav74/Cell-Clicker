using CellClicker.UI;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using static CellClicker.EditorTools.UiFactory;

namespace CellClicker.EditorTools
{
    /// <summary>
    /// Menu: Cell Clicker > Build Home Scene.
    /// Renames SampleScene to Level (the hive), creates Assets/Scenes/Home.unity with the Home screen,
    /// and sets the Scene List to Bootstrap first (the phone opens the first scene), then Home, then Level.
    ///
    /// Layout (portrait, inside the safe area):
    ///   Top    - Settings button (top-right), game title
    ///   Middle - DNA total + DNA/sec, and the "While you were away" card after a break
    ///   Bottom - big Play button in the thumb zone
    /// The Settings popup (bottom sheet) holds the Player ID, log in / log out, and the Sound, Vibration and Reminders toggles;
    /// Register opens its own popup on top.
    /// </summary>
    public static class HomeSceneBuilder
    {
        private const string ScenesFolder = ProjectPaths.Scenes;
        private const string HomePath = ScenesFolder + "/Home.unity";
        private const string LevelPath = ScenesFolder + "/Level.unity";
        private const string OldLevelPath = ScenesFolder + "/SampleScene.unity";
        private const string BootstrapPath = ScenesFolder + "/Bootstrap.unity";

        private static readonly Vector2 PlayButtonSize = new Vector2(620f, 200f);
        private static readonly Vector2 ToggleSize = new Vector2(220f, MinTapSize);
        private static readonly Vector2 SettingsButtonSize = new Vector2(260f, MinTapSize);
        private const float SidePadding = 60f;
        private const float SettingsTop = 30f;
        internal const string VibrationTitle = "Vibration";
        internal const string RemindersToggleName = "Reminders Toggle";
        internal const string RemindersTitle = "Reminders";
        private const float RowGap = 20f;
        private const float InputHeight = 130f;
        // Account popups cover almost the whole screen, so their fields sit in the top half, above the phone's keyboard.
        private const float AccountSheetHeight = 0.94f;
        private static readonly Color Danger = new Color32(255, 120, 110, 255);
        private const float TitleTop = 200f; // below the Settings button

        private static readonly Color Gold = new Color32(255, 196, 64, 255);
        internal static readonly Color Ink = new Color32(30, 22, 10, 255);
        private static readonly Color Teal = new Color32(110, 235, 195, 255);
        private static readonly Color RateColor = new Color32(255, 205, 100, 255);
        private static readonly Color Subtle = new Color32(150, 180, 190, 220);
        private static readonly Color CardColor = new Color32(255, 255, 255, 18);
        private static readonly Color FieldColor = new Color32(255, 255, 255, 26);

        [MenuItem("Cell Clicker/Build Home Scene")]
        public static void Build()
        {
            // Creating a new scene closes the open one, so let the user save it first.
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            TmpSetup.RunWhenReady(BuildNow);
        }

        private static void BuildNow()
        {
            EnsureLevelScene();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            BuildHomeUi();
            HiveSceneBuilder.EnsureEventSystem();
            HiveSceneBuilder.SetupCamera();

            EditorSceneManager.SaveScene(scene, HomePath);
            SetSceneList();
            Debug.Log("Cell Clicker: Home scene built and saved. Scene List = Bootstrap, Home, Level. Press Play from Bootstrap.");
        }

        private static void BuildHomeUi()
        {
            var flowGo = new GameObject("Screen Flow", typeof(ScreenFlow));
            var flow = flowGo.GetComponent<ScreenFlow>();

            GameObject canvasGo = CreatePortraitCanvas("Home Canvas");
            Transform canvas = canvasGo.transform;

            RectTransform bg = Create("Background", canvas);
            Stretch(bg);
            AddImage(bg.gameObject, HiveSceneBuilder.Background);

            RectTransform safe = Create("Safe Area", canvas);
            Stretch(safe);
            safe.gameObject.AddComponent<CellClicker.UI.SafeArea>(); // full name: Unity has its own SafeArea type

            RectTransform title = PinTop(Create("Title", safe), TitleTop, 200f, SidePadding, SidePadding);
            AddText(title.gameObject, "Cell Clicker", 150, Color.white, TmpSetup.GlowPreset);

            RectTransform cell = Pin(Create("Cell", safe), new Vector2(0.5f, 0.62f), new Vector2(380f, 380f), Vector2.zero);
            AddPlaceholder(cell.gameObject, ProceduralSpriteKind.Cell, Teal);

            BuildTotal(safe, out TMP_Text total, out TMP_Text rate, out TMP_Text lastVisit);
            GameObject awayCard = BuildAwayCard(safe, out TMP_Text awayAmount, out TMP_Text awayDetail);

            Button play = BuildPlayButton(safe);
            UnityEventTools.AddPersistentListener(play.onClick, flow.Play);

            var home = canvasGo.AddComponent<HomeScreenUI>();
            Wire(home, "totalText", total);
            Wire(home, "rateText", rate);
            Wire(home, "lastVisitText", lastVisit);
            Wire(home, "awayCard", awayCard);
            Wire(home, "awayAmountText", awayAmount);
            Wire(home, "awayDetailText", awayDetail);

            BuildSettings(canvas, safe); // after the screen, so its popup draws over it
            InterruptionUiBuilder.BuildReminderPrompt(canvas);
        }

        private static void BuildTotal(Transform safe, out TMP_Text total, out TMP_Text rate, out TMP_Text lastVisit)
        {
            RectTransform totalRect = Pin(Create("DNA Total", safe), new Vector2(0.5f, 0.45f), new Vector2(900f, 150f), Vector2.zero);
            total = AddText(totalRect.gameObject, "0", 130, Color.white, TmpSetup.GlowPreset);

            RectTransform rateRect = Pin(Create("DNA per Second", safe), new Vector2(0.5f, 0.45f), new Vector2(900f, 60f), new Vector2(0f, -110f));
            rate = AddText(rateRect.gameObject, "0 DNA/sec", 44, RateColor, TmpSetup.SoftShadowPreset);

            // The loop's reward: what the last visit to the Level earned.
            RectTransform lastRect = Pin(Create("Last Visit", safe), new Vector2(0.5f, 0.45f), new Vector2(900f, 60f), new Vector2(0f, -175f));
            lastVisit = AddText(lastRect.gameObject, "Last visit: +0 DNA", 44, Teal, TmpSetup.SoftShadowPreset);
        }

        private static GameObject BuildAwayCard(Transform safe, out TMP_Text amount, out TMP_Text detail)
        {
            RectTransform card = Pin(Create("Away Card", safe), new Vector2(0.5f, 0f), new Vector2(860f, 270f), new Vector2(0f, 330f));
            AddRounded(card.gameObject, CardColor, 40f);

            RectTransform heading = PinTop(Create("Heading", card), 24f, 56f, 30f, 30f);
            AddText(heading.gameObject, "While you were away", 44, Subtle, TmpSetup.SoftShadowPreset);

            // Lilita One lines are ~1.15x the font size; a box that is too short hides the text completely.
            RectTransform amountRect = PinTop(Create("Amount", card), 80f, 112f, 30f, 30f);
            amount = AddText(amountRect.gameObject, "+0 DNA", 84, Gold, TmpSetup.PopupPreset);

            RectTransform detailRect = PinTop(Create("Detail", card), 196f, 48f, 30f, 30f);
            detail = AddText(detailRect.gameObject, "in 0m away", 36, Subtle, TmpSetup.SoftShadowPreset);

            return card.gameObject;
        }

        // Top-right, away from Play: settings change rarely, so they don't need the thumb zone.
        private static void BuildSettings(Transform canvas, Transform safe)
        {
            PopupPanel popup = ShopPopupBuilder.BuildPopup(canvas, "Settings Popup", "Settings",
                "Your account, sound, vibration and reminders", out RectTransform content, AccountSheetHeight);
            // Built after Settings, so it opens on top of it.
            PopupPanel registerPopup = BuildRegisterPopup(canvas);

            RectTransform rect = Pin(Create("Settings Button", safe), Vector2.one, SettingsButtonSize, new Vector2(-SidePadding, -SettingsTop));
            Button button = AddTextButton(rect, "Settings", new Color(1f, 1f, 1f, 0.12f), Color.white);
            UnityEventTools.AddPersistentListener(button.onClick, popup.Open);

            // Account first: on a phone the keyboard covers the bottom of the sheet.
            TMP_Text status = BuildAccount(content, registerPopup);

            RectTransform toggles = ContentRow(content, "Toggles", MinTapSize);
            AddRowLayout(toggles);
            BuildSettingToggle<SoundToggleUI>(toggles, "Sound Toggle", "Sound", Vector2.zero);
            BuildSettingToggle<HapticsToggleUI>(toggles, "Haptics Toggle", VibrationTitle, Vector2.zero);
            BuildSettingToggle<RemindersToggleUI>(toggles, RemindersToggleName, RemindersTitle, Vector2.zero, on: false);

            BuildDeleteSave(content, status);
        }

        // Last in the list, away from the buttons used often; it asks for a second tap before deleting.
        private static void BuildDeleteSave(RectTransform content, TMP_Text status)
        {
            RectTransform rect = ContentRow(content, "Delete Save Button", MinTapSize);
            Button button = AddTextButton(rect, "Delete save", new Color(1f, 1f, 1f, 0.08f), Danger);

            var deleteSave = rect.gameObject.AddComponent<DeleteSaveUI>();
            Wire(deleteSave, "statusText", status);
            Wire(deleteSave, "deleteButton", button);
            Wire(deleteSave, "label", rect.GetComponentInChildren<TMP_Text>());
        }

        // Guest: log-in form + Register. Logged in: username + Log out. AccountUI shows one group at a time.
        // Fields first (right under the title, above the keyboard), then the status and the Player ID.
        private static TMP_Text BuildAccount(RectTransform content, PopupPanel registerPopup)
        {
            RectTransform guest = Group(content, "Guest");
            TMP_InputField username = BuildInput(guest, "Username Input", "Username", TMP_InputField.ContentType.Standard, 20);
            TMP_InputField password = BuildInput(guest, "Password Input", "Password", TMP_InputField.ContentType.Password, 30);
            RectTransform buttons = ContentRow(guest, "Buttons", MinTapSize);
            AddRowLayout(buttons);
            Button logIn = AddTextButton(Create("Log In Button", buttons), "Log in", Teal, Ink);
            Button register = AddTextButton(Create("Register Button", buttons), "Register", new Color(1f, 1f, 1f, 0.12f), Color.white);

            RectTransform loggedIn = Group(content, "Logged In");
            TMP_Text usernameText = AddText(ContentRow(loggedIn, "Username", 64f).gameObject, "Logged in as", 48, Color.white, TmpSetup.PopupPreset, TextAlignmentOptions.Left);
            Button logOut = AddTextButton(ContentRow(loggedIn, "Log Out Button", MinTapSize), "Log out", Danger, Ink);
            loggedIn.gameObject.SetActive(false);

            TMP_Text status = BuildStatus(content);
            AddText(ContentRow(content, "Player ID Label", 50f).gameObject, "Player ID", 34, Subtle, TmpSetup.SoftShadowPreset, TextAlignmentOptions.Left);
            TMP_Text playerId = AddText(ContentRow(content, "Player ID", 56f).gameObject, "-", 40, Color.white, TmpSetup.SoftShadowPreset, TextAlignmentOptions.Left);

            // When the cloud last got the save: proof that offline progress syncs once the network is back.
            RectTransform syncRow = ContentRow(content, "Cloud Sync", 96f);
            TMP_Text sync = AddText(syncRow.gameObject, "Cloud save: -", 36, Teal, TmpSetup.SoftShadowPreset, TextAlignmentOptions.Left);
            sync.textWrappingMode = TextWrappingModes.Normal;
            Wire(syncRow.gameObject.AddComponent<CloudSyncStatusUI>(), "statusText", sync);

            var account = content.gameObject.AddComponent<AccountUI>();
            Wire(account, "statusText", status);
            Wire(account, "playerIdText", playerId);
            Wire(account, "guestGroup", guest.gameObject);
            Wire(account, "usernameInput", username);
            Wire(account, "passwordInput", password);
            Wire(account, "logInButton", logIn);
            Wire(account, "registerButton", register);
            Wire(account, "registerPopup", registerPopup);
            Wire(account, "loggedInGroup", loggedIn.gameObject);
            Wire(account, "usernameText", usernameText);
            Wire(account, "logOutButton", logOut);
            return status;
        }

        private static PopupPanel BuildRegisterPopup(Transform canvas)
        {
            PopupPanel popup = ShopPopupBuilder.BuildPopup(canvas, "Register Popup", "Register",
                "Keep your progress on any phone", out RectTransform content, AccountSheetHeight);

            TMP_InputField username = BuildInput(content, "Username Input", "Username", TMP_InputField.ContentType.Standard, 20);
            TMP_InputField password = BuildInput(content, "Password Input", "Password", TMP_InputField.ContentType.Password, 30);
            Button create = AddTextButton(ContentRow(content, "Create Button", MinTapSize), "Create account", Gold, Ink);
            TMP_Text status = BuildStatus(content);

            var register = content.gameObject.AddComponent<RegisterUI>();
            Wire(register, "statusText", status);
            Wire(register, "popup", popup);
            Wire(register, "usernameInput", username);
            Wire(register, "passwordInput", password);
            Wire(register, "createButton", create);
            return popup;
        }

        private static TMP_Text BuildStatus(RectTransform content)
        {
            TMP_Text status = AddText(ContentRow(content, "Status", 96f).gameObject, "", 36, Teal, TmpSetup.SoftShadowPreset, TextAlignmentOptions.Left);
            status.textWrappingMode = TextWrappingModes.Normal; // messages can be two lines
            return status;
        }

        // A column of rows inside the popup list that can be hidden as one (the parent layout skips inactive children).
        private static RectTransform Group(RectTransform content, string name)
        {
            RectTransform group = Create(name, content);
            var layout = group.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 18f;
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            return group;
        }

        private static TMP_InputField BuildInput(RectTransform content, string name, string placeholder,
            TMP_InputField.ContentType contentType, int characterLimit)
        {
            GameObject go = TMP_DefaultControls.CreateInputField(new TMP_DefaultControls.Resources());
            go.name = name;
            go.transform.SetParent(content, false);
            var element = go.AddComponent<LayoutElement>();
            element.minHeight = element.preferredHeight = InputHeight;
            go.GetComponent<Image>().color = FieldColor;

            var input = go.GetComponent<TMP_InputField>();
            input.textViewport.offsetMin = new Vector2(30f, 10f);
            input.textViewport.offsetMax = new Vector2(-30f, -10f);
            foreach (TextMeshProUGUI text in go.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                text.font = TmpSetup.DefaultFont;
                text.color = Color.white;
                text.alignment = TextAlignmentOptions.Left;
                text.verticalAlignment = VerticalAlignmentOptions.Middle;
            }
            input.pointSize = 48;
            input.contentType = contentType;
            input.characterLimit = characterLimit;
            // Type straight into the field (no separate Android text box above the keyboard), so the text shows as it's typed.
            input.shouldHideMobileInput = true;

            var hint = (TMP_Text)input.placeholder;
            hint.text = placeholder;
            hint.color = Subtle;
            return input;
        }

        /// <summary>A rounded button with a text label filling <paramref name="rect"/>.</summary>
        internal static Button AddTextButton(RectTransform rect, string label, Color fill, Color ink)
        {
            Image image = AddRounded(rect.gameObject, fill, 40f, raycast: true);
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;

            RectTransform labelRect = Create("Label", rect);
            Stretch(labelRect);
            AddText(labelRect.gameObject, label, 44, ink, null);
            return button;
        }

        // A full-width row in the popup's scrolling list.
        internal static RectTransform ContentRow(RectTransform content, string name, float height)
        {
            RectTransform row = Create(name, content);
            var element = row.gameObject.AddComponent<LayoutElement>();
            element.minHeight = element.preferredHeight = height;
            return row;
        }

        // Splits a row evenly between its children (two buttons side by side).
        internal static void AddRowLayout(RectTransform row)
        {
            var layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = RowGap;
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = layout.childForceExpandHeight = true;
        }

        internal static void BuildSettingToggle<T>(Transform parent, string name, string title, Vector2 position, bool on = true) where T : SettingToggleUI
        {
            RectTransform rect = Pin(Create(name, parent), Vector2.one, ToggleSize, position);
            Image background = AddRounded(rect.gameObject, Color.white, 40f, raycast: true);
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = background;

            RectTransform labelRect = Create("Label", rect);
            Stretch(labelRect);
            TMP_Text label = AddText(labelRect.gameObject, title + (on ? "\nON" : "\nOFF"), 40, Color.white, TmpSetup.SoftShadowPreset);

            var toggle = rect.gameObject.AddComponent<T>();
            Wire(toggle, "button", button);
            Wire(toggle, "background", background);
            Wire(toggle, "label", label);

            var so = new SerializedObject(toggle);
            so.FindProperty("title").stringValue = title;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // The core action, bottom-center in the thumb zone; well above the 140 px minimum.
        private static Button BuildPlayButton(Transform safe)
        {
            RectTransform rect = Pin(Create("Play Button", safe), new Vector2(0.5f, 0f), PlayButtonSize, new Vector2(0f, 90f));
            Image image = AddRounded(rect.gameObject, Gold, PlayButtonSize.y * 0.5f, raycast: true);
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;

            RectTransform label = Create("Label", rect);
            Stretch(label);
            AddText(label.gameObject, "PLAY", 96, Ink, null);
            return button;
        }

        // Keeps the existing hive scene (same GUID, so nothing breaks) and gives it the course's name.
        private static void EnsureLevelScene()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(LevelPath) != null) return;
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(OldLevelPath) == null)
            {
                Debug.LogWarning($"Cell Clicker: no {LevelPath} yet. Open a new scene, run Build Hive Scene and save it as Level.");
                return;
            }

            string error = AssetDatabase.MoveAsset(OldLevelPath, LevelPath);
            if (!string.IsNullOrEmpty(error)) Debug.LogError($"Cell Clicker: could not rename SampleScene to Level: {error}");
        }

        private static void SetSceneList()
        {
            // Bootstrap must stay first: it creates the services every screen uses.
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(BootstrapPath, true),
                new EditorBuildSettingsScene(HomePath, true),
                new EditorBuildSettingsScene(LevelPath, true),
            };
        }
    }
}
