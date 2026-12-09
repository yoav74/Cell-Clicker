using CellClicker.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static CellClicker.EditorTools.UiFactory;

namespace CellClicker.EditorTools
{
    /// <summary>
    /// Menu: Cell Clicker > Build Loading Screen.
    /// Adds the loading screen to the Bootstrap scene (game background, pulsing cell, "Connecting..."), shown
    /// after Unity's splash while Bootstrap goes online. Rerun replaces it; the Services object is left alone.
    /// </summary>
    public static class LoadingScreenBuilder
    {
        private const string BootstrapPath = ProjectPaths.Scenes + "/Bootstrap.unity";
        private const string CanvasName = "Loading Canvas";

        private static readonly Color Teal = new Color32(110, 235, 195, 255);
        private static readonly Color Subtle = new Color32(150, 180, 190, 220);

        [MenuItem("Cell Clicker/Build Loading Screen")]
        public static void Build()
        {
            // Opening Bootstrap closes the open scene, so let the user save it first.
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            TmpSetup.RunWhenReady(BuildNow);
        }

        [MenuItem("Cell Clicker/Build Loading Screen", true)]
        private static bool CanBuild() => !EditorApplication.isPlaying;

        private static void BuildNow()
        {
            var scene = EditorSceneManager.OpenScene(BootstrapPath, OpenSceneMode.Single);
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                if (root.name == CanvasName) Object.DestroyImmediate(root);
            }

            BuildCanvas();
            HiveSceneBuilder.SetupCamera(); // same background colour, so there's no flash before the canvas draws

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Cell Clicker: loading screen built in the Bootstrap scene.");
        }

        private static void BuildCanvas()
        {
            GameObject canvasGo = CreatePortraitCanvas(CanvasName);
            Transform canvas = canvasGo.transform;

            RectTransform bg = Create("Background", canvas);
            Stretch(bg);
            AddImage(bg.gameObject, HiveSceneBuilder.Background);

            RectTransform safe = Create("Safe Area", canvas);
            Stretch(safe);
            safe.gameObject.AddComponent<CellClicker.UI.SafeArea>(); // full name: Unity has its own SafeArea type

            RectTransform title = Pin(Create("Title", safe), new Vector2(0.5f, 0.72f), new Vector2(960f, 200f), Vector2.zero);
            AddText(title.gameObject, "Cell Clicker", 150, Color.white, TmpSetup.GlowPreset);

            // Own canvas: it changes every frame.
            RectTransform cell = Pin(Create("Cell", safe), new Vector2(0.5f, 0.5f), new Vector2(380f, 380f), Vector2.zero);
            cell.gameObject.AddComponent<Canvas>();
            AddPlaceholder(cell.gameObject, ProceduralSpriteKind.Cell, Teal);

            RectTransform status = Pin(Create("Status", safe), new Vector2(0.5f, 0.32f), new Vector2(900f, 70f), Vector2.zero);
            AddText(status.gameObject, "Connecting...", 48, Subtle, TmpSetup.SoftShadowPreset);

            var loading = canvasGo.AddComponent<LoadingScreenUI>();
            Wire(loading, "pulseTarget", cell);
        }
    }
}
