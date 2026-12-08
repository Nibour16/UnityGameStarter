using UnityEngine;

namespace UnityGameStarter.CommonData
{
    [System.Serializable]
    public struct SerializableValue
    {
        [SerializeField, HideInInspector] private string _currentTypeName;

        [SerializeField, HideInInspector] private string _stringValue;
        [SerializeField, HideInInspector] private int _intValue;
        [SerializeField, HideInInspector] private float _floatValue;
        [SerializeField, HideInInspector] private double _doubleValue;
        [SerializeField, HideInInspector] private bool _boolValue;
        [SerializeField, HideInInspector] private Vector2 _vector2Value;
        [SerializeField, HideInInspector] private Vector3 _vector3Value;
        [SerializeField, HideInInspector] private Vector2Int _vector2IntValue;
        [SerializeField, HideInInspector] private Vector3Int _vector3IntValue;
        [SerializeField, HideInInspector] private Color _colorValue;
        [SerializeField, HideInInspector] private Object _objectValue;

        public readonly System.Type CurrentType => string.IsNullOrEmpty(_currentTypeName)
            ? typeof(object) : System.Type.GetType(_currentTypeName);

        public T GetValue<T>() => (T)GetValue(typeof(T));
        
        public object GetValue(System.Type type)
        {
            _currentTypeName = type.AssemblyQualifiedName;

            if (type == typeof(string)) return _stringValue;
            if (type == typeof(int)) return _intValue;
            if (type == typeof(float)) return _floatValue;
            if (type == typeof(double)) return _doubleValue;
            if (type == typeof(bool)) return _boolValue;
            if (type == typeof(Vector2)) return _vector2Value;
            if (type == typeof(Vector3)) return _vector3Value;
            if (type == typeof(Vector2Int)) return _vector2IntValue;
            if (type == typeof(Vector3Int)) return _vector3IntValue;
            if (type == typeof(Color)) return _colorValue;
            if (typeof(Object).IsAssignableFrom(type)) return _objectValue;

            throw new System.NotSupportedException($"Unsupported settings type: {type}");
        }

        public void SetValue(object value)
        {
            if (value == null) 
            {
                NullifyValue();
                return;
            }
            
            switch (value)
            {
                case string v: _stringValue = v; break;
                case int v: _intValue = v; break;
                case float v: _floatValue = v; break;
                case double v: _doubleValue = v; break;
                case bool v: _boolValue = v; break;
                case Vector2 v: _vector2Value = v; break;
                case Vector3 v: _vector3Value = v; break;
                case Vector2Int v: _vector2IntValue = v; break;
                case Vector3Int v: _vector3IntValue = v; break;
                case Color v: _colorValue = v; break;
                case Object v: _objectValue = v; break;
                default:
                    throw new System.NotSupportedException(
                        $"Unsupported settings value type: {value?.GetType()}");
            }

            _currentTypeName = value.GetType().AssemblyQualifiedName;
        }

        public void Clear()
        {
            NullifyValue();
            _currentTypeName = null;
        }

        private void NullifyValue() 
        {
            _stringValue = null;
            _intValue = 0;
            _floatValue = 0;
            _boolValue = false;
            _vector2Value = default;
            _vector3Value = default;
            _vector2IntValue = default;
            _vector3IntValue = default;
            _colorValue = default;
            _objectValue = null;
        }
    }
}