using UnityEngine;
using UnityGameStarter.CommonData;

namespace UnityGameStarter.Gameplay 
{
    [CreateAssetMenu(fileName = "GameplayData", menuName = SOMenuPathData.gameplay + "/GameplayData")]
    public class GameplayData : ScriptableObject
    {
        [Min(0f)] public float gameTimeScale = 1f;

        public readonly float initialGameTimeScale = 1f;

        public GameplayData()
        {
            initialGameTimeScale = gameTimeScale;
        }
    }
}