using UnityEngine;
using UnityGameStarter.SingletonPattern;

namespace UnityGameStarter.SaveAndLoad
{
    public abstract class SaveLoadManager<TSingleton, TSaveStrategy> : Singleton<TSingleton>
        where TSingleton : SaveLoadManager<TSingleton, TSaveStrategy> where TSaveStrategy : SaveStrategy
    {
        protected abstract TSaveStrategy Strategy { get; }

        public void Save<TSavable, TSaveData>(TSavable savable)
            where TSavable : ISavable<TSaveData> where TSaveData : SaveData
        {
            ValidateStrategy();
            Strategy.Save<TSavable, TSaveData>(savable);
        }

        public TSaveData Load<TSaveData>(string fileName)  where TSaveData : SaveData
        {
            ValidateStrategy();
            return Strategy.Load<TSaveData>(fileName);
        }

        public void Load<TSavable, TSaveData>(TSavable savable) 
            where TSavable : ISavable<TSaveData> where TSaveData : SaveData
        {
            ValidateStrategy();
            savable.OnLoaded(Strategy.Load<TSaveData>(savable.FileName)); 
        }

        public void Delete(string fileName) 
        {
            ValidateStrategy();
            Strategy.Delete(fileName);
        }

        public void Delete<TSavable, TSaveData>(TSavable savable)
            where TSavable : ISavable<TSaveData> where TSaveData : SaveData
        {
            ValidateStrategy();
            Strategy.Delete(savable.FileName);
        }

        protected void ValidateStrategy() 
        {
            if (Strategy == null)
                throw new System.InvalidOperationException("Save Strategy is not defined!");
        }

        public string GetSavePath(bool print = false) 
        {
            if (Strategy is not FileSaveStrategy strategy) return null;
            
            string path = strategy.SavePath;

            if (print) Debug.Log(path);

            return path;
        }
    }
}