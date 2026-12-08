using System;
using System.Collections.Generic;
using UnityEditor;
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

        [SerializeField] private string prefix;
        [SerializeField] private bool xAsCategory= false;

        public const string key = "UnityGameStarter.SpriteBatchRule";

        public Vector2Int CellSize => cellSize;
        public Vector2Int Offset => offset;
        public Vector2Int Padding => padding;
        public Vector2Int CellStep => CellSize + Padding;

        public int GetColumn(Texture2D texture) => texture.GetColumn(cellSize.x, padding.x, offset);
        public int GetRow(Texture2D texture) => texture.GetRow(cellSize.y, padding.y, offset);

        #region ID
        public string GetSpriteIDTag(Vector2Int id) => GetSpriteIDTag(id, out _);
        public string GetSpriteIDTag(Vector2Int id, out string category) 
        {
            category = prefix != null? $"{prefix}_{id.x}" : id.x.ToString();
            return $"({category}, {id.y})";
        }

        public Vector2Int GetSpriteID(Texture2D texture, Sprite sprite)
        {
            Rect rect = sprite.rect;

            int column = Mathf.RoundToInt((rect.x - Offset.x) / CellStep.x);
            int row = Mathf.RoundToInt((texture.height - rect.yMax - Offset.y) / CellStep.y);

            return GetOrderedSpriteID(column, row);
        }

        private Vector2Int GetOrderedSpriteID(int column, int row)
            => xAsCategory ? new Vector2Int(column, row) : new Vector2Int(row, column);

        private Vector2Int GetOrderedSpriteID(Vector2Int id) => GetOrderedSpriteID(id.x, id.y);
        #endregion

        #region Validation
        public void Validate(Texture2D texture)
        {
            if (texture == null)
                throw new ArgumentNullException(nameof(texture));

            if (CellSize.x <= 0 || CellSize.y <= 0)
                throw new ArgumentException("Cell size must be greater than zero.");

            if (Offset.x < 0 || Offset.y < 0)
                throw new ArgumentException("Offset cannot be negative.");

            if (Padding.x < 0 || Padding.y < 0)
                throw new ArgumentException("Padding cannot be negative.");

            if (Offset.x >= texture.width || Offset.y >= texture.height)
                throw new ArgumentException("Offset is outside the texture bounds.");

            if (texture.width - Offset.x < CellSize.x || texture.height - Offset.y < CellSize.y)
                throw new ArgumentException("Texture does not contain a complete cell.");
        }

        public bool IsEmptyCell(Color32[] pixels, int textureWidth, Rect rect)
        {
            int xMin = (int)rect.x;
            int yMin = (int)rect.y;
            int xMax = xMin + (int)rect.width;
            int yMax = yMin + (int)rect.height;

            for (int y = yMin; y < yMax; y++)
            {
                for (int x = xMin; x < xMax; x++)
                {
                    int index = y * textureWidth + x;

                    if (pixels[index].a > 0) return false;
                }
            }

            return true;
        }
        #endregion

        #region Generation
        internal List<SpriteRect> GenerateSpriteRects(
            Texture2D texture, SpriteRect[] existingRects, bool ignoreEmptyCells = true)
        {
            if (ignoreEmptyCells && !texture.isReadable)
                throw new InvalidOperationException($"Texture is not readable: {texture.name}");

            Validate(texture);

            var result = new List<SpriteRect>();

            int columns = GetColumn(texture);
            int rows = GetRow(texture);

            var pixels = ignoreEmptyCells ? texture.GetPixels32() : null;

            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    var id = new Vector2Int(column, row);
                    var rect = GetSpriteRect(texture, id);

                    if (ignoreEmptyCells && IsEmptyCell(pixels, texture.width, rect)) continue;

                    result.Add(new SpriteRect
                    {
                        name = GetSpriteIDTag(GetOrderedSpriteID(id)),
                        rect = rect,
                        spriteID = GetSpriteGUID(rect, existingRects)
                    });
                }
            }

            return result;
        }

        private Rect GetSpriteRect(Texture2D texture, Vector2Int id)
        {
            return new Rect(Offset.x + id.x * CellStep.x,
                texture.height - Offset.y - CellSize.y - id.y * CellStep.y, CellSize.x, CellSize.y);
        }

        private GUID GetSpriteGUID(Rect rect, SpriteRect[] existingRects)
        {
            foreach (var existing in existingRects)
            {
                if (existing.rect == rect)
                    return existing.spriteID;
            }

            return GUID.Generate();
        }
        #endregion
    }
}