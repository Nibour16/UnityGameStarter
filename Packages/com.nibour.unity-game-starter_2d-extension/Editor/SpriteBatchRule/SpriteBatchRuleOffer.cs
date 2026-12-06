using UnityEditor;
using UnityGameStarter.EditorUtilities;
using UnityGameStarter.EditorUtilities.AssetManagement;

namespace UnityGameStarter.TwoDExtension.EditorUtilities
{
    public static class SpriteBatchRuleOffer
    {
        private static SpriteBatchRule _rule;

        public static SpriteBatchRule Rule 
        {
            get 
            {
                if (_rule) return _rule;

                return _rule = AssetManagementLibrary.FindAnyAssetByType<SpriteBatchRule>();
            }

            internal set => _rule = value;
        }

        public static bool RuleValid
        {
            get
            {
                if (Rule) return true;

                EditorUtility.DisplayDialog("Error", "The sprite batch rule is not defined.", "OK");
                EditorWindowWithInputs.ShowWindow<SpriteBatchRuleWindow>();

                return false;
            }
        }
    }
}