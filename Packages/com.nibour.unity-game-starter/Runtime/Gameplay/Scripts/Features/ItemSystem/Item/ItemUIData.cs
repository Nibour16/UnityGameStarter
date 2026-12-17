using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UnityGameStarter.Gameplay.Item
{
    [System.Serializable]
    public class ItemUIData
    {
        [SerializeField] private TMP_Text itemName;
        [SerializeField] private TMP_Text itemNumber;
        [SerializeField] private TMP_Text description;
        [SerializeField] private Image icon;

        public TMP_Text Name => itemName;
        public TMP_Text ItemNumber => itemNumber;
        public TMP_Text Description => description;
        public Image Icon => icon;
    }
}