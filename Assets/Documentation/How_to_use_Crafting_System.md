# How to use — Crafting System

## 1. System purpose

Recipes are data. Each recipe lists ingredients (item + amount), a result, and a result amount. The crafting service is stateless — it validates a recipe against an inventory, atomically consumes ingredients, adds the result, publishes `ItemCraftedEvent`. If anything fails mid-operation, it rolls back so the inventory never ends up in an inconsistent state.

A single `CraftingService` instance serves all stations. Stations are MonoBehaviours that hold a list of recipes and open the crafting view scoped to those recipes when the player interacts.

## 2. Main classes

| Class | Role |
|---|---|
| `ICraftingService` / `CraftingService` | `CanCraft`, `TryCraft`. Stateless. |
| `CraftResult` | Enum: Success / MissingIngredients / NoInventorySpace / InvalidRecipe. |
| `IngredientRequirement` | Struct: item + amount. |
| `CraftingStationInteractable` | World-space MonoBehaviour holding an array of recipes. |
| `CraftingView` / `CraftingRecipeView` | UI panel + per-recipe row. |

## 3. Main ScriptableObjects/data types

| Asset | Created via | Purpose |
|---|---|---|
| `RecipeData` | Assets → Create → Project → Crafting → Recipe | One per recipe. Ingredients array, result, result amount. |

`RecipeData` carries a `SerializableGuid` (used by `CraftItemObjective` in the Quest system).

## 4. Setup steps in Unity

1. **Make sure the ingredients exist** as `ItemData` assets and the result either exists as `ItemData` or `EquipmentItemData`.
2. **Create a `RecipeData`** asset under `Data/Recipes/`. Add ingredient requirements; assign the result; set `_resultAmount`.
3. **Place a `CraftingStationInteractable`** in the scene. Drop the recipes that station should expose into its `_recipes` array.
4. **Add `CraftingView`** to the canvas. Wire `_root`, `_rowsParent`, and `_rowPrefab` (a prefab with `CraftingRecipeView`).
5. The view registers itself in the `ServiceLocator` on Start, so stations find it automatically.

## 5. Example usage

Crafting from the UI (this is what the system actually does):

1. Player presses E on a forge.
2. The forge opens `CraftingView` with its recipe list.
3. Each recipe row shows ingredients vs. current inventory counts and a Craft button enabled only when craftable.
4. Click Craft → `CraftingService.TryCraft(recipe, inventory)` → ingredients consumed, result added, `ItemCraftedEvent` published.

Crafting from code without a station (e.g. an auto-craft on a timer):

```csharp
var crafting = ServiceLocator.Get<ICraftingService>();
var inv = ServiceLocator.Get<IInventory>();

if (crafting.CanCraft(swordRecipe, inv))
{
    var result = crafting.TryCraft(swordRecipe, inv);
    Debug.Log(result == CraftResult.Success ? "Crafted!" : $"Failed: {result}");
}
```

Reacting to a craft anywhere — this is how the `CraftItemObjective` works:

```csharp
private readonly Action<ItemCraftedEvent> _onCrafted;
public Thing(IEventBus bus) { _onCrafted = HandleCraft; bus.Subscribe(_onCrafted); }
private void HandleCraft(ItemCraftedEvent e) { /* react */ }
```

## 6. How to extend the system

**Recipe categories per station** (e.g. only the forge can craft weapons): add a `CraftingStation` enum to `RecipeData` and filter by station. Or just curate the array on each station — both work; the enum scales better.

**Stations with their own inventory** (input slot + fuel slot): pass an alternate `IInventory` instance to `TryCraft` instead of the player's. The service is parameterized on inventory exactly so this works.

**Time-based crafting** (jobs that take 30 seconds): wrap `CraftingService` with a `CraftingQueue` MonoBehaviour that holds active jobs and ticks them. On completion, call `TryCraft` on the inventory. `CraftingService` itself stays stateless; the queue handles all timing.

**Recipes with success chance / quality tiers**: extend `RecipeData` with a roll table. `CraftingService.TryCraft` rolls before adding result. Atomic guarantee still holds — on bad outcome, decide whether to consume ingredients and produce a "ruined" item, or roll back entirely.

**Auto-cook ingredients (consume from any inventory)**: don't. Pass an explicit `IInventory` instead. The service stays clean; the caller decides where the items come from.

## 7. Common mistakes

- **Modifying inventory inside the loop iterating its slots.** `TryCraft` consumes ingredients via `TryRemove`, which mutates slots. The service is careful about this; if you build your own crafting logic, do the same — call `TryRemove` per ingredient, not by direct slot index.
- **Skipping the rollback path.** If the result item has `MaxStack = 1` and the inventory is full after ingredients are consumed, the player loses materials with nothing to show. The service rolls back via `TryRemove(result, addedSoFar) + TryAdd(each ingredient back)`. Always preserve this guarantee.
- **Caching the "can craft" state.** The button on each `CraftingRecipeView` re-evaluates on every `ItemAddedEvent` / `ItemRemovedEvent`. Don't cache — items change too often.
- **Forgetting `ItemCraftedEvent`.** If you build a custom craft path that bypasses `CraftingService`, your `CraftItemObjective`s will never tick.
- **Sharing one `RecipeData` between two stations that should produce different result amounts.** SOs are shared; create two assets.

## 8. Minimal code example

A quick-craft hotkey that crafts the first available recipe:

```csharp
public sealed class QuickCraftHotkey : MonoBehaviour
{
    [SerializeField] private RecipeData[] _recipes;
    [SerializeField] private KeyCode _key = KeyCode.X;

    private void Update()
    {
        if (!Input.GetKeyDown(_key)) return;

        var crafting = ServiceLocator.Get<ICraftingService>();
        var inv = ServiceLocator.Get<IInventory>();
        foreach (var recipe in _recipes)
        {
            if (crafting.CanCraft(recipe, inv))
            {
                crafting.TryCraft(recipe, inv);
                return;
            }
        }
    }
}
```

No coupling to the crafting UI. The service handles everything.
