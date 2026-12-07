using System;
using UnityEditor;
using UnityGameStarter.EditorUtilities.ProjectSettings;

namespace UnityGameStarter.TwoDExtension.EditorUtilities
{
    public class SpriteBatchRuleOffer : IProjectSettingsProvider
    {
        private static SpriteBatchRule _rule;
        private static SpriteBatchRuleOffer _instance;

        public static SpriteBatchRule Rule 
        {
            get 
            {
                if (_rule) return _rule;

                _rule = ProjectSettingReference.Get<SpriteBatchRule>(SpriteBatchRule.key);

                if (!_rule)
                    throw new ArgumentNullException("Rule is not defined");

                return _rule;
            }
        }

        public Type SettingsType => typeof(SpriteBatchRule);
        public string Path => "";
        public string Label => "Sprite Batch Rule";
        public string Key => SpriteBatchRule.key;

        [InitializeOnLoadMethod]
        private static void Register()
        {
            _instance ??= new SpriteBatchRuleOffer();
            ProjectSettingsRegister.Register(_instance);
        }
    }
}