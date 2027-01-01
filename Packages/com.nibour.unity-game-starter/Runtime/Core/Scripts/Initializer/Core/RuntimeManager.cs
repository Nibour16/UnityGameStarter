using UnityEngine;
using UnityGameStarter.Events;
using UnityGameStarter.SingletonPattern;

namespace UnityGameStarter.RuntimeCore
{
    public class GameObjectInitialize 
    {
        public readonly float time;

        public GameObjectInitialize(float time) 
        {
            this.time = time;
        }
    }
    
    [RuntimeSingleton(1000)]
    public sealed class RuntimeManager : Singleton<RuntimeManager>
    {
        private void Update() 
        {
            Refresh();
        }

        public void Refresh() 
        {
            DestroyableRuntimeManager.Instance.InitializeSceneObjects();
        }
    }

    internal sealed class DestroyableRuntimeManager : Singleton<DestroyableRuntimeManager> 
    {
        private bool _isInitialized = false;
        
        internal void InitializeSceneObjects()
        {
            if (_isInitialized) return;

            _isInitialized = true;

            foreach (var register in FindObjectsByType<EventListenerRegister>(FindObjectsInactive.Include))
                register.Register();

            EventManager.Instance.Publish(new GameObjectInitialize(Time.time));
        }
    }
}
