using System.Collections.Generic;
using UnityEditor;

using UnityEngine;
using UnityEngine.U2D.Animation;
using UnityEditor.U2D.Animation;

namespace UnityGameStarter.TwoDExtension.EditorUtilities
{
    static class SpriteLibraryCreator
    {
        internal static void Create(SpriteLibraryCreationData[] creationData)
        {
            if (creationData == null || creationData.Length <= 0) return;

            string lastCreatedPath = null;

            foreach (var data in creationData)
            {
                if (data.categories == null || data.categories.Count <= 0) continue;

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

        private static string CreateSpriteLibrary(SpriteLibraryCreationData creationData)
        {
            if (string.IsNullOrEmpty(creationData.libraryName) || string.IsNullOrEmpty(creationData.directory) 
                || creationData.categories == null || creationData.categories.Count == 0)
            {
                Debug.LogError("Invalid Sprite Library creation data.");
                return null;
            }

            string directory = creationData.directory.Replace('\\', '/');

            if (!AssetDatabase.IsValidFolder(directory))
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
    }
}