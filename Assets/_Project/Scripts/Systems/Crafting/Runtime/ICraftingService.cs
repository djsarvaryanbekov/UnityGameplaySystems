using Project.Systems.Inventory;

namespace Project.Systems.Crafting
{
    public interface ICraftingService
    {
        bool CanCraft(RecipeData recipe, IInventory inventory);
        CraftResult TryCraft(RecipeData recipe, IInventory inventory);
    }
}
