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
        [SerializeField] private bool xAsFirstIndex = false;

        public const string key = "UnityGameStarter.SpriteBatchRule";

        public Vector2Int CellSize => cellSize;
        public Vector2Int Offset => offset;
        public Vector2Int Padding => padding;
        public Vector2Int CellStep => CellSize + Padding;

        public int GetColumn(Texture2D texture) => texture.GetColumn(cellSize.x, padding.x, offset);
        public int GetRow(Texture2D texture) => texture.GetRow(cellSize.y, padding.y, offset);

        public string GetSpriteID(Texture2D texture, Vector2Int index) => GetSpriteID(texture, index, out _);
        public string GetSpriteID(Texture2D texture, Vector2Int index, out string category) 
        {
            Vector2Int orderedIndex = GetOrderedIndex(index.x, index.y);

            category = $"{texture.name}_{orderedIndex.x}";
            return $"{category}_{orderedIndex.y}";
        }

        public Vector2Int GetSpriteIndex(Texture2D texture, Sprite sprite)
        {
            Rect rect = sprite.rect;

            int column = Mathf.RoundToInt((rect.x - Offset.x) / CellStep.x);
            int row = Mathf.RoundToInt((texture.height - rect.yMax - Offset.y) / CellStep.y);

            return GetOrderedIndex(column, row);
        }

        public Rect GetSpriteRect(Texture2D texture, Vector2Int index)
        {
            return new Rect(Offset.x + index.x * CellStep.x,
                texture.height - Offset.y - CellSize.y - index.y * CellStep.y, CellSize.x, CellSize.y);
        }

        public GUID GetSpriteGUID(Rect rect, SpriteRect[] existingRects)
        {
            foreach (var existing in existingRects)
            {
                if (existing.rect == rect)
                    return existing.spriteID;
            }

            return GUID.Generate();
        }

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

        public List<SpriteRect> GenerateSpriteRects(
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
                    var index = new Vector2Int(column, row);
                    var rect = GetSpriteRect(texture, index);

                    if (ignoreEmptyCells && IsEmptyCell(pixels, texture.width, rect)) continue;

                    result.Add(new SpriteRect
                    {
                        name = GetSpriteID(texture, index),
                        rect = rect,
                        spriteID = GetSpriteGUID(rect, existingRects)
                    });
                }
            }

            return result;
        }

        private Vector2Int GetOrderedIndex(int column, int row)
            => xAsFirstIndex ? new Vector2Int(column, row) : new Vector2Int(row, column);
    }
}