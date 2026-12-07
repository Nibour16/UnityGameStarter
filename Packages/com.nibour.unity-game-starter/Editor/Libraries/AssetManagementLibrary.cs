using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace UnityGameStarter.EditorUtilities.AssetManagement
{
    public enum FilterType 
    {
        All,
        Assets,
        Packages
    }
    
    public static class AssetManagementLibrary
    {
        public static void EnsureFolder(string folderPath)
        {
            if (CanWriteToFolder(folderPath)) return;

            string parent = Path.GetDirectoryName(folderPath);
            string folderName = Path.GetFileName(folderPath);

            if (!CanWriteToFolder(parent))
                EnsureFolder(parent);

            AssetDatabase.CreateFolder(parent, folderName);
        }

        public static string GetFilterName(FilterType type) => type switch
        {
            FilterType.All => "a:all",
            FilterType.Assets => "a:assets",
            FilterType.Packages => "a:packages",
            _ => throw new ArgumentOutOfRangeException("A filter type is not defined")
        };

        public static string GetAssetPath(this UnityEngine.Object asset)
        {
            if (asset == null || !EditorUtility.IsPersistent(asset)) return null;

            return AssetDatabase.GetAssetPath(asset);
        }

        public static T[] FindAssetsByType<T>(
            FilterType type = FilterType.All, params string[] searchInFolders) where T : UnityEngine.Object
        {
            string filter = $"t:{typeof(T).Name} {GetFilterName(type)}".Trim();

            try
            {
                string[] guids = searchInFolders == null || searchInFolders.Length == 0
                    ? AssetDatabase.FindAssets(filter) : AssetDatabase.FindAssets(filter, searchInFolders);

                return guids.Select(guid => AssetDatabase.LoadAssetAtPath<T>(
                    AssetDatabase.GUIDToAssetPath(guid))).Where(asset => asset != null).ToArray();
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to search assets with filter '{filter}':\n{e}");
                return Array.Empty<T>();
            }
        }

        public static T FindAnyAssetByType<T>(FilterType type = FilterType.All, params string[] searchInFolders) 
            where T : UnityEngine.Object
        {
            var assets = FindAssetsByType<T>(type, searchInFolders);

            if (assets == null || assets.Length <= 0) return null;

            return assets[0];
        }

        public static bool TryFindAssetByType<T>(out T asset, FilterType type = FilterType.All, 
            params string[] searchInFolders) where T : UnityEngine.Object
        {
            asset = FindAnyAssetByType<T>(type, searchInFolders);
            return asset != null;
        }

        public static bool CanWriteToFolder(string folderPath)
        {
            if (string.IsNullOrEmpty(folderPath)) return false;

            folderPath = folderPath.Replace('\\', '/');

            if (!AssetDatabase.IsValidFolder(folderPath)) return false;

            string absolutePath = Path.GetFullPath(folderPath);

            try
            {
                string testFile = Path.Combine(absolutePath, $".write_test_{Guid.NewGuid():N}.tmp");
                using (File.Create(testFile)) { }

                File.Delete(testFile);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}