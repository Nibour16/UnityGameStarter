using System.Collections.Generic;
using UnityEngine;

namespace UnityGameStarter.EditorUtilities.ProjectSettings
{
    public class ProjectSettingsData : ScriptableObject
    {
        [SerializeField, HideInInspector] private List<SettingsReference> references = new();
        internal IReadOnlyList<SettingsReference> References => references;

        internal object Get(string key, System.Type type)
        {
            var reference = references.Find(x => x.key == key);

            if (reference == null) return null;

            var result = reference.value.GetValue(type);
            return result;
        }

        internal void Set(string key, object value)
        {
            var reference = references.Find(x => x.key == key);

            if (reference == null)
            {
                if (value == null) return;

                reference = new SettingsReference { key = key };
                references.Add(reference);
            }

            reference.value.SetValue(value);
        }

        internal void Remove(string key)
        {
            references.RemoveAll(x => x.key == key);
        }
    }
}
