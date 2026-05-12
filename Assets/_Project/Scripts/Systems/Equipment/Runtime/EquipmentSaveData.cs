using System;

namespace Project.Systems.Equipment
{
    [Serializable]
    public sealed class EquipmentSaveData
    {
        [Serializable]
        public struct SlotDto { public EquipmentSlotType Slot; public string ItemId; }
        public SlotDto[] Equipped;
    }
}
