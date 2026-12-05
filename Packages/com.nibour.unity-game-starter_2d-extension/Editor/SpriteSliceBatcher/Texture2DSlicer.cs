using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEditor.U2D.Sprites;
using UnityGameStarter.EditorUtilities;

namespace UnityGameStarter.TwoDExtension.EditorUtilities.SpriteSlicing
{
    public class Texture2DSlicer : AssetBatcher<SpriteSliceBatchSettings, Texture2D>
    {
        public Texture2DSlicer(SpriteSliceBatchSettings settings) : base(settings) { }

        public override void Process(Texture2D texture)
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

            if (settings == null)
                throw new ArgumentNullException(nameof(settings));

            if (settings.rule.CellSize.x <= 0 || settings.rule.CellSize.y <= 0)
                throw new ArgumentException("Cell size must be greater than zero.");

            if (settings.rule.Offset.x < 0 || settings.rule.Offset.y < 0)
                throw new ArgumentException("Offset cannot be negative.");

            if (settings.rule.Padding.x < 0 || settings.rule.Padding.y < 0)
                throw new ArgumentException("Padding cannot be negative.");

            if (settings.rule.Offset.x >= texture.width || settings.rule.Offset.y >= texture.height)
                throw new ArgumentException("Offset is outside the texture bounds.");

            if (texture.width - settings.rule.Offset.x < settings.rule.CellSize.x ||
                texture.height - settings.rule.Offset.y < settings.rule.CellSize.y)
                throw new ArgumentException("Texture does not contain a complete cell.");

            return true;
        }

        private List<SpriteRect> GenerateSpriteRects(Texture2D texture, SpriteRect[] existingRects)
        {
            bool ignoreEmptyCells = settings.ignoreEmptyCells;

            if (ignoreEmptyCells && !texture.isReadable)
                throw new InvalidOperationException($"Texture is not readable: {texture.name}");

            var result = new List<SpriteRect>();

            int cellWidth = settings.rule.CellSize.x;
            int cellHeight = settings.rule.CellSize.y;

            int stepX = settings.rule.CellStep.x;
            int stepY = settings.rule.CellStep.y;

            int offsetX = settings.rule.Offset.x;
            int offsetY = settings.rule.Offset.y;

            int columns = settings.rule.GetColumn(texture);
            int rows = settings.rule.GetRow(texture);

            var pixels = ignoreEmptyCells ? texture.GetPixels32() : null;

            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    int x = offsetX + column * stepX;
                    int y = texture.height - offsetY - cellHeight - row * stepY;
                    var rect = new Rect(x, y, cellWidth, cellHeight);

                    if (ignoreEmptyCells && IsEmptyCell(pixels, texture.width, rect)) continue;

                    var spriteRect = new SpriteRect
                    {
                        name = settings.rule.GetSpriteID(texture),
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

                    if (pixels[index].a > 0) return false;
                }
            }

            return true;
        }
    }
}
