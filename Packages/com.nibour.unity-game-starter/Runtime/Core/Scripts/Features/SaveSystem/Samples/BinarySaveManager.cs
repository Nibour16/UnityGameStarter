using UnityEngine;
using UnityGameStarter.SingletonPattern;

namespace UnityGameStarter.SaveAndLoad 
{
    [RuntimeSingleton]
    public class BinarySaveManager : SaveLoadManager<BinarySaveManager, BinarySaveStrategy>
    {
        protected override BinarySaveStrategy Strategy => new();
    }
}