using System;
using UnityEngine;
using UnityGameStarter.SingletonPattern;

namespace UnityGameStarter.UI 
{
    /// <summary>
    /// Functionality for open/close a specific UI element
    /// </summary>
    [RuntimeSingleton(-85)]
    public sealed class UIController : Singleton<UIController>
    {
        #region The Default UI Root Field and Property
        private UIRoot _defaultRoot;

        /// <summary>
        /// Property of default root, it is defined by FindAnyObjectByType, 
        /// which will return the first and default root
        /// </summary>
        public UIRoot DefaultRoot
        {
            get
            {
                if (_defaultRoot == null)
                    _defaultRoot = FindAnyObjectByType<UIRoot>();

                return _defaultRoot;
            }
        }
        #endregion

        #region Last Open/close UI fields and properties
        private RectTransform _lastOpenedUI;
        private RectTransform _lastClosedUI;

        public RectTransform LastOpenedUI => _lastOpenedUI;
        public RectTransform LastClosedUI => _lastClosedUI;
        #endregion

        #region API - Open UI
        public bool OpenUI(UIRoot root, string uiName, bool printLogIfNotFound = false)
        {
            if (!UIManager.Instance.TryGetRect(root, uiName, out var rect, printLogIfNotFound)) return false;

            if (!IsValidUIElement(rect, uiName)) return false;

            OpenAnyUI(rect);

            return true;
        }

        public bool OpenUI(string uiName, bool printLogIfNotFound = false) 
            => OpenUI(DefaultRoot, uiName, printLogIfNotFound);

        public bool OpenUI<T>(UIRoot root, T uiComponent, bool printLogIfNotFound = false) where T : Component
        {
            if (!uiComponent) return false;
            
            return OpenUI(root, uiComponent.name, printLogIfNotFound);
        }

        public bool OpenUI<T>(T uiComponent, bool printLogIfNotFound = false) where T : Component
            => OpenUI(DefaultRoot, uiComponent, printLogIfNotFound);

        public void OpenAnyUI(RectTransform rect) 
        {
            if (!rect)
                throw new ArgumentNullException($"UI Manager: the input UI Component is not valid");

            rect.gameObject.SetActive(true);
            _lastOpenedUI = rect;

            var uiComps = rect.GetComponentsInChildren<IUIComponent>();

            foreach (var comp in uiComps)
                comp.OnOpened();
        }
        #endregion

            #region API - Close UI
        public bool CloseUI(UIRoot root, string uiName, bool printLogIfNotFound = false)
        {
            if (!UIManager.Instance.TryGetRect(root, uiName, out var rect, printLogIfNotFound)) return false;

            if (!IsValidUIElement(rect, uiName)) return false;

            CloseAnyUI(rect);

            return true;
        }

        public bool CloseUI(string uiName, bool printLogIfNotFound = false)
            => CloseUI(DefaultRoot, uiName, printLogIfNotFound);

        public bool CloseUI<T>(UIRoot root, T uiComponent, bool printLogIfNotFound = false) where T : Component
        {
            if (!uiComponent) return false;

            return CloseUI(root, uiComponent.name, printLogIfNotFound);
        }

        public bool CloseUI<T>(T uiComponent, bool printLogIfNotFound = false) where T : Component
            => CloseUI(DefaultRoot, uiComponent, printLogIfNotFound);

        public void CloseAnyUI(RectTransform rect) 
        {
            if (!rect)
                throw new ArgumentNullException($"UI Manager: the input UI Component is not valid");

            var uiComps = rect.GetComponentsInChildren<IUIComponent>();

            foreach (var comp in uiComps)
                comp.OnClosed();

            rect.gameObject.SetActive(false);
            _lastClosedUI = rect;
        }
        #endregion

        #region API - Get UI
        public bool TryGetUI<T>(UIRoot root, string uiName, out T ui, bool printLogIfNotFound = false) 
            where T : Component
        {
            if (!UIManager.Instance.TryGetRect(root, uiName, out var rect, printLogIfNotFound))
            {
                ui = null;
                return false;
            }

            if (!rect.TryGetComponent(out ui))
            {
                ui = null;
                return false;
            }

            return true;
        }

        public T GetUI<T>(UIRoot root, string uiName) where T : Component
        {
            if (!TryGetUI(root, uiName, out T ui))
                throw new Exception($"UI Manager: the ui component {uiName} is not found");

            return ui;
        }
        #endregion

        private bool IsValidUIElement(RectTransform rect, string uiName)
        {
            if (rect.IsCanvasRoot())
            {
                Debug.LogError($"UI Manager: the UI Component {uiName} is a Canvas Root");
                return false;
            }

            if (!rect.IsUI())
            {
                Debug.LogError($"UI Manager: the UI Component {uiName} is not a valid UI");
                return false;
            }

            return true;
        }
    }
}