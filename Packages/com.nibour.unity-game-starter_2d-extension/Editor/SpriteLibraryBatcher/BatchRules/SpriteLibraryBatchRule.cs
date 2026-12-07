using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace UnityGameStarter.TwoDExtension.EditorUtilities.SpriteLibraries
{
    public abstract class SpriteLibraryBatchRule : ScriptableObject
    {
        [SerializeField] private string libraryNamePrefix;
        [SerializeField] private string libraryNameSuffix;

        internal bool Validate(Texture2D[] textures, out string error)
        {
            error = null;

            if (textures == null || textures.Length == 0)
            {
                error = "No Texture2D selected.";
                return false;
            }

            foreach (Texture2D texture in textures)
            {
                if (texture == null)
                {
                    error = "Selected textures contain invalid references.";
                    return false;
                }
            }

            return true;
        }

        internal SpriteLibraryCreationData[] GetData(
            Texture2D[] textures, Dictionary<string, HashSet<Sprite>> spriteGroups)
        {
            List<SpriteLibraryCreationData> results = new();

            foreach (Texture2D texture in textures)
            {
                if (texture == null) continue;

                string texturePath = AssetDatabase.GetAssetPath(texture);

                if (!spriteGroups.TryGetValue(texturePath, out HashSet<Sprite> sprites)) continue;

                if (sprites.Count == 0) continue;

                Dictionary<string, Dictionary<string, Sprite>> categories = GetCategories(texture, sprites);

                if (categories == null || categories.Count == 0) continue;

                results.Add(new SpriteLibraryCreationData
                {
                    libraryName = DefineLibraryName(texture),
                    categories = categories
                });
            }

            return results.ToArray();
        }

        private string DefineLibraryName(Texture2D texture) 
        {
            string prefix = "";
            string suffix = "";

            if (libraryNamePrefix != null)
                prefix = libraryNamePrefix + "_";

            if (libraryNameSuffix != null)
                suffix = "_" + libraryNameSuffix;

            return prefix + texture.name + suffix;
        }

        protected internal virtual void DrawSettings() { }

        protected abstract Dictionary<string, Dictionary<string, Sprite>> GetCategories(
            Texture2D texture, HashSet<Sprite> sprites);
    }
}
