using UnityEngine;
using UnityGameStarter.CommonData;

namespace UnityGameStarter.TwoDExtension.EditorUtilities
{
    [CreateAssetMenu(fileName = "DefaultSpriteBatchRule", menuName = SOMenuPathData.editor + "/Sprite Batch Rule")]
    public class SpriteBatchRule : ScriptableObject
    {
        [SerializeField] private Vector2Int cellSize = new (32, 32);
        [SerializeField] private Vector2Int offset;
        [SerializeField] private Vector2Int padding;

        public Vector2Int CellSize => cellSize;
        public Vector2Int Offset => offset;
        public Vector2Int Padding => padding;
        public Vector2Int CellStep => CellSize + Padding;

        public int GetColumn(Texture2D texture) => texture.GetColumn(cellSize.x, padding.x, offset);
        public int GetRow(Texture2D texture) => texture.GetRow(cellSize.y, padding.y, offset);

        public string GetSpriteID(Texture2D texture) => GetSpriteID(texture, out _);
        public string GetSpriteID(Texture2D texture, out string category) 
        {
            category = $"{texture.name}_{GetRow(texture)}";
            return $"{category}_{GetColumn(texture)}";
        }
    }
}