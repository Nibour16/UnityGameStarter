using UnityEditor;
using UnityEngine;

namespace UnityGameStarter.EditorUtilities
{
    public abstract class SingletonBootstrapConfig<TSingleton, TConfig> 
        : ScriptableSingleton<TSingleton> where TSingleton : ScriptableObject
    {
        [SerializeField, HideInInspector] private TConfig config;
        public TConfig Config => config;

        public void SetConfig(TConfig config)
        {
            this.config = config;
        }
    }
}
