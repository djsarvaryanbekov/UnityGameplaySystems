using System;

namespace Project.Systems.Equipment
{
    public interface IEquipmentService
    {
        event Action<EquipmentSlotType> OnEquipmentChanged;

        EquipmentItemData GetEquipped(EquipmentSlotType slot);
        bool TryEquip(EquipmentItemData item);
        bool TryUnequip(EquipmentSlotType slot);
    }
}
