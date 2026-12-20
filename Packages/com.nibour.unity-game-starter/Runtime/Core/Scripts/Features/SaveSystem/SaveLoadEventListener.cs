using System;
using UnityEngine;
using UnityGameStarter.Events;

namespace UnityGameStarter.SaveAndLoad
{
    public class SaveEvent<TSavable, TSaveData> where TSavable : ISavable where TSaveData : SaveData
    {
        public readonly TSavable savable;
        public readonly Func<TSavable, TSaveData> factory;

        public SaveEvent(TSavable savable, Func<TSavable, TSaveData> factory)
        {
            this.savable = savable;
            this.factory = factory;
        }
    }

    public class LoadEvent<TSaveData> where TSaveData : SaveData
    {
        public readonly string fileName;

        public LoadEvent(string fileName)
        {
            this.fileName = fileName;
        }
    }

    [RequireComponent(typeof(EventListenerRegister))]
    public abstract class SaveLoadEventListener<TSingleton, TSaveStrategy, TSavable, TSaveData> : 
        SaveLoadManager<TSingleton, TSaveStrategy>, IAutoEventListener
        where TSingleton : SaveLoadEventListener<TSingleton, TSaveStrategy, TSavable, TSaveData>
        where TSaveStrategy : SaveStrategy where TSavable : ISavable where TSaveData : SaveData
    {
        [EventListener]
        private void Save(SaveEvent<TSavable, TSaveData> e) 
        {
            Save(e.savable, e.factory);
        }

        [EventListener]
        private void Load(LoadEvent<TSaveData> e) 
        {
            Load<TSaveData>(e.fileName);
        }
    }
}
