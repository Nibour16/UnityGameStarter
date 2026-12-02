using System.Collections.Generic;
using UnityEngine;

namespace UnityGameStarter.TwoDExtension.EditorUtilities
{
    [System.Serializable]
    public abstract class SpriteLibraryCategoryRule
    {
        public virtual bool Validate(Texture2D[] textures, out string error)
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

        internal void DrawSettings() => HandleSettingsDrawing();
        protected virtual void HandleSettingsDrawing() { }

        internal SpriteLibraryCreationData[] GetData(
            Texture2D[] textures, Dictionary<string, HashSet<Sprite>> spriteGroups) 
            => Process(textures, spriteGroups);

        protected abstract SpriteLibraryCreationData[] Process(
            Texture2D[] textures, Dictionary<string, HashSet<Sprite>> spriteGroups);
    }
}
