using UnityEditor;

namespace UnityGameStarter.EditorUtilities.Config 
{
    using UnityEngine;
    using UnityGameStarter.Config;
    using UnityGameStarter.EditorUtilities.AssetManagement;

    public static class ConfigEditorLibrary
    {
        public static void EnsureBootstrapFolder(string customFolderPath = "")
        {
            if (!string.IsNullOrEmpty(customFolderPath)) 
            {
                AssetManagementLibrary.EnsureFolder(customFolderPath);
                return;
            }
            
            string folder = $"{ConfigLibrary.BootstrapRootFolder}/{ConfigLibrary.BootstrapConfigFolder}";

            if (!AssetDatabase.IsValidFolder(folder))
                AssetManagementLibrary.EnsureFolder(folder);
        }

        public static T BootstrapConfig<T>(string configName, System.Action<T> onSync,
            string customFolderPath = "", bool overrideRoot = false) where T : ScriptableObject 
        {
            EnsureBootstrapFolder(customFolderPath);

            string path = ConfigLibrary.GetBootstrapAssetPath(configName, customFolderPath, overrideRoot);
            T config = AssetDatabase.LoadAssetAtPath<T>(path);

            if (!config)
            {
                config = ScriptableObject.CreateInstance<T>();
                onSync?.Invoke(config);
                AssetDatabase.CreateAsset(config, path);
            }
            else
            {
                onSync?.Invoke(config);
                EditorUtility.SetDirty(config);
            }

            AssetDatabase.SaveAssets();
            return config;
        }
    }
}