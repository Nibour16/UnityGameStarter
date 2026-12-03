using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityGameStarter.EditorUtilities;
using UnityGameStarter.EditorUtilities.Creator;

namespace UnityGameStarter.TwoDExtension.EditorUtilities
{
    public class SpriteLibraryCreatorWindow : CreatorWindow
    {
        protected override string Title => "Sprite Library Creator";
        protected override float VerticalSpace => 10f;
        protected override Vector2 MinimumWindowSize => new(350f, 200f);

        protected override Dictionary<string, ContentDefinition> Content()
        {
            return new()
            {
                {
                    "Category Rule",
                    new ContentDefinition()
                    {
                        value = null,
                        ValueType = typeof(SpriteLibraryBatchRule)
                    }
                },

                {
                    "Directory",
                    new ContentDefinition()
                    {
                        value = null,
                        ValueType = typeof(DefaultAsset)
                    }
                }
            };
        }

        protected override void OnCreate(Dictionary<string, ContentDefinition> content)
        {
            if (content["Category Rule"].value is not SpriteLibraryBatchRule rule)
            {
                Debug.LogError("No Category Rule selected.");
                return;
            }

            DefaultAsset directoryAsset = content["Directory"].value as DefaultAsset;
            string directory = directoryAsset != null? AssetDatabase.GetAssetPath(directoryAsset) : "Assets";

            Texture2D[] textures = null;
            Dictionary<string, HashSet<Sprite>> spriteGroups = new();

            if (!rule.Validate(textures, out string error))
            {
                Debug.LogError(error);
                return;
            }

            SpriteLibraryCreationData[] creationData = rule.GetData(textures, spriteGroups);

            if (creationData == null || creationData.Length == 0) return;

            for( int i = 0; i < creationData.Length; i++)
            {
                if (string.IsNullOrEmpty(creationData[i].directory))
                    creationData[i].directory = directory;
            }

            SpriteLibraryCreator.Create(creationData);
        }

        [MenuItem("Tools/Unity Game Starter/Sprite Library Creator")]
        private static void OpenWindow()
        {
            ShowWindow<SpriteLibraryCreatorWindow>();
        }
    }
}
