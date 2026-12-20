using System.IO;

namespace UnityGameStarter.SaveAndLoad
{
    public interface IBinarySaveData
    {
        void Write(BinaryWriter writer);
        void Read(BinaryReader reader);
    }
}