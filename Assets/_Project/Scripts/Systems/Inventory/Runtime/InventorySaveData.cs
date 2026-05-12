using System;

namespace Project.Systems.Inventory
{
    [Serializable]
    public sealed class InventorySaveData
    {
        [Serializable]
        public struct SlotDto { public string ItemId; public int Amount; }

        public SlotDto[] Slots;
    }
}
