using UnityEngine;

namespace UnityGameStarter.EditorUtilities
{
    [System.Serializable]
    public abstract class AssetBatcher<TSettings, TItem> where TSettings : class
    {
        protected readonly TSettings settings;

        public AssetBatcher(TSettings settings)
        {
            this.settings = settings;
        }

        public abstract void Process(TItem item);
    }
}
