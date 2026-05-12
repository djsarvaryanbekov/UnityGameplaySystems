using System;
using System.Collections.Generic;

namespace Project.Systems.Inventory
{
    public interface IInventory
    {
        event Action<int> OnSlotChanged;
        event Action OnInventoryChanged;

        int Capacity { get; }
        IReadOnlyList<InventorySlot> Slots { get; }

        int TryAdd(ItemData item, int amount = 1);
        int TryRemove(ItemData item, int amount = 1);
        int CountOf(ItemData item);
        bool Has(ItemData item, int amount = 1);
    }
}
