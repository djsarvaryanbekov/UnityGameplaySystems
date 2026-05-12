using System;
using System.Collections.Generic;
using Project.Core.Events;
using Project.Systems.Save;

namespace Project.Systems.Inventory
{
    /// <summary>
    /// Fixed-capacity inventory. Stacks up to ItemData.MaxStack per slot.
    /// Publishes ItemAddedEvent / ItemRemovedEvent for cross-system listeners.
    /// </summary>
    public sealed class InventoryService : IInventory, ISaveable
    {
        private readonly InventorySlot[] _slots;
        private readonly IEventBus _bus;
        private readonly ItemRegistry _registry;

        public event Action<int> OnSlotChanged;
        public event Action OnInventoryChanged;

        public int Capacity => _slots.Length;
        public IReadOnlyList<InventorySlot> Slots => _slots;
        public string SaveKey => "inventory";

        public InventoryService(int capacity, IEventBus bus, ItemRegistry registry)
        {
            if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));
            _slots = new InventorySlot[capacity];
            _bus = bus;
            _registry = registry;
        }

        public int TryAdd(ItemData item, int amount = 1)
        {
            if (item == null || amount <= 0) return 0;
            int remaining = amount;

            // 1) Top up existing stacks first.
            if (item.IsStackable)
            {
                for (int i = 0; i < _slots.Length && remaining > 0; i++)
                {
                    if (_slots[i].Item != item) continue;
                    int space = item.MaxStack - _slots[i].Amount;
                    if (space <= 0) continue;

                    int put = Math.Min(space, remaining);
                    _slots[i].Amount += put;
                    remaining -= put;
                    OnSlotChanged?.Invoke(i);
                }
            }

            // 2) Drop the rest into empty slots.
            for (int i = 0; i < _slots.Length && remaining > 0; i++)
            {
                if (!_slots[i].IsEmpty) continue;

                int put = Math.Min(item.MaxStack, remaining);
                _slots[i] = new InventorySlot { Item = item, Amount = put };
                remaining -= put;
                OnSlotChanged?.Invoke(i);
            }

            int added = amount - remaining;
            if (added > 0) _bus?.Publish(new ItemAddedEvent(item, added));
            return added;
        }

        public int TryRemove(ItemData item, int amount = 1)
        {
            if (item == null || amount <= 0) return 0;
            int remaining = amount;

            for (int i = 0; i < _slots.Length && remaining > 0; i++)
            {
                if (_slots[i].Item != item) continue;

                int take = Math.Min(_slots[i].Amount, remaining);
                _slots[i].Amount -= take;
                remaining -= take;

                if (_slots[i].Amount <= 0) _slots[i] = InventorySlot.Empty;
                OnSlotChanged?.Invoke(i);
            }

            int removed = amount - remaining;
            if (removed > 0) _bus?.Publish(new ItemRemovedEvent(item, removed));
            return removed;
        }

        public int CountOf(ItemData item)
        {
            if (item == null) return 0;
            int total = 0;
            for (int i = 0; i < _slots.Length; i++)
                if (_slots[i].Item == item) total += _slots[i].Amount;
            return total;
        }

        public bool Has(ItemData item, int amount = 1) => CountOf(item) >= amount;

        // ----- ISaveable -----

        public object CaptureState()
        {
            var dto = new InventorySaveData { Slots = new InventorySaveData.SlotDto[_slots.Length] };
            for (int i = 0; i < _slots.Length; i++)
            {
                dto.Slots[i] = new InventorySaveData.SlotDto
                {
                    ItemId = _slots[i].Item != null ? _slots[i].Item.Id.ToString() : null,
                    Amount = _slots[i].Amount
                };
            }
            return dto;
        }

        public void RestoreState(object state)
        {
            for (int i = 0; i < _slots.Length; i++) _slots[i] = InventorySlot.Empty;

            if (state is string json && !string.IsNullOrEmpty(json) && _registry != null)
            {
                var dto = UnityEngine.JsonUtility.FromJson<InventorySaveData>(json);
                if (dto?.Slots != null)
                {
                    int n = System.Math.Min(dto.Slots.Length, _slots.Length);
                    for (int i = 0; i < n; i++)
                    {
                        var item = string.IsNullOrEmpty(dto.Slots[i].ItemId) ? null : _registry.Resolve(dto.Slots[i].ItemId);
                        _slots[i] = new InventorySlot { Item = item, Amount = item != null ? dto.Slots[i].Amount : 0 };
                    }
                }
            }
            OnInventoryChanged?.Invoke();
        }
    }
}
