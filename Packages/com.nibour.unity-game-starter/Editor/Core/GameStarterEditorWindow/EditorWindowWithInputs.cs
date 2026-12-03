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
        #region Config
        protected abstract string Title { get; }
        #endregion

        #region Definitions (immutable config)
        protected virtual bool MakeSecondaryFileValuesEditable => false;

        protected abstract Dictionary<string, ContentDefinition> Content();   // Initial
        private Dictionary<string, ContentDefinition> _content; // Resolved
        private bool _contentInitialized;

        protected abstract Dictionary<string, ButtonDefinition> Buttons { get; }   // Initial
        private Dictionary<string, ButtonDefinition> _buttons; // Resolved
        private bool _buttonsInitialized;

        protected virtual float VerticalSpace => 10f;
        protected virtual Vector2 MinimumWindowSize => new(300f, 70f);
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
            DrawButtons();

            GUILayout.Space(VerticalSpace);
        }
        #endregion

        #region Drawing
        protected void DrawFields()
        {
            InitializeIfNeededContent();

            foreach (var fd in _content)
            {
                fd.Value.value = EditorWindowLibrary.DrawField(fd.Key, fd.Value.value, fd.Value.ValueType);

                if (MakeSecondaryFileValuesEditable && fd.Value.secondaryValues != null)
                {
                    foreach (var secondary in fd.Value.secondaryValues)
                        EditorWindowLibrary.DrawField($"{fd.Key}.Sec", secondary.value, secondary.type);
                }
            }
        }

        protected void DrawButtons() 
        {
            InitializeIfNeededButtons();

            foreach (var button in _buttons)
            {
                bool enabled = button.Value.enabledCondition == null
                    || button.Value.enabledCondition(_content);

                using (new EditorGUI.DisabledScope(!enabled))
                {
                    if (GUILayout.Button(button.Key))
                    {
                        button.Value.onClicked?.Invoke(_content);

                        if (button.Value.closeOnClick)
                        {
                            Close();
                            break;
                        }
                    }
                }
            }
        }
        #endregion

        #region Definition Initialization
        private void InitializeIfNeededContent()
        {
            if (_contentInitialized) return;

            _content = Content() ?? new Dictionary<string, ContentDefinition>();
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