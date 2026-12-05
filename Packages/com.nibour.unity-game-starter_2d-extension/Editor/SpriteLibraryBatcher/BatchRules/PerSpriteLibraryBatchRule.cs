using System.Collections.Generic;
using UnityEngine;

namespace UnityGameStarter.TwoDExtension.EditorUtilities.SpriteLibraries
{
    //[CreateAssetMenu(fileName = "PerSpriteLibraryBatchRule", 
        //menuName = "Scriptable Objects/Unity Game Starter/Editor/Sprite Library Batch Rule/Per Sprite Library")]
    public class PerSpriteLibraryBatchRule : SpriteLibraryBatchRule
    {
        protected override Dictionary<string, Dictionary<string, Sprite>> GetCategories(
            Texture2D texture, HashSet<Sprite> sprites)
        {
            Dictionary<string, Sprite> labels = new();

            foreach (Sprite sprite in sprites)
            {
                if (sprite == null) continue;

                labels[sprite.name] = sprite;
            }

            return labels.Count == 0? null : 
                new Dictionary<string, Dictionary<string, Sprite>> { [texture.name] = labels };
        }
    }
}