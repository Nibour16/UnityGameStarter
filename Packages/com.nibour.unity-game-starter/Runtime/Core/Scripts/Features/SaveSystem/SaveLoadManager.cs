using System;
using UnityGameStarter.SingletonPattern;

namespace UnityGameStarter.SaveAndLoad
{
    public abstract class SaveLoadManager<TSingleton, TSaveStrategy> : Singleton<TSingleton>
        where TSingleton : SaveLoadManager<TSingleton, TSaveStrategy> where TSaveStrategy : SaveStrategy
    {
        protected abstract TSaveStrategy Strategy { get; }

        public void Save<TSavable, TSaveData>(TSavable savable, Func<TSavable, TSaveData> factory)
            where TSavable : ISavable where TSaveData : SaveData
        {
            ValidateStrategy();
            Strategy.Save(savable, factory);
        }

        public TSaveData Load<TSaveData>(string fileName) where TSaveData : SaveData
        {
            ValidateStrategy();
            return Strategy.Load<TSaveData>(fileName); 
        }

        protected void ValidateStrategy() 
        {
            if (Strategy == null)
                throw new ArgumentNullException("Save Strategy is not defined!");
        }
    }
}