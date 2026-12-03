using System;
using System.Collections.Generic;

namespace UnityGameStarter.EditorUtilities
{
    public class ContentDefinition
    {
        private Type _valueType;
        public object value;
        public Type ValueType 
        {
            get 
            {
                if (_valueType != null)
                    return _valueType;
                
                if (value != null)
                    return _valueType = value.GetType();

                throw new NullReferenceException("Value type is not defined");
            }
            set => _valueType = value;
        }

        public (object value, Type type)[] secondaryValues;
    }

    public class ButtonDefinition
    {
        public Action<Dictionary<string, ContentDefinition>> onClicked;
        public bool closeOnClick = false;
        public Func<Dictionary<string, ContentDefinition>, bool> enabledCondition;
    }
}