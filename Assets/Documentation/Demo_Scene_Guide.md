# Demo Scene Guide

This project ships without a `.unity` scene file so it stays text-only and merge-friendly. This document walks through building the demo scene from scratch in about 15 minutes.

If you'd rather inspect each system in isolation, you can skip the full scene build — most systems can be tested in EditMode (`Window → General → Test Runner`) without a scene at all.

---

## What you'll build

A first-person demo scene with:

- A walkable floor, a player, and a camera
- World-space item pickups
- An NPC that talks and gives quests
- A crafting station
- A dungeon portal
- A floating UI canvas with all panels (inventory, equipment, quest log, dialogue, crafting, ability bar)

By the end you can pick up items, talk to the NPC, accept a quest, craft a result, see the quest auto-complete, cast hotbar abilities, and enter a procedurally generated dungeon.

---

## Step 1 — Create the scene

1. **File → New Scene → Basic (Built-in)** → Save as `Assets/_Project/Scenes/GameplaySystemsDemo.unity`.
2. Delete the default `Main Camera`. You'll add a camera as a child of the player.
3. Add a large `Plane` at origin — this is the floor. Scale to (10, 1, 10).
4. **File → Build Settings** → drag the scene into *Scenes in Build*. (Required for the PlayMode test to find it.)

---

## Step 2 — Player

1. Create empty GameObject `Player` at (0, 1, 0).
2. Add components:
   - `CharacterController` (default settings, height 2)
   - `PlayerController` (script)
   - `PlayerStats` (script)
   - `HealthComponent` (script)
   - `PlayerInteractor` (script)
3. As a child of Player, create `Camera`. Position (0, 0.7, 0). Tag it `MainCamera`.
4. As a child of Player, create empty `CameraPivot`, drop the Camera under it. Assign `CameraPivot` to `PlayerController._cameraPivot`.

---

## Step 3 — Bootstrapper

1. Create empty `GameBootstrapper` at origin.
2. Add components:
   - `GameBootstrapper` (script)
   - `UnityInputProvider` (script)
3. In the inspector, assign:
   - `_player` → Player GameObject
   - `_playerStats` → Player's PlayerStats component
   - `_inputProvider` → GameBootstrapper's own UnityInputProvider
   - `_playerCamera` → child Camera
   - Registries (`_itemRegistry`, `_questRegistry`, `_abilityRegistry`) — see Step 4

---

## Step 4 — Create the SO content

In `Assets/_Project/Data/`, create assets via the **Assets → Create → Project** menus:

### Items (`Data/Items/`)
- `IronOre` (ItemData, Material, MaxStack 50)
- `Wood` (ItemData, Material, MaxStack 50)
- `HealthPotion` (ItemData, Consumable, MaxStack 5)

### Equipment (`Data/Equipment/`)
- `IronSword` (EquipmentItemData, Weapon, +5 Attack modifier)

### Recipes (`Data/Recipes/`)
- `IronSwordRecipe` (RecipeData)
  - Ingredients: IronOre×3, Wood×1
  - Result: IronSword×1

### Quests (`Data/Quests/Objectives/`)
- `CollectIronOre` (CollectItemObjective: IronOre × 3, description "Gather iron ore")
- `CraftIronSword` (CraftItemObjective: IronSwordRecipe × 1, description "Forge a sword")

### Quests (`Data/Quests/`)
- `FirstQuest` (QuestData)
  - Objectives: [CollectIronOre, CraftIronSword]
  - Rewards: HealthPotion × 2

### Abilities (`Data/Abilities/`)
- `HealEffect` (HealEffect: 25 HP)
- `HealAbility` (AbilityData: Self target, Mana cost 10, Cooldown 3s, Effects [HealEffect])
- `DamageEffect` (DamageEffect: 30 dmg, range 10)
- `FireboltAbility` (AbilityData: ForwardLine, Mana 15, CD 1.5s, Effects [DamageEffect])

### Registries (`Data/Registries/`)
- `ItemRegistry` — right-click → **Auto-Populate From Project**
- `QuestRegistry` — Auto-Populate
- `AbilityRegistry` — Auto-Populate

Drag the three registries into the GameBootstrapper's slots.

---

## Step 5 — UI

1. Create UI Canvas: **GameObject → UI → Canvas**. Render Mode: Screen Space - Overlay.
2. Inside the canvas, build six panels (each a child GameObject with a Panel image):

   | Panel | Script | Notes |
   |---|---|---|
   | `InventoryPanel` | `InventoryView` | Holds a `GridLayoutGroup` for slot views |
   | `EquipmentPanel` | `EquipmentView` | Three slot views (Weapon, Armor, Accessory) |
   | `QuestLogPanel` | `QuestLogView` | One TMP_Text for entries |
   | `DialoguePanel` | `DialogueView` | Speaker label, body text, choices container |
   | `CraftingPanel` | `CraftingView` | Vertical layout for recipe rows |
   | `AbilityBarPanel` | `AbilityBarView` | Horizontal layout with 5 slot views |

3. Build prefabs for `InventorySlotView`, `EquipmentSlotView`, `AbilitySlotView`, `CraftingRecipeView`, and a choice button. Drag them into the corresponding `_prefab` slots on the view scripts.

4. Inside the canvas, create `InteractionPromptView` — a small label that the player sees when looking at an interactable.

5. Hide each panel by default (assign the panel root to the view's `_root` field; the view will toggle it).

> **Tip:** wire one panel at a time and press Play to verify. The architecture lets each panel work independently.

---

## Step 6 — World content

Scatter these around the scene:

1. **Item Pickups:** Create cubes, add `ItemPickup`, assign `_item` to IronOre (or Wood). Add a `Collider` (the cube already has one) on the *Interactable* layer.
2. **NPC:** Create capsule named `Blacksmith`, add `DialogueNpcInteractable`, set `_npcId` to "Blacksmith". Create a `DialogueData` asset with a few nodes; assign it. Optional: add a `QuestGiverInteractable` to a separate NPC as a simpler alternative.
3. **Crafting station:** Create cube `Forge`, add `CraftingStationInteractable`, assign IronSwordRecipe.
4. **Dungeon portal:** Create cube `Portal`, add `DungeonPortalInteractable`.
5. **Dungeon renderer:** Create empty `Dungeon`, add `PrimitiveDungeonRenderer` and `DungeonDebugView`. Create a `DungeonGenerationSettings` asset and assign it.

Set the layer on all interactables to `Interactable` (create the layer in **Edit → Project Settings → Tags and Layers**). Assign `PlayerInteractor._interactableMask` to that layer.

---

## Step 7 — Starter loadout (optional)

To open with non-empty inventory:

1. Create `StarterLoadout` SO under `Data/`. Add IronOre × 5, Wood × 2, HealthPotion × 1. Add IronSword to StartingEquipment.
2. Create empty `StarterLoadoutApplier` GameObject, add the script, assign the loadout.

---

## Step 8 — Press Play

| Action | Expected |
|---|---|
| Walk around with WASD, look with mouse | Player moves and turns |
| Approach IronOre pickup | Prompt appears, E picks it up |
| Press I | Inventory panel toggles, shows IronOre stack |
| Walk to Blacksmith and press E | Dialogue opens (or quest starts) |
| Press Q | Quest log shows "Gather iron ore  3/3" once you've collected three |
| Walk to Forge, press E, click Craft on IronSwordRecipe | Recipe consumes ingredients, IronSword appears |
| Click IronSword in inventory | Equip — Attack stat in EquipmentView jumps to 15 |
| Press 1 | Heal ability fires; cooldown overlay appears on the slot |
| Walk to Portal, press E | Dungeon spawns; player teleports inside |
| Press R inside dungeon | Regenerates with new seed |
| Press F5, then quit and reopen, then F9 | State restored — same inventory, same quest progress, same equipment, same dungeon seed |

---

## Troubleshooting

| Symptom | Likely cause |
|---|---|
| Console: "Service of type IInventory is not registered" | GameBootstrapper's Awake didn't run before another Start. Confirm `[DefaultExecutionOrder(-1000)]` is on the bootstrapper. |
| Pressing I does nothing | UnityInputProvider missing on the bootstrapper. Or the InventoryView's `_root` reference is unassigned. |
| Pickup prompt never appears | Interactable layer isn't included in `PlayerInteractor._interactableMask`. Or the `_rayOrigin` isn't set (defaults to MainCamera at runtime — make sure your camera is tagged MainCamera). |
| Save file appears empty | Registry SOs aren't assigned in the bootstrapper. Inventory/Equipment/etc. won't be able to resolve item GUIDs on load. |
| Test Runner says "Scene not found" | Add the demo scene to Build Settings (File → Build Settings → drag scene in). |

For per-system setup, see the corresponding `How_to_use_*.md` files.
