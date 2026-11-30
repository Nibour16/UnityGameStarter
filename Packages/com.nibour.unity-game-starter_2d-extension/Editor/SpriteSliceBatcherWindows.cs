using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityGameStarter.EditorUtilities;

namespace UnityGameStarter.TwoDExtension.EditorUtilities
{
    public class SpriteSliceBatcherWindows : EditorWindowWithInputs
    {
        private struct ProcessResult
        {
            public Texture2D texture;
            public bool success;
            public string message;
        }

        private const string _cellSizeX = "Cell Size X";
        private const string _cellSizeY = "Cell Size Y";
        private const string _offsetX = "Offset X";
        private const string _offsetY = "Offset Y";
        private const string _paddingX = "Padding X";
        private const string _paddingY = "Padding Y";

        private readonly List<Texture2D> _textures = new();
        private readonly List<ProcessResult> _results = new();

        protected override string Title => "Sprite Slice Batcher";
        protected override Vector2 MinimumWindowSize => new(500f, 400f);

        protected override Dictionary<string, ContentDefinition> Content()
        {
            return new()
            {
                [_cellSizeX] = new() { value = "32" },
                [_cellSizeY] = new() { value = "32" },
                [_offsetX] = new() { value = "0" },
                [_offsetY] = new() { value = "0" },
                [_paddingX] = new() { value = "0" },
                [_paddingY] = new() { value = "0" }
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
            DrawTextureList();
            GUILayout.Space(VerticalSpace);

            DrawFields();
            GUILayout.Space(VerticalSpace);

            DrawButtons();
            GUILayout.Space(VerticalSpace);

            DrawResults();
        }

        private void DrawTextureList() 
        {
            EditorGUILayout.LabelField($"Textures ({_textures.Count})",  EditorStyles.boldLabel);
            Texture2D texture = (Texture2D)EditorGUILayout.ObjectField("Add Texture", null, typeof(Texture2D), false);

            if (texture != null)
                AddTexture(texture);

            Rect dropArea = GUILayoutUtility.GetRect(0f, 50f, GUILayout.ExpandWidth(true));

            GUI.Box(dropArea, "Drag Textures Here");
            Event evt = Event.current;

            if (dropArea.Contains(evt.mousePosition))
            {
                if (evt.type == EventType.DragUpdated)
                {
                    DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
                    evt.Use();
                }
                else if (evt.type == EventType.DragPerform)
                {
                    DragAndDrop.AcceptDrag();

                    foreach (UnityEngine.Object obj in DragAndDrop.objectReferences)
                    {
                        if (obj is Texture2D draggedTexture)
                            AddTexture(draggedTexture);
                    }

                    evt.Use();
                }
            }

            for (int i = _textures.Count - 1; i >= 0; i--)
            {
                EditorGUILayout.BeginHorizontal();
                _textures[i] = (Texture2D)EditorGUILayout.ObjectField(_textures[i], typeof(Texture2D), false);

                if (GUILayout.Button("Remove", GUILayout.Width(70f)))
                {
                    _textures.RemoveAt(i);
                    GUIUtility.ExitGUI();
                }

                EditorGUILayout.EndHorizontal();
            }
        }

        private void AddTexture(Texture2D texture)
        {
            if (!IsValidTexture(texture) || _textures.Contains(texture)) return;
            _textures.Add(texture);
        }

        private void DrawResults()
        {
            EditorGUILayout.LabelField("Processing Results", EditorStyles.boldLabel);

            if (_results.Count == 0)
            {
                EditorGUILayout.HelpBox("No processing results yet.", MessageType.Info);
                return;
            }

            foreach (var result in _results)
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.ObjectField(result.texture, typeof(Texture2D), false);
                EditorGUILayout.LabelField(result.message, GUILayout.Width(180f));
                EditorGUILayout.EndHorizontal();
            }
        }

        private void ProcessTextures(Dictionary<string, ContentDefinition> content)
        {
            _results.Clear();

            if (!TryGetSettings(content, out SpriteSliceBatchSettings settings)) return;

            var batcher = new SpriteSliceBatcher(settings);

            foreach (Texture2D texture in _textures)
            {
                var result = new ProcessResult {texture = texture};

                try
                {
                    batcher.Process(texture);

                    result.success = true;
                    result.message = "Success";
                }
                catch (Exception exception)
                {
                    result.success = false;
                    result.message = exception.Message;

                    Debug.LogException(exception);
                }

                _results.Add(result);
            }

            Repaint();
        }

        private bool TryGetSettings(Dictionary<string, ContentDefinition> content, 
            out SpriteSliceBatchSettings settings)
        {
            settings = null;

            bool valid = true;

            // && can be short circuit which the output values except cellWidth will not be assigned
            // Using &= or & can prevent code short circuit
            valid &= int.TryParse(content[_cellSizeX].value, out int cellWidth);
            valid &= int.TryParse(content[_cellSizeY].value, out int cellHeight);
            valid &= int.TryParse(content[_offsetX].value, out int offsetX);
            valid &= int.TryParse(content[_offsetY].value, out int offsetY);
            valid &= int.TryParse(content[_paddingX].value, out int paddingX);
            valid &= int.TryParse(content[_paddingY].value, out int paddingY);

            if (!valid)
            {
                EditorUtility.DisplayDialog("Invalid Settings", "Please enter valid integer values.", "OK");
                return false;
            }

            settings = new SpriteSliceBatchSettings
            {
                cellSize = new Vector2Int(cellWidth, cellHeight),
                offset = new Vector2Int(offsetX, offsetY),
                padding = new Vector2Int(paddingX, paddingY)
            };

            return true;
        }

        private bool IsValidTexture(Texture2D texture)
        {
            if (texture == null) return false;

            string path = AssetDatabase.GetAssetPath(texture);

            if (string.IsNullOrEmpty(path)) return false;

            return AssetImporter.GetAtPath(path) is TextureImporter;
        }
    }
}