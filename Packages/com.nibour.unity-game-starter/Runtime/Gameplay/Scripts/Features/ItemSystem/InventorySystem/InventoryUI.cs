using System;
using System.Linq;
using UnityEngine;
using UnityGameStarter.Events;
using UnityGameStarter.RuntimeCore;

namespace UnityGameStarter.Gameplay.Item 
{
    [RequireComponent(typeof(EventListenerRegister))]
    public class InventoryUI : MonoBehaviour, IAutoEventListener
    {
        [SerializeField] private Inventory inventory;
        [SerializeField] private ItemUI uiPrefab;
        [SerializeField] private Transform content;

        private ItemUI[] _slots;

        [EventListener]
        private void Initialize(GameObjectInitialize initialize)
        {
            _slots = new ItemUI[inventory.MaxItemSlots];

            var trans = content? content : transform;

            var currentSlots = trans.GetComponentsInChildren<ItemUI>(true);

            if (currentSlots.Length > _slots.Length)
            {
                for (int i = _slots.Length; i < currentSlots.Length; i++)
                {
                    Destroy(currentSlots[i].gameObject);
                }

                Array.Resize(ref currentSlots, _slots.Length);
            }

            for (int i = 0; i < _slots.Length; i++) 
            {
                if (_slots[i] != null) continue;

                var slot = i < currentSlots.Length ? currentSlots[i] : null;

                if (slot == null) 
                {
                    if (uiPrefab == null)
                    {
                        Debug.LogError("ItemUI Prefab is not assigned.", this);
                        continue;
                    }

                    slot = Instantiate(uiPrefab, trans, false);
                }

                _slots[i] = slot;
            }
        }

        [EventListener]
        private void OnItemCollected(ItemCollectedEvent e) 
        {
            var data = e.item.Data;

            var existingSlot = _slots.FirstOrDefault(
                (x) => x != null && x.IsSet && x.Data.Name == data.Name);

            if (existingSlot && existingSlot.Stack < inventory.MaxItemStack)
            {
                existingSlot.SetItemNumber(e.currentStack);
                return;
            }

            foreach (var slot in _slots) 
            {
                if (slot == null) continue;

                if (!slot.IsSet)
                {
                    slot.SetUI(data);
                    break;
                }
            }
        }

        [EventListener]
        private void OnItemRemoved(ItemRemovedEvent e) 
        {
            foreach(var slot in _slots) 
            {
                if (slot == null || !slot.IsSet) continue;

                if (slot.Data.Name == e.item.name) 
                {
                    if (e.currentStack > 0)
                        slot.SetItemNumber(e.currentStack);
                    else
                        slot.Clear();
                }
            }
        }
    }
}