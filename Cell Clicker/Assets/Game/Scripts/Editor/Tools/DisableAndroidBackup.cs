#if UNITY_ANDROID
using System.IO;
using System.Xml;
using UnityEditor.Android;
using UnityEngine;

namespace CellClicker.EditorTools
{
    /// <summary>
    /// Turns off Android Auto Backup in every build. With it on, Android restores an old save.json after a
    /// reinstall, which brings a deleted save back and then beats the empty cloud copy in the conflict rule.
    /// The cloud save (and the account) is the game's backup.
    /// </summary>
    public class DisableAndroidBackup : IPostGenerateGradleAndroidProject
    {
        private const string AndroidNamespace = "http://schemas.android.com/apk/res/android";

        public int callbackOrder => 0;

        // path = the generated unityLibrary module; its <application> attributes merge into the app's manifest.
        public void OnPostGenerateGradleAndroidProject(string path)
        {
            string manifestPath = Path.Combine(path, "src", "main", "AndroidManifest.xml");
            var manifest = new XmlDocument();
            manifest.Load(manifestPath);

            if (manifest.SelectSingleNode("/manifest/application") is not XmlElement application)
            {
                Debug.LogError($"Cell Clicker: no <application> in {manifestPath}, Android backup stays on");
                return;
            }

            application.SetAttribute("allowBackup", AndroidNamespace, "false");
            manifest.Save(manifestPath);
        }
    }
}
#endif
