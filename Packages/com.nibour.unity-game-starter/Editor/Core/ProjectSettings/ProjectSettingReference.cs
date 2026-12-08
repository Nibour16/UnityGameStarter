using UnityEditor;
using UnityEngine;

namespace UnityGameStarter.EditorUtilities.ProjectSettings 
{
    public static class ProjectSettingReference
    {
        public static T Get<T>(string key) => (T)Get(key, typeof(T));

        public static object Get(string key, System.Type type)
        {
            if (type == null)
                throw new System.ArgumentException("The input type is not type of a Unity Object", nameof(type));

            return ProjectSettingsDataUtility.Get(key, type);
        }

        public static SettingsProvider Create(string path, string label, System.Action guiHandler)
        {
            return new SettingsProvider(path, SettingsScope.Project)
            {
                label = label,
                guiHandler = _ => guiHandler?.Invoke()
            };
        }

        internal static void Draw<T>(string label, string key)
        {
            Draw(typeof(T), label, key);
        }

        internal static void Draw(System.Type type, string label, string key)
        {
            var current = Get(key, type);
            var result = EditorWindowLibrary.DrawField(label, current, type, false);

            if (!Equals(result, current))
                ProjectSettingsDataUtility.Set(key, result);
        }
    }
}