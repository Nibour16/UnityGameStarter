using UnityEngine;

namespace UnityGameStarter.TwoDExtension
{
    public static class Texture2DLibrary
    {
        public static Vector2Int AvailableTextureSize(this Texture2D texture, Vector2Int offset)
            => new(texture.width - offset.x, texture.height + offset.y);

        public static int GetColumn(this Texture2D texture, int cellSize, int padding, Vector2Int offset)
        {
            var availableSize = AvailableTextureSize(texture, offset).x;
            return (availableSize + padding) / (cellSize + padding);
        }

        public static int GetRow(this Texture2D texture, int cellSize, int padding, Vector2Int offset)
        {
            var availableSize = AvailableTextureSize(texture, offset).y;
            return (availableSize + padding) / (cellSize + padding);
        }
    }
}
