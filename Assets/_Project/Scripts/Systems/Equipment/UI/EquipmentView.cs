using System;
using Project.Core;
using Project.Core.Stats;
using TMPro;
using UnityEngine;

namespace Project.Systems.Equipment.UI
{
    /// <summary>
    /// Equipment panel. Three slots wired in the inspector. Displays player's current stat totals
    /// so the effect of equip/unequip is immediately visible.
    /// </summary>
    public sealed class EquipmentView : MonoBehaviour
    {
        [SerializeField] private EquipmentSlotView[] _slotViews;
        [SerializeField] private TMP_Text _statsLabel;

        private IEquipmentService _equipment;
        private IPlayerStats _stats;

        private Action<EquipmentSlotType> _onEquipmentChanged;
        private Action<StatType> _onStatsChanged;

        private void Start()
        {
            _equipment = ServiceLocator.Get<IEquipmentService>();
            _stats = ServiceLocator.Get<IPlayerStats>();

            foreach (var view in _slotViews)
            {
                view.OnClicked += OnSlotClicked;
                view.Set(_equipment.GetEquipped(view.Slot));
            }

            _onEquipmentChanged = OnEquipmentChanged;
            _onStatsChanged = _ => RefreshStats();

            _equipment.OnEquipmentChanged += _onEquipmentChanged;
            _stats.OnChanged += _onStatsChanged;
            RefreshStats();
        }

        private void OnDestroy()
        {
            if (_equipment != null) _equipment.OnEquipmentChanged -= _onEquipmentChanged;
            if (_stats != null) _stats.OnChanged -= _onStatsChanged;
        }

        private void OnSlotClicked(EquipmentSlotType slot) => _equipment.TryUnequip(slot);

        private void OnEquipmentChanged(EquipmentSlotType slot)
        {
            foreach (var view in _slotViews)
                if (view.Slot == slot) view.Set(_equipment.GetEquipped(slot));
        }

        private void RefreshStats()
        {
            if (_statsLabel == null) return;
            _statsLabel.text =
                $"HP {_stats.GetValue(StatType.MaxHealth)}   " +
                $"MP {_stats.GetValue(StatType.MaxMana)}   " +
                $"ATK {_stats.GetValue(StatType.Attack)}   " +
                $"DEF {_stats.GetValue(StatType.Defense)}   " +
                $"SPD {_stats.GetValue(StatType.MoveSpeed)}";
        }
    }
}
