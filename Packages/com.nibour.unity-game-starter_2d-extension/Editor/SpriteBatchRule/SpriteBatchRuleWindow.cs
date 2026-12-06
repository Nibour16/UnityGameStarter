using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityGameStarter.EditorUtilities;

namespace UnityGameStarter.TwoDExtension.EditorUtilities
{
    public class SpriteBatchRuleWindow : EditorWindowWithInputs
    {
        private const string _batchingRule = "Batch Rule";

        protected override string Title => "Sprite Batch Rule Settings Window";

        protected override Dictionary<string, ContentDefinition> Content
        {
            get => new()
            {
                [_batchingRule] = new() { value = null, ValueType = typeof(SpriteBatchRule) }
            };
        }

        protected override Dictionary<string, ButtonDefinition> Buttons
        {
            get => new()
            {
                ["Display Current Rule"] = new() { onClicked = Display },
                ["Proceed"] = new() { onClicked = Process }
            };
        }

        [MenuItem("Tools/Unity Game Starter/Sprite Batch Rule Settings")]
        public static void OpenWindow()
        {
            ShowWindow<SpriteBatchRuleWindow>();
        }

        private void Display(Dictionary<string, ContentDefinition> content) 
        {
            EditorUtility.DisplayDialog("Sprite Batch Rule", SpriteBatchRuleOffer.Rule.name, "OK");
        }

        private void Process(Dictionary<string, ContentDefinition> content) 
        {
            var value = (SpriteBatchRule)content[_batchingRule].value;

            if (!value) 
            {
                EditorUtility.DisplayDialog("Error", "Please enter a valid rule.", "OK");
                return;
            }

            SpriteBatchRuleOffer.Rule = value;
            Close();
            Debug.Log("Succeeded");
        }
    }
}