namespace Project.Systems.Inventory
{
    public struct InventorySlot
    {
        public ItemData Item;
        public int Amount;

        public bool IsEmpty => Item == null || Amount <= 0;
        public static InventorySlot Empty => default;
    }
}
