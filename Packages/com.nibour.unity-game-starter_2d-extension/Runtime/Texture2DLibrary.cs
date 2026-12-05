using UnityEngine;

namespace UnityGameStarter.TwoDExtension
{
    public static class Texture2DLibrary
    {
        public static Vector2Int AvailableTextureSize(this Texture2D texture, Vector2Int offset)
            => new(texture.width - offset.x, texture.height + offset.y);

        public static int GetColumn(this Texture2D texture, Vector2Int offset, Vector2Int padding, int cellStep)
        {
            var availableSize = AvailableTextureSize(texture, offset).x;
            return (availableSize + padding.x) / cellStep;
        }

        public static int GetRow(this Texture2D texture, Vector2Int offset, Vector2Int padding, int cellStep)
        {
            var availableSize = AvailableTextureSize(texture, offset).y;
            return (availableSize + padding.y) / cellStep;
        }
    }
}
