using UnityEngine;
using UnityGameStarter.CommonData;

namespace UnityGameStarter.Gameplay.Item 
{
    [CreateAssetMenu(fileName = "ItemData", menuName = SOMenuPathData.gameplay + "/Item Data")]
    public class ItemData : ScriptableObject
    {
        [Header("Basic Properties")]
        [SerializeField] private string itemName;
        [SerializeField] private string description;
        [SerializeField] private Sprite icon;

        [Header("Advanced")]
        [SerializeField] private Color iconColor = Color.white;
        [SerializeField] private Material iconMaterial;
        [SerializeField] private ScriptableObject advancedData;

        internal GameObject item;

        private string _name;
        private Sprite _icon;

        public string Name 
        {
            get 
            {
                if (string.IsNullOrEmpty(itemName)) return itemName;

                return _name;
            }
            internal set => _name = value;
        }
        public string Description => description;
        public Sprite Icon 
        {
            get 
            {
                if (icon) return icon;

                return _icon;
            }
            internal set => _icon = value;
        }
        public Color IconColor => iconColor;
        public Material IconMaterial => iconMaterial;

        public GameObject Item => item;

        public T GetAdvancedData<T>() where T : ScriptableObject 
        {
            if (advancedData is not T data) return null;

            return data;
        }
    }
}