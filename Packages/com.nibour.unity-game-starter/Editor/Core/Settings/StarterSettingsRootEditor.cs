using UnityEditor;
using UnityGameStarter.EditorUtilities.ProjectSettings;
using UnityGameStarter.StarterSettings;

namespace UnityGameStarter.EditorUtilities.StarterSettings
{
    class StarterSettingsRootEditor : IProjectSettingsProvider
    {
        private static StarterSettingsRootEditor _instance;

        public System.Type SettingsType => typeof(StarterSettingsRoot);
        public string Path => "";
        public string Label => "Settings Root";
        public string Key => StarterSettingsRoot.key;

        [InitializeOnLoadMethod]
        private static void Register()
        {
            _instance ??= new StarterSettingsRootEditor();
            ProjectSettingsRegister.Register(_instance);
        }
    }
}