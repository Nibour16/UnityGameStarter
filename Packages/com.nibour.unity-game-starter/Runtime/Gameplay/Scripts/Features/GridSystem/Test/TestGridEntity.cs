using UnityEngine;

namespace UnityGameStarter.Gameplay.GridSystem.TestOnly
{
    public sealed class TestGridEntity : MonoBehaviour, IGridCollideEvent, IGridTriggerEvent, IGridSnappable
    {
        public void OnHit(GameObject other)
        {
            if (other.CompareTag("Player"))
                Debug.Log("Hey, you hit me, player!");
        }

        public void OnTriggered(GameObject other)
        {
            if (other.CompareTag("Player"))
                Debug.Log("Hey, you triggered me, player!");
        }

        public void OnSnapped(string snappedLayer, Vector3Int gridID, Vector3Int coord)
        {
            Debug.Log(
                $"Me as the entity '{gameObject.name}' has snapped into the layer '{snappedLayer}'.\n" +
                $"My world position is: {transform.position}, and my grid coordinate is: {coord}");
        }
    }
}