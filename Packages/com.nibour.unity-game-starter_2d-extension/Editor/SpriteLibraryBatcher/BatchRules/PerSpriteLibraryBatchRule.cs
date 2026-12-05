using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace UnityGameStarter.TwoDExtension.EditorUtilities
{
    //[CreateAssetMenu(fileName = "PerSpriteLibraryBatchRule", 
        //menuName = "Scriptable Objects/Unity Game Starter/Editor/Sprite Library Batch Rule/Per Sprite Library")]
    public class PerSpriteLibraryBatchRule : SpriteLibraryBatchRule
    {
        protected internal override SpriteLibraryCreationData[] GetData(
            Texture2D[] textures, Dictionary<string, HashSet<Sprite>> spriteGroups)
        {
            List<SpriteLibraryCreationData> results = new();

            foreach (Texture2D texture in textures)
            {
                if (texture == null) continue;

                string texturePath = AssetDatabase.GetAssetPath(texture);

                if (!spriteGroups.TryGetValue(texturePath, out HashSet<Sprite> sprites)) continue;

                if (sprites.Count == 0) continue;

                Dictionary<string, Dictionary<string, Sprite>> categories = new();
                Dictionary<string, Sprite> labels = new();

                foreach (Sprite sprite in sprites)
                {
                    if (sprite == null) continue;

                    labels[sprite.name] = sprite;
                }

                if (labels.Count == 0) continue;

                categories.Add(texture.name, labels);

                results.Add(new SpriteLibraryCreationData
                {
                    libraryName = texture.name,
                    categories = categories
                });
            }

            return results.ToArray();
        }
    }
}