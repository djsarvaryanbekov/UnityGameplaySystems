using Project.Core.Events;
using Project.Systems.Inventory;

namespace Project.Systems.Crafting
{
    /// <summary>
    /// Stateless. Validates a recipe against an inventory, consumes ingredients atomically,
    /// adds result, publishes ItemCraftedEvent. Same instance can serve multiple stations.
    /// </summary>
    public sealed class CraftingService : ICraftingService
    {
        private readonly IEventBus _bus;
        public CraftingService(IEventBus bus) => _bus = bus;

        public bool CanCraft(RecipeData recipe, IInventory inventory)
        {
            if (recipe == null || inventory == null || recipe.Result == null) return false;
            if (recipe.Ingredients == null) return true;

            foreach (var req in recipe.Ingredients)
                if (req.Item == null || !inventory.Has(req.Item, req.Amount)) return false;
            return true;
        }

        public CraftResult TryCraft(RecipeData recipe, IInventory inventory)
        {
            if (recipe == null || recipe.Result == null || inventory == null) return CraftResult.InvalidRecipe;
            if (!CanCraft(recipe, inventory)) return CraftResult.MissingIngredients;

            // Remove ingredients.
            if (recipe.Ingredients != null)
                foreach (var req in recipe.Ingredients) inventory.TryRemove(req.Item, req.Amount);

            // Add result; roll back if inventory has no space.
            int added = inventory.TryAdd(recipe.Result, recipe.ResultAmount);
            if (added < recipe.ResultAmount)
            {
                if (added > 0) inventory.TryRemove(recipe.Result, added);
                if (recipe.Ingredients != null)
                    foreach (var req in recipe.Ingredients) inventory.TryAdd(req.Item, req.Amount);
                return CraftResult.NoInventorySpace;
            }

            _bus?.Publish(new ItemCraftedEvent(recipe));
            return CraftResult.Success;
        }
    }
}
