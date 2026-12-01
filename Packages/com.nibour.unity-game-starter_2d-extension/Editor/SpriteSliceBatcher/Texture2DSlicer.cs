using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEditor.U2D.Sprites;

namespace UnityGameStarter.TwoDExtension.EditorUtilities
{
    class Texture2DSlicer
    {
        private readonly SpriteSliceBatchSettings _settings;

        internal Texture2DSlicer(SpriteSliceBatchSettings settings)
        {
            _settings = settings;
        }

        internal void Process(Texture2D texture)
        {
            if (!IsValid(texture)) return;

            var factory = new SpriteDataProviderFactories();
            factory.Init();

            var dataProvider = factory.GetSpriteEditorDataProviderFromObject(texture) 
                ?? throw new InvalidOperationException($"Cannot get Sprite Data Provider: {texture.name}");

            dataProvider.InitSpriteEditorDataProvider();
            var importer = dataProvider.targetObject as TextureImporter;

            if (importer == null)
                throw new InvalidOperationException($"TextureImporter not found: {texture.name}");

            importer.spriteImportMode = SpriteImportMode.Multiple;

            var spriteRects = GenerateSpriteRects(texture, dataProvider.GetSpriteRects());

            // Update SpriteRect data.
            dataProvider.SetSpriteRects(spriteRects.ToArray());

            // Update Sprite name and File ID mapping.
            var nameFileIdProvider = dataProvider.GetDataProvider<ISpriteNameFileIdDataProvider>() 
                ?? throw new InvalidOperationException("ISpriteNameFileIdDataProvider is not supported.");

            var nameFileIdPairs = new List<SpriteNameFileIdPair>();

            foreach (var spriteRect in spriteRects)
                nameFileIdPairs.Add(new SpriteNameFileIdPair(spriteRect.name, spriteRect.spriteID));

            nameFileIdProvider.SetNameFileIdPairs(nameFileIdPairs.ToArray());

            dataProvider.Apply();
            importer.SaveAndReimport();
        }

        private bool IsValid(Texture2D texture)
        {
            if (texture == null)
                throw new ArgumentNullException(nameof(texture));

            if (_settings == null)
                throw new ArgumentNullException(nameof(_settings));

            if (_settings.cellSize.x <= 0 || _settings.cellSize.y <= 0)
                throw new ArgumentException("Cell size must be greater than zero.");

            if (_settings.offset.x < 0 || _settings.offset.y < 0)
                throw new ArgumentException("Offset cannot be negative.");

            if (_settings.padding.x < 0 || _settings.padding.y < 0)
                throw new ArgumentException("Padding cannot be negative.");

            if (_settings.offset.x >= texture.width || _settings.offset.y >= texture.height)
                throw new ArgumentException("Offset is outside the texture bounds.");

            if (texture.width - _settings.offset.x < _settings.cellSize.x ||
                texture.height - _settings.offset.y < _settings.cellSize.y)
            {
                throw new ArgumentException("Texture does not contain a complete cell.");
            }

            return true;
        }

        private List<SpriteRect> GenerateSpriteRects(Texture2D texture, SpriteRect[] existingRects)
        {
            bool ignoreEmptyCells = _settings.ignoreEmptyCells;

            if (ignoreEmptyCells && !texture.isReadable)
                throw new InvalidOperationException($"Texture is not readable: {texture.name}");

            var result = new List<SpriteRect>();

            int cellWidth = _settings.cellSize.x;
            int cellHeight = _settings.cellSize.y;

            int stepX = cellWidth + _settings.padding.x;
            int stepY = cellHeight + _settings.padding.y;

            int availableWidth = texture.width - _settings.offset.x;
            int availableHeight = texture.height - _settings.offset.y;

            int columns = (availableWidth + _settings.padding.x) / stepX;
            int rows = (availableHeight + _settings.padding.y) / stepY;

            var pixels = ignoreEmptyCells ? texture.GetPixels32() : null;

            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    int x = _settings.offset.x + column * stepX;

                    // Convert top-left grid coordinates to bottom-left SpriteRect coordinates.
                    int y = texture.height - _settings.offset.y - cellHeight - row * stepY;
                    var rect = new Rect(x, y, cellWidth, cellHeight);

                    if (ignoreEmptyCells && IsEmptyCell(pixels, texture.width, rect)) continue;

                    var spriteRect = new SpriteRect
                    {
                        name = $"{texture.name}_{row}_{column}",
                        rect = rect,
                        spriteID = GetSpriteId(rect, existingRects)
                    };

                    result.Add(spriteRect);
                }
            }

            return result;
        }

        private GUID GetSpriteId(Rect rect, SpriteRect[] existingRects)
        {
            foreach (var existing in existingRects)
            {
                if (existing.rect == rect)
                    return existing.spriteID;
            }

            return GUID.Generate();
        }

        private bool IsEmptyCell(Color32[] pixels, int textureWidth, Rect rect)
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

                    if (pixels[index].a > 0)
                        return false;
                }
            }

            return true;
        }
    }
}
