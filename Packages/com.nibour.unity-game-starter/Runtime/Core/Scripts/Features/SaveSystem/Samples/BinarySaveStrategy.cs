using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace UnityGameStarter.SaveAndLoad
{
    public class BinarySaveStrategy : SaveStrategy
    {
        public override string FileType => "binary";

        protected internal override void Save<TSavable, TSaveData>(
            TSavable savable, System.Func<TSavable, TSaveData> factory)
        {
            BinaryFormatter formatter = new();
            
            FileStream stream = new(GetPath(savable.FileName), FileMode.Create);

            TSaveData data = factory(savable);
            formatter.Serialize(stream, data);
            stream.Close();
        }

        protected internal override TSaveData Load<TSaveData>(string fileName)
        {
            string path = GetPath(fileName);

            if (!File.Exists(path))
                throw new FileNotFoundException($"Save file is not found in {path}");

            BinaryFormatter formatter = new();
            FileStream stream = new(path, FileMode.Open);

            var data = formatter.Deserialize(stream) as TSaveData;
            stream.Close();

            return data;
        }
    }
}