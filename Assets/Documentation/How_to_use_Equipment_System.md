# How to use — Equipment System

## 1. System purpose

The equipment system manages three (extensible) equipment slots — Weapon, Armor, Accessory — and applies stat modifiers from equipped items to the player's stat container.

Two design choices matter most:

1. **`EquipmentItemData` inherits from `ItemData`.** Equipment items live in the inventory like any other item until equipped. Equipping moves an item out of inventory and into the equipment slot; unequipping returns it.
2. **Stat modifiers are tagged by source.** When you unequip a sword that gave +5 Attack, the system removes "the +5 from this specific sword" — not "all +5 Attack modifiers." Buff effects from abilities use the same mechanism with per-cast tokens, so a buff and a sword giving the same +5 don't collide.

## 2. Main classes

| Class | Role |
|---|---|
| `IEquipmentService` | The contract. `GetEquipped`, `TryEquip`, `TryUnequip`, `OnEquipmentChanged`. |
| `EquipmentService` | Plain C# implementation. Constructed by `GameBootstrapper`. |
| `IPlayerStats` / `PlayerStats` | Stat container with source-tagged modifiers. MonoBehaviour on the player. |
| `StatModifier` | Struct: `{ StatType Stat, int Amount }`. |
| `EquipmentView` / `EquipmentSlotView` | UI panel with one slot view per slot type. |

## 3. Main ScriptableObjects/data types

| Asset | Created via | Purpose |
|---|---|---|
| `EquipmentItemData` | Assets → Create → Project → Items → Equipment | One per kind of equipment. Has slot type + array of modifiers. |
| (Reuses `ItemData`, `ItemRegistry`) | — | Equipment items go through the same registry. |

`StatType` is an enum: `MaxHealth`, `MaxMana`, `Attack`, `Defense`, `MoveSpeed`. Extend it freely.

## 4. Setup steps in Unity

1. **Add `PlayerStats`** to the player GameObject. Set base values for each stat in the inspector.
2. **Create `EquipmentItemData` assets** in `Data/Equipment/`. For each, set:
   - Slot type (Weapon / Armor / Accessory)
   - Modifiers array: e.g. `{ Attack, +5 }`, `{ Defense, +2 }`
3. **Run Auto-Populate on `ItemRegistry`** — it picks up `EquipmentItemData` too (it's a subclass of `ItemData`).
4. **Build the EquipmentView panel:** three child `EquipmentSlotView` GameObjects, one per slot type. Each has an Image (icon), TMP_Text (label), and the script with `_slot` set to Weapon / Armor / Accessory.
5. **Add a stats label** (TMP_Text) to the panel and assign it to `EquipmentView._statsLabel` so totals update live.

## 5. Example usage

Equipping from the inventory UI (this is the actual flow):

```csharp
// In InventoryView.OnSlotClicked:
if (slot.Item is EquipmentItemData equip
    && ServiceLocator.TryGet<IEquipmentService>(out var equipment))
{
    equipment.TryEquip(equip);
}
```

What happens under the hood:

1. The sword is removed from inventory.
2. Any currently equipped weapon is moved back to inventory (and its modifiers removed). If inventory is full, the whole equip is rolled back.
3. The new sword is placed in the Weapon slot.
4. Its modifiers are added to `PlayerStats` with the SO itself as the source token.
5. `OnEquipmentChanged(Weapon)` and `EquipmentChangedEvent` fire.

Checking what's equipped:

```csharp
var equipment = ServiceLocator.Get<IEquipmentService>();
var weapon = equipment.GetEquipped(EquipmentSlotType.Weapon);
if (weapon != null) Debug.Log($"Wielding: {weapon.DisplayName}");
```

Reading total stats (after equipment + buffs):

```csharp
var stats = ServiceLocator.Get<IPlayerStats>();
int totalAttack = stats.GetValue(StatType.Attack);
```

## 6. How to extend the system

**Add a new slot** (Helmet, Ring, etc.): add to `EquipmentSlotType` enum, create an `EquipmentSlotView` for it on the panel. `EquipmentService` doesn't change — it keys slots by enum.

**Add multiplicative modifiers** (e.g. +10% Attack): extend `StatModifier` with a `ModifierType` enum (Flat, Percent). Aggregate flat first, then percent, in `PlayerStats.GetValue`. Existing flat-only equipment continues to work.

**Add a durability / charges mechanic**: add fields to `EquipmentItemData` (or a subclass), and a runtime wrapper that tracks per-instance state (you'd need to break the "each item is identified by its SO" assumption — most projects find this isn't worth the complexity until late).

**Two-handed weapons that block the off-hand**: in `TryEquip`, before placing the weapon, also unequip whatever's in the Accessory slot (or whatever you treat as off-hand). Pure service-layer logic, no UI change needed.

**Equip from a hotkey instead of clicking**: bind a hotkey in `UnityInputProvider`, find the matching equipment in inventory, call `TryEquip`. The service is stateless about *who* called it.

## 7. Common mistakes

- **Adding modifiers without a source token.** `_stats.AddModifier(null, mod)` works but the modifier becomes un-removable except by clearing all modifiers. Always pass the SO (for equipment) or a fresh `new object()` (for time-limited buffs).
- **Calling `AddModifier` twice with the same source.** The second call doesn't replace the first; it appends. If you re-equip without unequipping first, you'll double-stack. The service handles this correctly by always unequipping the previous item — don't bypass `TryEquip`.
- **Assuming `TryEquip` always succeeds.** It returns false if inventory removal fails (item not present) or if the swap can't roll back (no inventory space for the displaced equipment). Check the bool.
- **Querying stats inside `OnChanged`** with the same stat — recursion potential. The system uses additive updates; computed values are derived on demand, not cached, so it's safe in this codebase, but the pattern can bite in other variations.
- **Modifying `_baseStats` at runtime.** The base array is the inspector-authored floor. Use modifiers for everything that varies — including permanent level-up bonuses (with a "level-up" source token).

## 8. Minimal code example

A consumable potion that permanently raises Max HP:

```csharp
public sealed class PermanentHealthBoostItem : ItemData
{
    [SerializeField] private int _amount = 10;

    public void Consume(IPlayerStats stats)
    {
        // Use `this` as the source so the boost is identifiable but never removed
        // (we never call RemoveModifiersFromSource(this)).
        stats.AddModifier(this, new StatModifier { Stat = StatType.MaxHealth, Amount = _amount });
    }
}
```

Stat modifiers compose cleanly because every change carries its origin.
