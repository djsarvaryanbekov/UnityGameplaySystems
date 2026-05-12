using System;
using System.Collections.Generic;
using Project.Core.Events;
using Project.Core.Stats;
using Project.Systems.Inventory;
using Project.Systems.Save;

namespace Project.Systems.Equipment
{
    /// <summary>
    /// Manages equipment slots, applies/removes stat modifiers, round-trips items with Inventory.
    /// Depends on IInventory; Inventory has zero awareness of this class.
    /// </summary>
    public sealed class EquipmentService : IEquipmentService, ISaveable
    {
        private readonly Dictionary<EquipmentSlotType, EquipmentItemData> _equipped = new();
        private readonly IInventory _inventory;
        private readonly IPlayerStats _stats;
        private readonly IEventBus _bus;
        private readonly ItemRegistry _registry;

        public event Action<EquipmentSlotType> OnEquipmentChanged;
        public string SaveKey => "equipment";

        public EquipmentService(IInventory inventory, IPlayerStats stats, IEventBus bus, ItemRegistry registry)
        {
            _inventory = inventory ?? throw new ArgumentNullException(nameof(inventory));
            _stats = stats ?? throw new ArgumentNullException(nameof(stats));
            _bus = bus;
            _registry = registry;
        }

        public EquipmentItemData GetEquipped(EquipmentSlotType slot) =>
            _equipped.TryGetValue(slot, out var item) ? item : null;

        public bool TryEquip(EquipmentItemData item)
        {
            if (item == null) return false;

            var slot = item.SlotType;
            var current = GetEquipped(slot);

            if (_inventory.TryRemove(item, 1) != 1) return false;

            if (current != null)
            {
                ApplyModifiers(current, add: false);
                int returned = _inventory.TryAdd(current, 1);
                if (returned != 1)
                {
                    // Rollback: inventory full during swap.
                    ApplyModifiers(current, add: true);
                    _inventory.TryAdd(item, 1);
                    return false;
                }
            }

            _equipped[slot] = item;
            ApplyModifiers(item, add: true);

            OnEquipmentChanged?.Invoke(slot);
            _bus?.Publish(new EquipmentChangedEvent(slot, item));
            return true;
        }

        public bool TryUnequip(EquipmentSlotType slot)
        {
            var current = GetEquipped(slot);
            if (current == null) return false;

            if (_inventory.TryAdd(current, 1) != 1) return false;

            ApplyModifiers(current, add: false);
            _equipped.Remove(slot);

            OnEquipmentChanged?.Invoke(slot);
            _bus?.Publish(new EquipmentChangedEvent(slot, null));
            return true;
        }

        private void ApplyModifiers(EquipmentItemData item, bool add)
        {
            if (item.Modifiers == null) return;
            if (add)
            {
                foreach (var mod in item.Modifiers) _stats.AddModifier(item, mod);
            }
            else
            {
                // Source-tagged removal: the EquipmentItemData SO itself is the source token.
                _stats.RemoveModifiersFromSource(item);
            }
        }

        // ----- ISaveable -----

        public object CaptureState()
        {
            var dto = new EquipmentSaveData { Equipped = new EquipmentSaveData.SlotDto[_equipped.Count] };
            int i = 0;
            foreach (var kvp in _equipped)
            {
                dto.Equipped[i++] = new EquipmentSaveData.SlotDto
                {
                    Slot = kvp.Key,
                    ItemId = kvp.Value.Id.ToString()
                };
            }
            return dto;
        }

        public void RestoreState(object state)
        {
            foreach (var kvp in _equipped) ApplyModifiers(kvp.Value, add: false);
            _equipped.Clear();

            if (state is string json && !string.IsNullOrEmpty(json) && _registry != null)
            {
                var dto = UnityEngine.JsonUtility.FromJson<EquipmentSaveData>(json);
                if (dto?.Equipped != null)
                {
                    foreach (var entry in dto.Equipped)
                    {
                        if (string.IsNullOrEmpty(entry.ItemId)) continue;
                        var resolved = _registry.Resolve(entry.ItemId);
                        if (resolved is EquipmentItemData equip)
                        {
                            _equipped[entry.Slot] = equip;
                            ApplyModifiers(equip, add: true);
                        }
                    }
                }
            }

            foreach (EquipmentSlotType slot in System.Enum.GetValues(typeof(EquipmentSlotType)))
                OnEquipmentChanged?.Invoke(slot);
        }
    }
}
