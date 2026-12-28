using System.IO;
using CellClicker.Platform;
using Unity.Notifications;
using UnityEditor;
using UnityEngine;

namespace CellClicker.EditorTools
{
    /// <summary>
    /// Menu: Cell Clicker > Create Notification Icon.
    /// Draws the small icon of the return reminder (a cell: ring and nucleus) and registers it in
    /// Project Settings > Mobile Notifications. White on transparent, because Android only uses the alpha and
    /// shows anything else as a white square. Safe to rerun.
    /// </summary>
    public static class NotificationIconTool
    {
        private const int Size = 96;
        private const string Folder = ProjectPaths.Game + "/Art/Icons";
        private const string IconPath = Folder + "/Notification Icon.png";

        [MenuItem("Cell Clicker/Create Notification Icon")]
        public static void Create()
        {
            ProjectPaths.EnsureFolder(Folder);
            File.WriteAllBytes(IconPath, Draw().EncodeToPNG());
            AssetDatabase.ImportAsset(IconPath, ImportAssetOptions.ForceUpdate);

            var importer = (TextureImporter)AssetImporter.GetAtPath(IconPath);
            importer.isReadable = true; // the package reads the pixels at build time
            importer.alphaIsTransparency = true;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();

#if UNITY_ANDROID
            NotificationSettings.AndroidSettings.RemoveDrawableResource(AndroidNotifications.SmallIconId);
            NotificationSettings.AndroidSettings.AddDrawableResource(AndroidNotifications.SmallIconId,
                AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath), NotificationIconType.Small);
            Debug.Log($"Cell Clicker: notification icon saved to {IconPath} and set in Project Settings > Mobile Notifications.");
#else
            Debug.LogError("Cell Clicker: switch the build target to Android to register the notification icon.");
#endif
        }

        private static Texture2D Draw()
        {
            var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    var p = new Vector2(x + 0.5f, y + 0.5f) / Size * 2f - Vector2.one; // -1..1
                    float membrane = 0.1f - Mathf.Abs(p.magnitude - 0.82f);
                    float nucleus = 0.32f - (p - new Vector2(0.16f, -0.14f)).magnitude;
                    float alpha = Mathf.Clamp01(Mathf.Max(membrane, nucleus) * Size * 0.5f + 0.5f); // one soft pixel at the edge
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            return texture;
        }
    }
}
