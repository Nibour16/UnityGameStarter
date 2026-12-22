namespace UnityGameStarter.SaveAndLoad
{   
    public abstract class SaveStrategy
    {
        protected internal abstract void Save<TSavable, TSaveData>(TSavable savable) 
            where TSavable : ISavable<TSaveData> where TSaveData : SaveData;

        protected internal abstract TSaveData Load<TSaveData>(string fileName) where TSaveData : SaveData;

        protected internal abstract bool Delete(string fileName);
    }
}