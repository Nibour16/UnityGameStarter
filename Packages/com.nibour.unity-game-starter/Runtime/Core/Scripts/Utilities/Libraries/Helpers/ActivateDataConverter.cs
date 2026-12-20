using UnityEngine;
using UnityGameStarter.CommonData;
using UnityGameStarter.UnityObjectStatics;

namespace UnityGameStarter.ActivateDataStatics
{
    public static class ActivateDataConverter
    {
        public static bool IsActivated(this ActivateState state)
            => state == ActivateState.Active;
        public static bool IsDestroyed(this ActivateState state)
            => state == ActivateState.Destroy;

        public static ActivateState GetActivateState(this GameObject obj)
        {
            if (obj.IsDestroyed()) return ActivateState.Destroy;

            if (obj && !obj.activeInHierarchy) return ActivateState.Disable;

            if (!obj) return ActivateState.Invalid;

            return ActivateState.Active;
        }

        public static ActivateState GetActivateState(this Component obj)
            => obj.gameObject.GetActivateState();

        public static ActivateState GetActivateState(this Behaviour obj)
        {
            if (obj && !obj.enabled) return ActivateState.Disable;

            return obj.gameObject.GetActivateState();
        }
    }
}
