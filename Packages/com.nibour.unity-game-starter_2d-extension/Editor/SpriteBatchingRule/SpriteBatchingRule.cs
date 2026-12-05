using UnityEngine;

namespace UnityGameStarter.TwoDExtension.EditorUtilities
{
    public abstract class SpriteBatchingRule : ScriptableObject
    {
        public string GetSpriteName(Texture2D texture, Vector2Int index) 
            => GetSpriteName(texture, index, out _);

        public abstract string GetSpriteName(Texture2D texture, Vector2Int index, out string category);
    }
}
