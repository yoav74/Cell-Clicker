using CellClicker.Core;
using UnityEditor;
using UnityEngine;

namespace CellClicker.EditorTools
{
    /// <summary>Creates the Rewarded Ad settings asset once; later Inspector tweaks are never overwritten.</summary>
    public static class RewardedAdDefaults
    {
        private const string Path = ProjectPaths.Data + "/Rewarded Ad.asset";

        public static RewardedAdSettings GetOrCreate()
        {
            var settings = AssetDatabase.LoadAssetAtPath<RewardedAdSettings>(Path);
            if (settings != null) return settings;

            ProjectPaths.EnsureFolder(ProjectPaths.Data);
            settings = ScriptableObject.CreateInstance<RewardedAdSettings>();
            AssetDatabase.CreateAsset(settings, Path);
            AssetDatabase.SaveAssets();
            return settings;
        }
    }
}
