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

        internal GameObject item;

        public string Name => itemName;
        public string Description => description;
        public Sprite Icon => icon;
        public Color IconColor => iconColor;
        public Material IconMaterial => iconMaterial;

        public GameObject Item => item;
    }
}