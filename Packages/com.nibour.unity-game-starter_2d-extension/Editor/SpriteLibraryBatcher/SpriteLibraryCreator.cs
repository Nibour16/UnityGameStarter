using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;

using UnityEngine;
using UnityEngine.U2D.Animation;
using UnityEditor.U2D.Animation;

namespace UnityGameStarter.TwoDExtension.EditorUtilities
{
    static class SpriteLibraryCreator
    {
        private static string GetLibraryAssetName(string path) =>
            $"{Path.GetFileNameWithoutExtension(path)}_SpriteLibrary";

        internal static void Create(SpriteLibraryCreationData[] creationData)
        {
            if (creationData == null || creationData.Length == 0) return;

            string lastCreatedPath = null;

            foreach (var data in creationData)
            {
                if (data.categories.Count <= 0) continue;

                string path = CreateSpriteLibrary(data);

                if (!string.IsNullOrEmpty(path))
                    lastCreatedPath = path;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            if (string.IsNullOrEmpty(lastCreatedPath)) return;

            Object createdAsset = AssetDatabase.LoadAssetAtPath<Object>(lastCreatedPath);

            if (createdAsset == null) return;

            EditorGUIUtility.PingObject(createdAsset);
            Selection.activeObject = createdAsset;
        }

        internal static bool ValidateConvertToSpriteLibrary()
            => GetSelectedSpriteGroups().Count > 0;


        private static string CreateSpriteLibrary(SpriteLibraryCreationData creationData)
        {
            if (string.IsNullOrEmpty(creationData.libraryName) || string.IsNullOrEmpty(creationData.directory) 
                || creationData.categories == null || creationData.categories.Count == 0)
            {
                Debug.LogError("Invalid Sprite Library creation data.");
                return null;
            }

            string directory = creationData.directory.Replace('\\', '/');

            if (!directory.StartsWith("Assets/") && directory != "Assets")
            {
                Debug.LogError($"Invalid asset directory: {directory}");
                return null;
            }

            string sourceAssetPath = AssetDatabase.GenerateUniqueAssetPath(
                $"{directory}/{creationData.libraryName}.spriteLib");

            string mainLibraryPath = creationData.mainLibrary != null
                ? AssetDatabase.GetAssetPath(creationData.mainLibrary) : null;

            if (creationData.mainLibrary != null && string.IsNullOrEmpty(mainLibraryPath))
            {
                Debug.LogError("Invalid Main Library asset.");
                return null;
            }

            SpriteLibraryAsset library = ScriptableObject.CreateInstance<SpriteLibraryAsset>();

            try
            {
                foreach (var category in creationData.categories)
                {
                    if (string.IsNullOrEmpty(category.Key) || category.Value == null) continue;

                    foreach (var entry in category.Value)
                    {
                        if (entry.Value == null || string.IsNullOrEmpty(entry.Key)) continue;

                        library.AddCategoryLabel(entry.Value, category.Key, entry.Key);
                    }
                }

                return SpriteLibrarySourceAssetFactory.SaveAsSourceAsset(library, sourceAssetPath, mainLibraryPath);
            }
            catch (System.Exception exception)
            {
                Debug.LogException(exception);
                return null;
            }
            finally
            {
                Object.DestroyImmediate(library);
            }
        }

        private static Dictionary<string, HashSet<Sprite>> GetSelectedSpriteGroups()
        {
            Dictionary<string, HashSet<Sprite>> groups = new();

            foreach (Object obj in Selection.objects)
            {
                if (obj is Texture2D texture)
                {
                    string path = AssetDatabase.GetAssetPath(texture);

                    foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(path))
                    {
                        if (asset is Sprite sprite)
                            AddSprite(groups, path, sprite);
                    }
                }
                else if (obj is Sprite sprite)
                {
                    string path = AssetDatabase.GetAssetPath(sprite);
                    AddSprite(groups, path, sprite);
                }
            }

            return groups;
        }

        private static void AddSprite(Dictionary<string, HashSet<Sprite>> groups, string path, Sprite sprite)
        {
            if (!groups.TryGetValue(path, out HashSet<Sprite> sprites))
            {
                sprites = new HashSet<Sprite>();
                groups.Add(path, sprites);
            }

            sprites.Add(sprite);
        }
    }
}