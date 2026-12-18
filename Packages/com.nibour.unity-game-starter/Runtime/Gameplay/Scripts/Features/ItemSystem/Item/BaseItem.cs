using UnityEngine;

namespace UnityGameStarter.Gameplay.Item 
{
    public abstract class BaseItem : MonoBehaviour 
    {
        [SerializeField] protected ItemData data;

        public ItemData Data => data;
        
        protected virtual void Awake() 
        {
            data.item = gameObject;
            data.Name = gameObject.name;

            if (TryGetComponent<SpriteRenderer>(out var renderer))
                data.Icon = renderer.sprite;
        }
    }
}