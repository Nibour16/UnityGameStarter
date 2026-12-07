using System.Collections.Generic;
using UnityEditor;

namespace UnityGameStarter.EditorUtilities.ProjectSettings
{
    public interface IProjectSettingsProvider
    {
        System.Type SettingsType { get; }
        string Path { get; }
        string Label { get; }
        string Key { get; }
    }

    public static class ProjectSettingsRegister
    {
        private static readonly List<IProjectSettingsProvider> _settingsList = new();
        private const string _header = "Unity Game Starter";

        [SettingsProvider]
        public static SettingsProvider ProvideSettings() 
        {
            return ProjectSettingReference.Create($"Project/{_header}", _header, () =>
            {
                foreach (var settings in _settingsList)
                    Create(settings);
            });
        }

        public static void Register(IProjectSettingsProvider provider)
        {
            if (!_settingsList.Contains(provider))
                _settingsList.Add(provider);
        }

        public static void Unregister(IProjectSettingsProvider settings)
        {
            _settingsList.Remove(settings);
        }

        public static void Create(IProjectSettingsProvider settings) 
        {
            ProjectSettingReference.Draw(settings.SettingsType,
                $"Project/{_header}/{settings.Path}", settings.Label, settings.Key);
        }
    }
}