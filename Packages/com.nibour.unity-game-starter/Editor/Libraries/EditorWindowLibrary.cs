using System;
using Codice.CM.SEIDInfo;
using UnityEditor;
using UnityEngine;
using UnityGameStarter.UnityObjectStatics;

namespace UnityGameStarter.EditorUtilities
{
    public static class EditorWindowLibrary
    {
        public static object DrawField(string label, object value, Type type = null)
        {
            Type fieldType = type?? value?.GetType();
            
            return fieldType switch
            {
                Type t when t == typeof(string) => EditorGUILayout.TextField(label, (string)value),
                Type t when t == typeof(int) => EditorGUILayout.IntField(label, (int)value),
                Type t when t == typeof(float) => EditorGUILayout.FloatField(label, (float)value),
                Type t when t == typeof(double) => EditorGUILayout.DoubleField(label, (double)value),
                Type t when t == typeof(bool) => EditorGUILayout.Toggle(label, (bool)value),
                Type t when t == typeof(Vector2) => EditorGUILayout.Vector2Field(label, (Vector2)value),
                Type t when t == typeof(Vector3) => EditorGUILayout.Vector3Field(label, (Vector3)value),
                Type t when t == typeof(Vector2Int) => EditorGUILayout.Vector2IntField(label, (Vector2Int)value),
                Type t when t == typeof(Vector3Int) => EditorGUILayout.Vector3IntField(label, (Vector3Int)value),
                Type t when t == typeof(Color) => EditorGUILayout.ColorField(label, (Color)value),
                Type t when typeof(UnityEngine.Object).IsAssignableFrom(t) =>
                    EditorGUILayout.ObjectField(label, (UnityEngine.Object)value, t, true),
                _ => value
            };
        }

        public static T DrawField<T>(string label, object value) 
            => ObjectLibrary.Parse<T>(DrawField(label, value, typeof(T)));
    }
}
