using UnityEngine;

namespace UnityGameStarter.Gameplay.Item
{
    internal class ItemUI : MonoBehaviour
    {
        [SerializeField] private ItemUIData uiData;

        private ItemData _data;
        private int _stack = 0;

        public ItemData Data => _data;
        public int Stack => _stack;
        public bool IsSet { get; private set; }

        private void Awake()
        {
            UpdateNumberTextVisibility();
        }

        public void SetUI(ItemData data) 
        {
            _data = data;

            SetIcon(data.Icon, data.IconColor, data.IconMaterial);
            SetItemName(data.Name);
            SetItemDescription(data.Description);

            IsSet = true;
        }

        public void Clear()
        {
            _data = null;
            _stack = 0;
            uiData = null;
            IsSet = false;
        }

        public void SetIcon(ItemData data) 
        {
            _data = data;
            SetIcon(data.Icon, data.IconColor, data.IconMaterial);
        }

        private void SetIcon(Sprite newIcon, Color newColor, Material newMaterial = null) 
        {
            var icon = uiData.Icon;

            if (icon == null) return;

            icon.sprite = newIcon;
            icon.color = newColor;
            icon.material = newMaterial;
        }

        public void SetItemName(ItemData data) 
        {
            _data = data;
            SetItemName(data.Name);
        }

        private void SetItemName(string newName) 
        {
            var name = uiData.Name;

            if (name == null) return;

            name.SetText(newName);
        }

        public void SetItemDescription(ItemData data)
        {
            _data = data;
            SetItemDescription(data.Description);
        }

        private void SetItemDescription(string newDescription) 
        {
            var description = uiData.Description;

            if (description == null) return;

            description.SetText(newDescription);
        }

        public void SetItemNumber(int number)
        {
            _stack = number;
            var itemNumber = uiData.ItemNumber;

            if (itemNumber == null) return;

            itemNumber.SetText("{0}", number);
            UpdateNumberTextVisibility();
        }

        private void UpdateNumberTextVisibility() 
        {
            if (!uiData.ItemNumber) return;
            
            if (_stack > 1)
                uiData.ItemNumber.enabled = true;
            else
                uiData.ItemNumber.enabled = false;
        }
    }
}