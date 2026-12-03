using UnityEditor;
using UnityEngine;

namespace UnityGameStarter.EditorUtilities
{
    public abstract class ScrollableEditorWindow : EditorWindow
    {
        private Vector2 _scrollPosition;

        protected virtual bool AlwaysShowHorizontal => false;
        protected virtual bool AlwaysShowVertical => false;

        protected void OnGUI()
        {
            _scrollPosition = EditorGUILayout.BeginScrollView(
                _scrollPosition, AlwaysShowHorizontal, AlwaysShowVertical);

            try
            {
                OnDrawContent();
            }
            catch (ExitGUIException)
            {
                throw;
            }
            catch (System.Exception e)
            {
                Debug.LogError("[Unity Game Starter] GUI content drawing failed", this);
                Debug.LogException(e, this);
            }
            finally
            {
                EditorGUILayout.EndScrollView();
            }
        }

        /// <summary>
        /// Same as you do on OnGUI method, the base has defined the rules on scrolling in On GUI method
        /// </summary>
        /// <remark>
        /// You cannot override OnGUI method, override this method instead
        /// </remark>>
        protected abstract void OnDrawContent();
    }
}
