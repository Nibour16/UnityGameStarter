using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.U2D.Animation;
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
                        value = (SpriteLibraryCategoryRule)null
                    }
                },
                
                {
                    "Directory",
                    new ContentDefinition()
                    {
                        value = (DefaultAsset)null
                    }
                }
            };
        }

        protected override void OnCreate(Dictionary<string, ContentDefinition> content)
        {
            if (content["Category Rule"].value is not SpriteLibraryCategoryRule rule)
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
    }
}
