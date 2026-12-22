using System.Collections.Generic;
using System.Linq;

using UnityEngine;

using UnityGameStarter.Math.TransformStatics;

namespace UnityGameStarter.Gameplay.Object
{
    public static class EntityGhostManager
    {
        private static readonly List<EntityData> _ghosts = new();
        public static IReadOnlyList<EntityData> Ghosts => _ghosts;

        public static EntityId[] GhostIds 
        {
            get 
            {
                List<EntityId> ids = new();

                foreach (var data in _ghosts)
                    ids.Add(data.id);

                return ids.ToArray();
            }
        }

        public static void CollectGhost(GameObject gameObject, bool printLog = false) 
        {
            if (!gameObject) 
            {
                Debug.LogError("The object is not exist or already destroyed");
                return;
            }

            if (GetGhostData(gameObject.GetEntityId()) != null) 
            {
                Debug.LogWarning("The object is already collected");
                return;
            }

            if (printLog)
                Debug.Log($"Collection successfully: {gameObject}");

            _ghosts.Add(EntityData.GetGhostData(gameObject));
        }

        public static EntityData GetGhostData(EntityId id) => _ghosts.FirstOrDefault((x) => x.id == id);

        public static GameObject ReviveGhost(EntityId id, GameObject reference) 
        {
            var data = GetGhostData(id);

            if (data == null) 
            {
                Debug.Log($"Invalid entity id detected: {id}");
                return null;
            }

            if (!reference) 
            {
                Debug.Log($"Reference is invalid");
                return null;
            }

            var obj = UnityEngine.Object.Instantiate(reference);

            obj.transform.SetPositionAndRotation(data.position, data.rotation);
            obj.transform.SetLossyScale(data.scale);

            _ghosts.Remove(data);

            return obj;
        }
    }
}
