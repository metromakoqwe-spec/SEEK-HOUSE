
using System;
using System.Collections.Generic;
using UnityEngine;

namespace SeekHouse.Player
{
    public enum ItemType
    {
        Flashlight,
        SmokeGrenade,
        FlashGrenade,
        SoundDecoy,
        Adrenaline
    }

    [Serializable]
    public class InventorySlot
    {
        public ItemType itemType;
        public int amount;
    }

    public sealed class PlayerInventory : MonoBehaviour
    {
        [SerializeField] private int maxSlots = 5;
        [SerializeField] private List<InventorySlot> slots = new List<InventorySlot>();

        public IReadOnlyList<InventorySlot> Slots => slots;

        public event Action OnInventoryChanged;

        public bool AddItem(ItemType item, int amount = 1)
        {
            if (amount <= 0)
                return false;

            InventorySlot existing = slots.Find(x => x.itemType == item);

            if (existing != null)
            {
                existing.amount += amount;
            }
            else
            {
                if (slots.Count >= maxSlots)
                    return false;

                slots.Add(new InventorySlot
                {
                    itemType = item,
                    amount = amount
                });
            }

            OnInventoryChanged?.Invoke();
            return true;
        }

        public bool RemoveItem(ItemType item, int amount = 1)
        {
            if (amount <= 0)
                return false;

            InventorySlot existing = slots.Find(x => x.itemType == item);

            if (existing == null || existing.amount < amount)
                return false;

            existing.amount -= amount;

            if (existing.amount <= 0)
                slots.Remove(existing);

            OnInventoryChanged?.Invoke();
            return true;
        }

        public int GetAmount(ItemType item)
        {
            InventorySlot existing = slots.Find(x => x.itemType == item);
            return existing == null ? 0 : existing.amount;
        }

        public void ClearInventory()
        {
            slots.Clear();
            OnInventoryChanged?.Invoke();
        }
    }
}
