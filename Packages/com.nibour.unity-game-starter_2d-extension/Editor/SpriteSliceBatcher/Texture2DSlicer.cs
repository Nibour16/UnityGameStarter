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
            if (settings == null)
                throw new ArgumentNullException(nameof(settings));

            var rule = settings.rule;

            if (!rule) return;

            rule.Validate(texture);

            var factory = new SpriteDataProviderFactories();
            factory.Init();

            var dataProvider = factory.GetSpriteEditorDataProviderFromObject(texture) 
                ?? throw new InvalidOperationException($"Cannot get Sprite Data Provider: {texture.name}");

            dataProvider.InitSpriteEditorDataProvider();
            var importer = dataProvider.targetObject as TextureImporter;

            if (importer == null)
                throw new InvalidOperationException($"TextureImporter not found: {texture.name}");

            importer.spriteImportMode = SpriteImportMode.Multiple;

            var spriteRects = rule.GenerateSpriteRects(
                texture, dataProvider.GetSpriteRects(), settings.ignoreEmptyCells);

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
    }
}