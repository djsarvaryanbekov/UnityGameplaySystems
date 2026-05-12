# How to use — Inventory System

## 1. System purpose

A fixed-capacity inventory holding stacks of items. Designed so other systems (Equipment, Quest, Crafting, Dialogue) can read and modify it through a small interface, and react to changes via bus events without ever holding a direct reference to `InventoryService`.

Items are ScriptableObject assets with a stable GUID. Save files reference items by that GUID, not by name — so renaming an asset doesn't break old saves.

## 2. Main classes

| Class | Role |
|---|---|
| `IInventory` | Interface every other system depends on. `TryAdd`, `TryRemove`, `CountOf`, `Has`, events. |
| `InventoryService` | The implementation. Plain C# class — not a MonoBehaviour. Constructed by `GameBootstrapper`. |
| `InventorySlot` | Struct: one `ItemData` reference plus an amount. |
| `ItemRegistry` | Maps `SerializableGuid` → `ItemData` for save/load. |
| `ItemPickup` | World-space MonoBehaviour. Implements `IInteractable`. |
| `InventoryView` / `InventorySlotView` | Toggleable UI panel with one view per slot. |

## 3. Main ScriptableObjects/data types

| Asset | Created via | Purpose |
|---|---|---|
| `ItemData` | Assets → Create → Project → Items → Item | One asset per kind of item. Holds name, icon, max stack, category. |
| `EquipmentItemData` | Assets → Create → Project → Items → Equipment | Subclass of `ItemData` with equipment slot and modifiers (see Equipment doc). |
| `ItemRegistry` | Assets → Create → Project → Registries → Item Registry | One per project. Right-click → Auto-Populate From Project to fill. |

`ItemData` carries an auto-assigned `SerializableGuid`. Do not edit it by hand.

## 4. Setup steps in Unity

1. **Create at least one `ItemData`** under `Assets/_Project/Data/Items/`. Set the display name, max stack (1 = non-stackable, >1 = stackable), and category.
2. **Create an `ItemRegistry`** under `Data/Registries/`. Right-click → **Auto-Populate From Project**. The registry's `_items` array fills automatically.
3. **Drop the registry into `GameBootstrapper._itemRegistry`.**
4. **Set `_inventoryCapacity`** on the bootstrapper. Default 20.
5. **Build the InventoryView:** a canvas panel, a grid layout for slots, and a slot prefab with `InventorySlotView` (Image + TMP_Text + EmptyOverlay).
6. **Wire `InventoryView._slotPrefab` and `_slotsParent`.** Press I in Play mode to toggle.
7. **For pickups,** add the `ItemPickup` script to any collider GameObject, assign `_item` and `_amount`. Put it on the Interactable layer.

## 5. Example usage

Picking up an item:

```csharp
// ItemPickup.Interact (already in the system):
if (!ServiceLocator.TryGet<IInventory>(out var inv)) return;
int added = inv.TryAdd(_item, _amount);
if (added == _amount) Destroy(gameObject);
else if (added > 0) _amount -= added;   // partial fit; pickup keeps the remainder
```

Reading inventory from anywhere:

```csharp
var inv = ServiceLocator.Get<IInventory>();
int ore = inv.CountOf(ironOreItemData);
bool hasKey = inv.Has(silverKeyItemData);
```

Granting an item from a quest reward, dialogue action, or cheat console:

```csharp
inv.TryAdd(healthPotion, 5);
```

Reacting to item pickup elsewhere (this is how Quest's `CollectItemObjective` works):

```csharp
private readonly Action<ItemAddedEvent> _onItemAdded;
public MyThing(IEventBus bus) { _onItemAdded = HandleItemAdded; bus.Subscribe(_onItemAdded); }

private void HandleItemAdded(ItemAddedEvent evt)
{
    if (evt.Item == _trackedItem) /* react */;
}
```

## 6. How to extend the system

**Custom item categories** (e.g. Key, Trinket): add to `ItemCategory` enum. The UI can filter slots by category. Code that doesn't care continues to work.

**Per-item behavior** (e.g. "use" a potion): subclass `ItemData`, add a `Use(GameObject user)` virtual method, override in `ConsumableItemData : ItemData`. The inventory itself remains category-agnostic — only UI code that handles the *Use* button needs to know.

**Variable-size inventory** (backpack upgrades): expose a `Resize(int newCapacity)` method on `InventoryService`. Existing slots are preserved; new slots default empty. Publish a fresh `OnInventoryChanged` event so views rebuild.

**Multiple inventories** (player + chest + companion): register them with distinct service interfaces (`IPlayerInventory`, `IChestInventory`) or pass instances through `InteractionContext`. The single-interface pattern is for the common case; the architecture doesn't forbid more.

## 7. Common mistakes

- **Mutating `InventorySlot` directly.** Slots are exposed read-only via `IReadOnlyList<InventorySlot>`. Always go through `TryAdd`/`TryRemove`.
- **Calling `TryAdd` with `amount = 0`.** Returns 0, does nothing, but if you assume it succeeds you'll spin forever. Always check the return value (it's the count actually added).
- **Forgetting Auto-Populate after adding a new item.** The registry doesn't auto-track new SOs — saves with the new item will silently fail to resolve on load.
- **Subscribing to `ItemAddedEvent` with a method group**: `bus.Subscribe<ItemAddedEvent>(OnAdded); bus.Unsubscribe<ItemAddedEvent>(OnAdded);` — these create different delegate instances. The unsubscribe will silently fail. **Always store the delegate in a field.**
- **Renaming an `ItemData` asset's GUID.** Don't. The `SerializableGuid` is the identity. Edit the display name, edit the icon, but never poke the GUID field.

## 8. Minimal code example

The interface other systems depend on:

```csharp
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
```

Six members. Anything that fits this contract is a valid inventory in this codebase.
