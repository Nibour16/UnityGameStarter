using UnityEngine;

namespace UnityGameStarter.Service
{
    public interface IServiceListener { }

    public abstract class ServiceBehaviour<T> : MonoBehaviour where T : IServiceListener
    {
        private T[] _listeners;
        private bool _isRegistered = false;

        protected T[] Listeners => _listeners;

        private void OnDestroy() => Unregister();

        internal void Register()
        {
            if (_listeners == null || _listeners.Length <= 0)
                _listeners = GetComponents<T>();

            if (_isRegistered || !HandleRegister()) return;

            _isRegistered = true;
        }

        protected abstract bool HandleRegister();

        private void Unregister()
        {
            if (!_isRegistered || !HandleUnregister()) return;

            _isRegistered = false;
        }

        protected abstract bool HandleUnregister();
    }
}
