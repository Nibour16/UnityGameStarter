using UnityEngine;
using UnityGameStarter.Service;

namespace UnityGameStarter.Events
{
    public interface IAutoEventListener : IServiceListener { }

    /// <summary>
    /// Component to register event listener components automatically.
    /// Can register more than one component in the gameObject,
    /// but only support those with IAutoEventListener interface
    /// </summary>
    public sealed class EventListenerRegister : ServiceBehaviour<IAutoEventListener>
    {
        [SerializeField] private bool printLog = false;

        protected override bool HandleRegister() 
        {
            if (!EventManager.TryGetInstance(out var instance)) return false;
            
            foreach (var listener in Listeners)
            {
                instance.Register(listener);

                if (printLog)
                    Debug.Log($"{listener} has registered");
            }

            return true;
        }

        protected override bool HandleUnregister() 
        {
            if (!EventManager.TryGetInstance(out var instance)) return false;

            foreach (var listener in Listeners)
            {
                instance.Unregister(listener);

                if (printLog)
                    Debug.Log($"{listener} has unregistered");
            }

            return true;
        }
    }
}