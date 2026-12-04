using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityGameStarter.EditorUtilities;
using UnityGameStarter.EditorUtilities.Creator;

namespace UnityGameStarter.TwoDExtension.EditorUtilities
{
    public class SpriteLibraryCreatorWindow : CreatorWindow
    {
        private const string _categoryRule = "Category Rule";
        private const string _directory = "Directory Folder";

        private readonly Vector2 _drawArea = new(0, 50);
        private readonly List<Texture2D> _textures = new();

        protected override string Title => "Sprite Library Creator";
        protected override float VerticalSpace => 10f;
        protected override Vector2 MinimumWindowSize => new(350f, 200f);

        protected override Dictionary<string, ContentDefinition> Content
        {
            get => new()
            {
                {
                    _categoryRule,
                    new ContentDefinition()
                    {
                        value = null,
                        ValueType = typeof(SpriteLibraryBatchRule)
                    }
                },
                {
                    _directory,
                    new ContentDefinition()
                    {
                        value = null,
                        ValueType = typeof(DefaultAsset)
                    }
                }
            };
        }

        protected override void OnDrawContent()
        {
            if (Content[_categoryRule].value is SpriteLibraryBatchRule rule)
            {
                rule.DrawSettings();
                GUILayout.Space(VerticalSpace);
            }

            EditorWindowLibrary.DrawList<Texture2D, TextureImporter>(_textures, _drawArea, "Texture");
            GUILayout.Space(VerticalSpace);

            base.OnDrawContent();
        }

        protected override void OnCreate(Dictionary<string, ContentDefinition> content)
        {
            if (content[_categoryRule].value is not SpriteLibraryBatchRule rule)
            {
                Debug.LogError("No Category Rule selected.");
                return;
            }

            DefaultAsset directoryAsset = content[_directory].value as DefaultAsset;
            string directory = directoryAsset != null? AssetDatabase.GetAssetPath(directoryAsset) : "Assets";

            Texture2D[] textures = _textures.ToArray();
            Dictionary<string, HashSet<Sprite>> spriteGroups = CollectSpriteGroups(textures);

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

        private Dictionary<string, HashSet<Sprite>> CollectSpriteGroups(Texture2D[] textures)
        {
            Dictionary<string, HashSet<Sprite>> spriteGroups = new();

            foreach (Texture2D texture in textures)
            {
                if (texture == null) continue;

                string path = AssetDatabase.GetAssetPath(texture);
                if (string.IsNullOrEmpty(path)) continue;

                HashSet<Sprite> sprites = new();

                foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(path))
                {
                    if (asset is Sprite sprite)
                        sprites.Add(sprite);
                }

                spriteGroups[path] = sprites;
            }

            return spriteGroups;
        }

        [MenuItem("Tools/Unity Game Starter/Sprite Library Creator")]
        private static void OpenWindow()
        {
            ShowWindow<SpriteLibraryCreatorWindow>();
        }
    }
}
