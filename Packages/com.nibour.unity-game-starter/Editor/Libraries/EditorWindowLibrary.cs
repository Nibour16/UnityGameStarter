using UnityEditor;
using UnityEngine;
using UnityGameStarter.UnityObjectStatics;

namespace UnityGameStarter.EditorUtilities
{
    public static class EditorWindowLibrary
    {
        public static object DrawField(string label, object value)
            => value switch
            {
                string v => EditorGUILayout.TextField(label, v),
                int v => EditorGUILayout.IntField(label, v),
                float v => EditorGUILayout.FloatField(label, v),
                double v => EditorGUILayout.DoubleField(label, v),
                bool v => EditorGUILayout.Toggle(label, v),
                Vector2 v => EditorGUILayout.Vector2Field(label, v),
                Vector3 v => EditorGUILayout.Vector3Field(label, v),
                Vector2Int v => EditorGUILayout.Vector2IntField(label, v),
                Vector3Int v => EditorGUILayout.Vector3IntField(label, v),
                Color v => EditorGUILayout.ColorField(label, v),
                Object v => EditorGUILayout.ObjectField(label, v, typeof(Object), true),
                _ => value
            };

        public static T DrawField<T>(string label, object value) 
            => ObjectLibrary.Parse<T>(DrawField(label, value));
    }
}
