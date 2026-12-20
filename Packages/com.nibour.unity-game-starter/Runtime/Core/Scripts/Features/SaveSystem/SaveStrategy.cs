using UnityEngine;

namespace UnityGameStarter.SaveAndLoad
{   
    public abstract class SaveStrategy
    {
        public abstract string FileType { get; }

        protected virtual string GetPath(string fileName) 
            => $"{Application.persistentDataPath}/{fileName}.{FileType}";

        protected internal abstract void Save<TSavable, TSaveData>(TSavable savable) 
            where TSavable : ISavable<TSaveData> where TSaveData : SaveData;

        protected internal abstract TSaveData Load<TSaveData>(string fileName) where TSaveData : SaveData;
    }
}