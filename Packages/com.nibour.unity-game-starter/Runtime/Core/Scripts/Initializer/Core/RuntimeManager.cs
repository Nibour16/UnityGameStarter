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
        protected override void Awake()
        {
            base.Awake();

            foreach (var register in FindObjectsByType<EventListenerRegister>(FindObjectsInactive.Include))
                register.Register();

            EventManager.Instance.Publish(new GameObjectInitialize(Time.time));
        }
    }
}
