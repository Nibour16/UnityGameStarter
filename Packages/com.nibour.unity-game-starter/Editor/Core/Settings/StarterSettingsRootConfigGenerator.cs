using UnityGameStarter.EditorUtilities.Config;
using UnityGameStarter.EditorUtilities.ProjectSettings;
using UnityGameStarter.StarterSettings;

namespace UnityGameStarter.EditorUtilities.StarterSettings
{
    public static class StarterSettingsRootConfigGenerator
    {
        public static void Sync()
        {
            var root = ProjectSettingReference<StarterSettingsRoot>.Get("UnityGameStarter.SettingsRoot");

            if (!root) return;
            
            ConfigEditorLibrary.BootstrapConfig<StarterSettingsRootConfig>(
                "StarterSettingsRootConfig", config => config.SetConfig(root));
        }
    }
}