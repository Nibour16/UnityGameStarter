using System.IO;
using UnityEditor;
using UnityEngine;
using UnityGameStarter.CommonData;
using UnityGameStarter.EditorUtilities.AssetManagement;

namespace UnityGameStarter.EditorUtilities.ProjectSettings
{
    [System.Serializable]
    public class SettingsReference
    {
        [SerializeField, HideInInspector] internal string key;
        [SerializeField, HideInInspector] internal SerializableValue value;
    }

    static class ProjectSettingsDataUtility
    {
        private const string _assetPath = 
            "Assets/GameStarterTemplates/Resources/ProjectSettings/ProjectSettingsData.asset";

        private static ProjectSettingsData _instance;

        private static ProjectSettingsData Instance
        {
            get
            {
                if (_instance == null)
                    _instance = Load();

                return _instance;
            }
        }

        private static ProjectSettingsData Load()
        {
            var settings = AssetDatabase.LoadAssetAtPath<ProjectSettingsData>(_assetPath);

            if (settings != null) return settings;

            var directory = Path.GetDirectoryName(_assetPath).Replace('\\', '/');
            AssetManagementLibrary.EnsureFolder(directory);

            settings = ScriptableObject.CreateInstance<ProjectSettingsData>();
            AssetDatabase.CreateAsset(settings, _assetPath);
            AssetDatabase.SaveAssets();

            return settings;
        }

        internal static object Get(string key, System.Type type)
        {
            var settings = Instance;

            if (settings == null) return null;

            var value = settings.Get(key, type);
            return value != null && type.IsInstanceOfType(value)? value : null;
        }

        internal static void Set(string key, object value)
        {
            var settings = Instance;

            if (settings == null)
                throw new System.InvalidOperationException(
                    "Project Settings Data could not be loaded.");

            Undo.RecordObject(settings, "Modify Project Settings");
            settings.Set(key, value);
            EditorUtility.SetDirty(settings);
        }

        internal static void Remove(string key)
        {
            var settings = Instance;

            if (settings == null) return;

            Undo.RecordObject(settings, "Remove Project Settings");
            settings.Remove(key);
            EditorUtility.SetDirty(settings);
        }
    }
}