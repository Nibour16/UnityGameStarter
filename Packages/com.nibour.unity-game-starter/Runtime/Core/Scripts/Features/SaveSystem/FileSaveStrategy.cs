using System.IO;
using UnityEngine;

namespace UnityGameStarter.SaveAndLoad
{
    public abstract class FileSaveStrategy : SaveStrategy
    {
        public virtual string SavePath => Application.persistentDataPath;
        public abstract string FileType { get; }

        protected virtual string GetPath(string fileName)
            => $"{SavePath}/{fileName}.{FileType}";

        protected internal override bool Delete(string fileName)
        {
            string path = GetPath(fileName);

            if (!File.Exists(path)) return false;

            File.Delete(path);
            return true;
        }
    }
}
