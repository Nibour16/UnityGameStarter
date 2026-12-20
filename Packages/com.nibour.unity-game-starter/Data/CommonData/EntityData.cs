using UnityEngine;

namespace UnityGameStarter.CommonData
{   
    [System.Serializable]
    public class EntityData
    {
        public EntityId id;
        public Vector3 position;
        public Quaternion rotation;
        public Vector3 scale;
        public ActivateState activateState;
    }
}
