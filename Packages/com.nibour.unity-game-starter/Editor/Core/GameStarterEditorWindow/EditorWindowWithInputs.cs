using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace UnityGameStarter.EditorUtilities
{
    /// <remarks>
    /// Unity MenuItem cannot be inherited or auto-registered.
    /// Each derived window MUST provide its own static MenuItem entry method.
    /// </remarks>
    public abstract class EditorWindowWithInputs : ScrollableEditorWindow
    {
        protected struct ProcessResult<TItem>
        {
            public TItem item;
            public bool success;
            public string message;
        }

        private Dictionary<string, ContentDefinition> _content;
        private bool _contentInitialized = false;

        private Dictionary<string, ButtonDefinition> _buttons;
        private bool _buttonsInitialized = false;

        #region Config
        protected abstract string Title { get; }
        
        protected abstract Dictionary<string, ContentDefinition> Content { get; }
        protected abstract Dictionary<string, ButtonDefinition> Buttons { get; }

        protected virtual float VerticalSpace => 10f;
        protected virtual Vector2 MinimumWindowSize => new(300f, 70f);
        protected virtual bool MakeSecondaryFileValuesEditable => false;
        #endregion

        #region Unity lifecycle
        protected virtual void OnEnable()
        {
            minSize = MinimumWindowSize;
        }
        #endregion

        #region Entry
        public static T ShowWindow<T>() where T : EditorWindowWithInputs
        {
            var window = GetWindow<T>();
            window.titleContent = new GUIContent(window.Title);

            return window;
        }
        #endregion

        #region GUI
        protected override void OnDrawContent()
        {
            DrawFields();
            GUILayout.Space(VerticalSpace);
            DrawButtons();
        }
        #endregion

        #region Drawing
        protected void DrawFields()
        {
            InitializeIfNeededContent();

            foreach (var fd in _content)
                DrawField(fd.Key, fd.Value);
        }

        protected void DrawField(string label, ContentDefinition content) 
        {
            content.value = EditorWindowLibrary.DrawField(label, content.value, content.ValueType);

            if (MakeSecondaryFileValuesEditable && content.secondaryValues != null)
            {
                for(int i = 0; i < content.secondaryValues.Length; i++) 
                {
                    content.secondaryValues[i].value = EditorWindowLibrary.DrawField(
                        $"{label}.Sec", content.secondaryValues[i].value, content.secondaryValues[i].type);
                }
            }
        }

        protected void DrawButtons() 
        {
            InitializeIfNeededButtons();

            foreach (var button in _buttons)
            {
                DrawButton(button.Key, button.Value, out bool closed);

                if (closed) break;
            }
        }

        protected void DrawButton(string label, ButtonDefinition button, out bool closed) 
        {
            closed = false;
            
            bool enabled = button.enabledCondition == null || button.enabledCondition(_content);

            using (new EditorGUI.DisabledScope(!enabled))
            {
                if (GUILayout.Button(label))
                {
                    button.onClicked?.Invoke(_content);

                    if (button.closeOnClick)
                    {
                        Close();
                        closed = true;
                    }
                }
            }
        }
        #endregion

        #region Processing
        protected void DrawResults<TItem>(IList<ProcessResult<TItem>> results, float labelWidth = 180f)
        {
            EditorGUILayout.LabelField("Processing Results", EditorStyles.boldLabel);

            if (results.Count == 0)
            {
                EditorGUILayout.HelpBox("No processing results yet.", MessageType.Info);
                return;
            }

            foreach (var result in results)
            {
                EditorGUILayout.BeginHorizontal();

                EditorWindowLibrary.DrawField(result.item, typeof(TItem), false);
                EditorGUILayout.LabelField(result.message, GUILayout.Width(labelWidth));

                EditorGUILayout.EndHorizontal();
            }
        }

        protected void Process<TBatcher, TItem, TSettings>(
            IList<ProcessResult<TItem>> results, IList<TItem> items, Dictionary<string, ContentDefinition> content)
            where TSettings : class where TBatcher : AssetBatcher<TSettings, TItem>
        {
            results.Clear();

            var settings = GetSettings<TSettings>(content) 
                ?? throw new NullReferenceException($"{name}: settings is undefined");

            TBatcher batcher = Activator.CreateInstance(typeof(TBatcher), settings) as TBatcher;

            foreach (TItem item in items)
            {
                var result = new ProcessResult<TItem> { item = item };

                try
                {
                    batcher.Process(item);

                    result.success = true;
                    result.message = "Success";
                }
                catch (Exception exception)
                {
                    result.success = false;
                    result.message = exception.Message;

                    Debug.LogException(exception);
                }

                results.Add(result);
            }

            Repaint();
        }

        protected virtual TSettings GetSettings<TSettings>(Dictionary<string, ContentDefinition> content)
            where TSettings : class
        { 
            throw new NotImplementedException("Please implement this method if using it");
        }
        #endregion

        #region Definition Initialization
        private void InitializeIfNeededContent()
        {
            if (_contentInitialized) return;

            _content = Content ?? new Dictionary<string, ContentDefinition>();
            _contentInitialized = true;
        }

        private void InitializeIfNeededButtons()
        {
            if (_buttonsInitialized) return;

            _buttons = Buttons ?? new Dictionary<string, ButtonDefinition>();
            _buttonsInitialized = true;
        }
        #endregion
    }
}