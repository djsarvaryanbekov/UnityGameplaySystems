using Project.Core.Stats;
using Project.Systems.Inventory;
using UnityEngine;

namespace Project.Systems.Equipment
{
    /// <summary>
    /// Equipment item. Inherits ItemData so it lives in inventory like any other item.
    /// Adds slot type and stat modifiers applied while equipped.
    /// </summary>
    [CreateAssetMenu(menuName = "Project/Items/Equipment", fileName = "NewEquipment")]
    public sealed class EquipmentItemData : ItemData
    {
        [SerializeField] private EquipmentSlotType _slotType = EquipmentSlotType.Weapon;
        [SerializeField] private StatModifier[] _modifiers;

        public EquipmentSlotType SlotType => _slotType;
        public StatModifier[] Modifiers => _modifiers;
    }
}
