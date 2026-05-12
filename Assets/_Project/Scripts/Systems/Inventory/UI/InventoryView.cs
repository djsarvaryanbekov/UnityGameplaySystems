using System;
using Project.Core;
using Project.Core.Input;
using Project.Systems.Equipment;
using UnityEngine;

namespace Project.Systems.Inventory.UI
{
    /// <summary>
    /// Inventory panel. Spawns one slot view per slot, subscribes to changes,
    /// toggles visibility on I, dispatches clicks to the right system (equipment for equip items).
    /// </summary>
    public sealed class InventoryView : MonoBehaviour
    {
        [SerializeField] private GameObject _root;
        [SerializeField] private Transform _slotsParent;
        [SerializeField] private InventorySlotView _slotPrefab;

        private IInventory _inventory;
        private IInputProvider _input;
        private InventorySlotView[] _slotViews;

        // Stored delegates for clean subscribe/unsubscribe.
        private Action<int> _onSlotChanged;
        private Action _onInventoryChanged;
        private Action _onInventoryToggled;

        private void Start()
        {
            _inventory = ServiceLocator.Get<IInventory>();
            _input = ServiceLocator.Get<IInputProvider>();

            BuildSlots();
            RefreshAll();

            _onSlotChanged = OnSlotChanged;
            _onInventoryChanged = RefreshAll;
            _onInventoryToggled = Toggle;

            _inventory.OnSlotChanged += _onSlotChanged;
            _inventory.OnInventoryChanged += _onInventoryChanged;
            _input.InventoryToggled += _onInventoryToggled;

            if (_root != null) _root.SetActive(false);
        }

        private void OnDestroy()
        {
            if (_inventory != null)
            {
                _inventory.OnSlotChanged -= _onSlotChanged;
                _inventory.OnInventoryChanged -= _onInventoryChanged;
            }
            if (_input != null) _input.InventoryToggled -= _onInventoryToggled;
        }

        private void BuildSlots()
        {
            _slotViews = new InventorySlotView[_inventory.Capacity];
            for (int i = 0; i < _inventory.Capacity; i++)
            {
                var view = Instantiate(_slotPrefab, _slotsParent);
                view.name = $"Slot_{i}";
                view.Initialize(i);
                view.OnClicked += OnSlotClicked;
                _slotViews[i] = view;
            }
        }

        private void OnSlotClicked(int index)
        {
            var slot = _inventory.Slots[index];
            if (slot.IsEmpty) return;

            // UI-layer dispatch: equipment items route to the equipment service.
            // Services themselves never type-check item subclasses; UI may.
            if (slot.Item is EquipmentItemData equip
                && ServiceLocator.TryGet<IEquipmentService>(out var equipment))
            {
                equipment.TryEquip(equip);
            }
        }

        private void OnSlotChanged(int index)
        {
            if (index < 0 || index >= _slotViews.Length) return;
            _slotViews[index].Set(_inventory.Slots[index]);
        }

        private void RefreshAll()
        {
            for (int i = 0; i < _slotViews.Length; i++) _slotViews[i].Set(_inventory.Slots[i]);
        }

        private void Toggle()
        {
            if (_root == null) return;
            _root.SetActive(!_root.activeSelf);
        }
    }
}
