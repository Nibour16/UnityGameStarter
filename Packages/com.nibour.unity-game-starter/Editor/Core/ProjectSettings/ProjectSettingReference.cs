using UnityEditor;
using UnityEngine;

namespace UnityGameStarter.EditorUtilities.ProjectSettings 
{
    public static class ProjectSettingReference
    {
        public static T Get<T>(string key) where T : Object => (T)Get(key, typeof(T));

        public static Object Get(string key, System.Type type)
        {
            if (!typeof(Object).IsAssignableFrom(type))
                throw new System.ArgumentException($"The input type {type} is not type of a Unity Object");
            
            string guid = EditorPrefs.GetString(key, string.Empty);

            if (string.IsNullOrEmpty(guid)) return null;

            string path = AssetDatabase.GUIDToAssetPath(guid);

            if (string.IsNullOrEmpty(path)) return null;

            return AssetDatabase.LoadAssetAtPath(path, type);
        }

        public static SettingsProvider Create(string path, string label, System.Action guiHandler)
        {
            return new SettingsProvider(path, SettingsScope.Project)
            {
                label = label,
                guiHandler = _ => guiHandler?.Invoke()
            };
        }

        internal static void Draw<T>(
            string path, string label, string key, bool deleteKeyIfValueNull = false) where T : Object
        {
            Draw(typeof(T), path, label, key, deleteKeyIfValueNull);
        }

        internal static void Draw(
            System.Type type, string path, string label, string key, bool deleteKeyIfValueNull = false)
        {
            var current = Get(key, type);
            var result = EditorGUILayout.ObjectField(
                label, current, type, false);

            if (result != current)
                Set(key, result);
        }

        private static void Set(string key, Object value, bool deleteKeyIfValueNull = false)
        {
            if (value == null && deleteKeyIfValueNull)
            {
                EditorPrefs.DeleteKey(key);
                return;
            }

            string path = AssetDatabase.GetAssetPath(value);
            string valueName = value ? value.name : "null";

            if (string.IsNullOrEmpty(path))
                throw new System.ArgumentException(
                    $"The input value {valueName} cannot be assigned for the key {key}");

            string guid = AssetDatabase.AssetPathToGUID(path);

            if (string.IsNullOrEmpty(guid)) return;

            EditorPrefs.SetString(key, guid);
        }
    }
}