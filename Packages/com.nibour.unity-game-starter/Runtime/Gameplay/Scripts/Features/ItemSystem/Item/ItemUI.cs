using UnityEngine;

namespace UnityGameStarter.Gameplay.Item
{
    public class ItemUI : MonoBehaviour
    {
        [SerializeField] private ItemUIData uiData;
        [SerializeField] private Color initialColor;

        private ItemData _data;
        private int _stack = 0;

        public ItemData Data => _data;
        public int Stack => _stack;
        public bool IsSet { get; private set; }

        private void Awake()
        {
            if (!_data)
                uiData.Icon.color = initialColor;
            
            UpdateNumberTextVisibility();
        }

        internal void SetUI(ItemData data) 
        {
            _data = data;

            SetIcon(data.Icon, data.IconColor, data.IconMaterial);
            SetItemName(data.Name);
            SetItemNumber(1);
            SetItemDescription(data.Description);

            IsSet = true;
        }

        internal void Clear()
        {
            uiData.Icon.color = initialColor;
            uiData.Icon.sprite = null;

            _data = null;
            _stack = 0;
            IsSet = false;
        }

        internal void SetItemNumber(ItemData data, int number)
        {
            _data = data;
            SetItemNumber(number);
        }

        internal void SetItemNumber(int number)
        {
            _stack = number;
            var itemNumber = uiData.ItemNumber;

            if (itemNumber == null) return;

            itemNumber.SetText("{0}", number);
            UpdateNumberTextVisibility();

            if (_stack <= 0)
                Clear();
        }

        private void SetIcon(Sprite newIcon, Color newColor, Material newMaterial = null) 
        {
            var icon = uiData.Icon;

            if (icon == null) return;

            icon.sprite = newIcon;
            icon.color = newColor;
            icon.material = newMaterial;
        }

        private void SetItemName(string newName) 
        {
            var name = uiData.Name;

            if (name == null) return;

            name.SetText(newName);
        }

        private void SetItemDescription(string newDescription) 
        {
            var description = uiData.Description;

            if (description == null) return;

            description.SetText(newDescription);
        }

        private void UpdateNumberTextVisibility() 
        {
            if (uiData == null || !uiData.ItemNumber) return;
            
            if (_stack > 1)
                uiData.ItemNumber.enabled = true;
            else
                uiData.ItemNumber.enabled = false;
        }
    }
}