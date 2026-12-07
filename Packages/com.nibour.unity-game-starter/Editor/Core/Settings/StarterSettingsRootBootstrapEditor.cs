using UnityEditor;
using UnityGameStarter.EditorUtilities.BuildCore;

namespace UnityGameStarter.EditorUtilities.StarterSettings
{
    #if UNITY_EDITOR
    [InitializeOnLoad]
    static class StarterSettingsRootBootstrapEditor
    {
        static StarterSettingsRootBootstrapEditor()
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        [GameStarterBuild(GameStarterBuildPhase.Prebake, -500)]
        private static void BakeStarterSettingsForBuild() => BakeStarterSettings();

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingEditMode)
                BakeStarterSettings();
        }

        private static void BakeStarterSettings() => StarterSettingsRootConfigGenerator.Sync();
    }
    #endif
}
