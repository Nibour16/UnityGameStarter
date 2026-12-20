namespace UnityGameStarter.SaveAndLoad
{
    public interface ISavable<T> where T : SaveData
    {
        string FileName { get; }
        T Capture();
        void OnLoaded(T data);
    }
}