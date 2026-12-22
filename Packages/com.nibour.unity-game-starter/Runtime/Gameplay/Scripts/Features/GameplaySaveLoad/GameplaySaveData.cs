using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityGameStarter.Gameplay.Object;
using UnityGameStarter.SaveAndLoad;

namespace UnityGameStarter.Gameplay.GameplaySaveLoad
{
    [System.Serializable]
    public class GameplaySaveData : SaveData
    {
        private readonly List<EntityData> _entities = new();
        public IReadOnlyList<EntityData> Entities => _entities;

        public void AddData(EntityData data) => _entities.Add(data);
        public void RemoveData(EntityData data) => _entities.Remove(data);
        public void Clear() => _entities.Clear();
        public bool HasData(EntityId id) => _entities.Any((x) => x != null && x.id == id);
    }
}