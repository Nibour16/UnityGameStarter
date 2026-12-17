using System.Collections.Generic;
using System.Linq;

using UnityEngine;
using UnityGameStarter.Events;
using static Codice.Client.Common.Connection.AskCredentialsToUser;

namespace UnityGameStarter.Gameplay.Item 
{
    public class InventorySlot 
    {
        public ItemData data;
        public int number;
    }
    
    public class Inventory : MonoBehaviour
    {
        [SerializeField, Min(1)] private int maxItemSlots = 10;
        [SerializeField, Range(1, float.MaxValue)] private int maxItemStack = 99;

        private readonly List<InventorySlot> _slots;
        public int MaxItemSlots => maxItemSlots;
        public int MaxItemStack => maxItemStack;

        [System.Obsolete("TryAddItem is obsolete, use AddItem instead")]
        public bool TryAddItem(BaseItem item, out string reason) => AddItem(item, out reason);

        public void AddItem(BaseItem item, int number, out string[] reasons) 
        {
            List<string> reasonList = new();
            
            for (int i = 0; i < number; i++) 
            {
                AddItem(item, out string reason);
                reasonList.Add(reason);
            }

            reasons = reasonList.ToArray();
        }

        public bool AddItem(BaseItem item, out string reason) 
        {
            if (item == null || item.Data == null)
            {
                reason = "Invalid Item";
                return false;
            }

            var slot = _slots.Find(x => x.data == item.Data);

            if (slot != null && slot.number < maxItemStack)
                slot.number++;
            else
            {
                if (_slots.Count >= maxItemSlots)
                {
                    reason = "Inventory is full";
                    return false;
                }

                slot = new InventorySlot { data = item.Data, number = 1 };
                _slots.Add(slot);
            }

            reason = "Success";
            item.OnAdded();
            EventManager.Instance.Publish(new ItemCollectedEvent(item, slot.number, reason));
            return true;
        }

        public bool RemoveItem(BaseItem item, int number)
        {
            RemoveItem(item, number, out var success);
            return !success.Contains(false);
        }

        public void RemoveItem(BaseItem item, int number, out bool[] success) 
        {
            List<bool> successList = new();

            for (int i = 0; i < number; i++)
                successList.Add(RemoveItem(item));

            success = successList.ToArray();
        }

        public bool RemoveItem(BaseItem item)
        {
            if (item == null || item.Data == null) return false;

            var slot = _slots.Find(x => x.data == item.Data);

            if (slot == null) return false;

            slot.number--;

            if (slot.number <= 0) _slots.Remove(slot);

            item.OnRemoved();
            EventManager.Instance.Publish(new ItemRemovedEvent(item, slot.number));

            return true;
        }

        public ItemData GetItemData(string itemName) 
        {
            if (string.IsNullOrEmpty(itemName)) return null;

            var slot = _slots.FirstOrDefault(x => x.data != null && x.data.Name == itemName);

            if (slot == null) 
            {
                Debug.LogError($"Cannot find item {itemName}. ");
                return null;
            }

            return slot.data;
        }

        public ItemData GetItemData(BaseItem item) 
        {
            if (item == null || item.Data == null) return null;

            var slot = _slots.FirstOrDefault(x => x.data == item.Data);

            if (slot == null)
            {
                Debug.LogError($"Cannot find item {item}. ");
                return null;
            }

            return slot.data;
        }

        public int GetItemCount(BaseItem item)
        {
            if (item == null || item.Data == null) return 0;

            return _slots.Where(x => x.data == item.Data).Sum(x => x.number);
        }

        public bool HasItem(BaseItem item) => GetItemCount(item) > 0;
    }
}