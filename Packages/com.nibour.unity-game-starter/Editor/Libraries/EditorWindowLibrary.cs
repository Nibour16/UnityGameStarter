using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityGameStarter.UnityObjectStatics;
using UnityGameStarter.DataStructure;

namespace UnityGameStarter.EditorUtilities
{
    public static class EditorWindowLibrary
    {
        #region Draw Fields
        public static object DrawField(string label, object value, Type type = null,
            bool allowSceneObjects = true, params GUILayoutOption[] options)
        {
            return DrawField(label, value, true, type, allowSceneObjects, options);
        }

        public static object DrawField(object value, Type type = null,
            bool allowSceneObjects = true, params GUILayoutOption[] options)
        {
            return DrawField(string.Empty, value, false, type, allowSceneObjects, options);
        }

        public static T DrawField<T>(
            string label, object value, bool allowSceneObjects = true, params GUILayoutOption[] options)
        { 
            return ObjectLibrary.Parse<T>(DrawField(label, value, typeof(T), allowSceneObjects, options)); 
        }

        public static T DrawField<T>(
            object value, bool allowSceneObjects = true, params GUILayoutOption[] options)
        {
            return ObjectLibrary.Parse<T>(DrawField(value, typeof(T), allowSceneObjects, options));
        }

        private static object DrawField(string label, object value, bool includeLabel, Type type = null, 
            bool allowSceneObjects = true, params GUILayoutOption[] options)
        {
            Type fieldType = type?? value?.GetType();

            if (value == null)
            {
                if (fieldType == null)
                    throw new NullReferenceException("Field type is not defined");
                else if (fieldType.IsValueType)
                    value = Activator.CreateInstance(fieldType);
            }

            return fieldType switch
            {
                Type t when t == typeof(string) => includeLabel
                    ? EditorGUILayout.TextField(label, (string)value, options)
                    : EditorGUILayout.TextField((string)value, options),

                Type t when t == typeof(int) => includeLabel
                    ? EditorGUILayout.IntField(label, (int)value, options)
                    : EditorGUILayout.IntField((int)value, options),

                Type t when t == typeof(float) => includeLabel
                    ? EditorGUILayout.FloatField(label, (float)value, options)
                    : EditorGUILayout.FloatField((float)value, options),

                Type t when t == typeof(double) => includeLabel
                    ? EditorGUILayout.DoubleField(label, (double)value, options)
                    : EditorGUILayout.DoubleField((double)value, options),

                Type t when t == typeof(bool) => includeLabel
                    ? EditorGUILayout.Toggle(label, (bool)value, options)
                    : EditorGUILayout.Toggle((bool)value, options),

                Type t when t == typeof(Vector2) => includeLabel
                    ? EditorGUILayout.Vector2Field(label, (Vector2)value, options)
                    : EditorGUILayout.Vector2Field(GUIContent.none, (Vector2)value, options),

                Type t when t == typeof(Vector3) => includeLabel
                    ? EditorGUILayout.Vector3Field(label, (Vector3)value, options)
                    : EditorGUILayout.Vector3Field(GUIContent.none, (Vector3)value, options),

                Type t when t == typeof(Vector2Int) => includeLabel
                    ? EditorGUILayout.Vector2IntField(label, (Vector2Int)value, options)
                    : EditorGUILayout.Vector2IntField(GUIContent.none, (Vector2Int)value, options),

                Type t when t == typeof(Vector3Int) => includeLabel
                    ? EditorGUILayout.Vector3IntField(label, (Vector3Int)value, options)
                    : EditorGUILayout.Vector3IntField(GUIContent.none, (Vector3Int)value, options),

                Type t when t == typeof(Color) => includeLabel
                    ? EditorGUILayout.ColorField(label, (Color)value, options)
                    : EditorGUILayout.ColorField((Color)value, options),

                Type t when typeof(UnityEngine.Object).IsAssignableFrom(t) =>
                    EditorGUILayout.ObjectField(includeLabel ? label : string.Empty,
                        (UnityEngine.Object)value, t, allowSceneObjects, options),

                _ => value
            };
        }
        #endregion

        public static void DrawList<TItem, TImporter>(
            IList<TItem> list, Vector2 drawArea, string itemTypeName = "Item", float removeButtonSize = 70f)  
            where TImporter : AssetImporter 
        {
            EditorGUILayout.LabelField($"{itemTypeName} ({list.Count})", EditorStyles.boldLabel);
            TItem item = DrawField<TItem>($"Add {itemTypeName}", null, false);

            if (item != null && IsValid<TImporter>(item) && !list.Contains(item))
                list.Add(item);

            Rect dropArea = GUILayoutUtility.GetRect(drawArea.x, drawArea.y, GUILayout.ExpandWidth(true));

            GUI.Box(dropArea, $"Drag {itemTypeName}s Here");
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
                        if (obj is not TItem draggedItem) continue;

                        if (!IsValid<TImporter>(draggedItem) || list.Contains(draggedItem)) continue;

                        list.Add(draggedItem);
                    }

                    evt.Use();
                }
            }

            for (int i = list.Count - 1; i >= 0; i--)
            {
                EditorGUILayout.BeginHorizontal();
                TItem newItem = DrawField<TItem>(list[i], false);

                if (newItem == null)
                    list.RemoveAt(i);
                else if (IsValid<TImporter>(newItem) && !list.Contains(newItem, i))
                    list[i] = newItem;

                if (GUILayout.Button("Remove", GUILayout.Width(removeButtonSize)))
                {
                    list.RemoveAt(i);
                    GUIUtility.ExitGUI();
                }

                EditorGUILayout.EndHorizontal();
            }
        }

        public static bool IsValid<T>(object item) where T : AssetImporter
        {
            if (item == null) return false;

            if (item is UnityEngine.Object obj) 
            {
                string path = AssetDatabase.GetAssetPath(obj);
                
                if (string.IsNullOrEmpty(path)) return false;

                return AssetImporter.GetAtPath(path) is T;
            }

            return true;
        }
    }
}
