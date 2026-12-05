using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityGameStarter.EditorUtilities;

namespace UnityGameStarter.TwoDExtension.EditorUtilities
{
    public class SpriteSliceBatcherWindows : EditorWindowWithInputs
    {
        private const string _batchingRule = "Batching Rule";
        
        private const string _cellSizeX = "Cell Size X";
        private const string _cellSizeY = "Cell Size Y";
        private const string _offsetX = "Offset X";
        private const string _offsetY = "Offset Y";
        private const string _paddingX = "Padding X";
        private const string _paddingY = "Padding Y";

        private const string _ignoreEmptyCells = "Ignore Empty Cells";

        private readonly Vector2 _drawArea = new(0, 50);

        private readonly List<Texture2D> _textures = new();
        private readonly List<ProcessResult<Texture2D>> _results = new();

        protected override string Title => "Sprite Slice Batcher";
        protected override Vector2 MinimumWindowSize => new(500f, 400f);

        protected override Dictionary<string, ContentDefinition> Content
        {
            get => new()
            {
                [_batchingRule] = new() { value = null, ValueType = typeof(SpriteBatchingRule)},
                [_cellSizeX] = new() { value = 32 },
                [_cellSizeY] = new() { value = 32 },
                [_offsetX] = new() { value = 0 },
                [_offsetY] = new() { value = 0 },
                [_paddingX] = new() { value = 0 },
                [_paddingY] = new() { value = 0 },
                [_ignoreEmptyCells] = new() { value = true }
            };
        }

        protected override Dictionary<string, ButtonDefinition> Buttons
        {
            get => new()
            {
                ["Process All"] = new()
                {
                    enabledCondition = _ => _textures.Count > 0,
                    onClicked = ProcessTextures
                }
            };
        }

        [MenuItem("Tools/Unity Game Starter/Sprite Slice Batcher")]
        public static void OpenWindow()
        {
            ShowWindow<SpriteSliceBatcherWindows>();
        }

        protected override void OnDrawContent()
        {
            EditorWindowLibrary.DrawList<Texture2D, TextureImporter>(_textures, _drawArea, "Texture");
            GUILayout.Space(VerticalSpace);

            base.OnDrawContent();
            GUILayout.Space(VerticalSpace);

            DrawResults(_results);
        }

        private void ProcessTextures(Dictionary<string, ContentDefinition> content)
            => Process<Texture2DSlicer, Texture2D, SpriteSliceBatchSettings>(_results, _textures, content);

        protected override TSettings GetSettings<TSettings>(Dictionary<string, ContentDefinition> content)
        {
            if (!typeof(TSettings).IsAssignableFrom(typeof(SpriteSliceBatchSettings)))
                throw new NotSupportedException($"Unsupported settings type: {typeof(TSettings)}");

            int cellWidth = (int)content[_cellSizeX].value;
            int cellHeight = (int)content[_cellSizeY].value;
            int offsetX = (int)content[_offsetX].value;
            int offsetY = (int)content[_offsetY].value;
            int paddingX = (int)content[_paddingX].value;
            int paddingY = (int)content[_paddingY].value;

            object settings = new SpriteSliceBatchSettings
            {
                rule = (SpriteBatchingRule)content[_batchingRule].value,
                cellSize = new Vector2Int(cellWidth, cellHeight),
                offset = new Vector2Int(offsetX, offsetY),
                padding = new Vector2Int(paddingX, paddingY),
                ignoreEmptyCells = (bool)content[_ignoreEmptyCells].value
            };

            return (TSettings)settings;
        }
    }
}