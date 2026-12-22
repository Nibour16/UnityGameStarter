using UnityEngine;

namespace UnityGameStarter.Gameplay.Object
{
    public class GhostReturnableEntity : MonoBehaviour
    {
        [SerializeField] private bool printLog = false;
        
        private void OnDestroy() 
        {
            EntityGhostManager.CollectGhost(gameObject, printLog);
        }
    }
}
