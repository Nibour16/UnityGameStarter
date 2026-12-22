using System;
using System.IO;

namespace UnityGameStarter.SaveAndLoad
{
    public class BinarySaveStrategy : FileSaveStrategy
    {
        public override string FileType => "binary";

        protected internal override void Save<TSavable, TSaveData>(TSavable savable)
        {
            TSaveData data = savable.Capture();

            if (data is not IBinarySaveData serializable)
                throw new InvalidOperationException(
                    $"{typeof(TSaveData).Name} does not implement IBinarySerializable.");

            using FileStream stream = new(GetPath(savable.FileName), FileMode.Create);
            using BinaryWriter writer = new(stream);

            serializable.Write(writer);
        }

        protected internal override TSaveData Load<TSaveData>(string fileName)
        {
            string path = GetPath(fileName);

            if (!File.Exists(path))
                throw new FileNotFoundException($"Save file is not found in {path}");

            TSaveData data = Activator.CreateInstance<TSaveData>();

            if (data is not IBinarySaveData serializable)
                throw new InvalidOperationException(
                    $"{typeof(TSaveData).Name} does not implement IBinarySerializable.");

            using FileStream stream = new(path, FileMode.Open);
            using BinaryReader reader = new(stream);

            serializable.Read(reader);

            return data;
        }
    }
}