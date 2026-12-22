using UnityEngine;
using UnityGameStarter.ActivateDataStatics;
using UnityGameStarter.CommonData;

namespace UnityGameStarter.Gameplay.Object
{   
    [System.Serializable]
    public class EntityData
    {
        public EntityId id;
        public Vector3 position;
        public Quaternion rotation;
        public Vector3 scale;
        public ActivateState activateState;

        public void SetData(GameObject obj) 
        {
            id = obj.GetEntityId();
            position = obj.transform.position;
            rotation = obj.transform.rotation;
            scale = obj.transform.lossyScale;
            activateState = obj.GetActivateState();
        }

        public static EntityData GetGhostData(GameObject ghost)
        {
            var data = new EntityData();

            data.SetData(ghost);
            data.activateState = ActivateState.Destroy;

            return data;
        }
    }
}