# Unity Gameplay Systems Demo Pack

A portfolio Unity project demonstrating **nine modular gameplay systems** built around a single architectural principle: systems communicate through events and interfaces, never through concrete references.

The Quest service in this project subscribes to four bus events from four other systems and has **zero compile-time references** to any of them. Adding a new quest objective, dialogue action, or ability effect is a content task — no engine edits required.

---

## Features

- **Interaction System** — interface-driven object interaction with a focus prompt
- **Inventory System** — stackable items, fixed capacity, event-driven UI updates
- **Equipment System** — equipment slots, source-tagged stat modifiers, auto-swap with inventory
- **Quest System** — strategy-pattern objectives reacting to bus events from other systems
- **Crafting System** — recipes as data, atomic ingredient-to-result transactions with rollback
- **Dialogue System** — node graph in a single ScriptableObject, choice actions as SO assets
- **Save / Load System** — per-system DTOs, GUID-based asset references, JSON file format
- **Ability System** — cooldowns, resource costs, source-tagged buffs, hotbar binding
- **Procedural Level Generator** — deterministic seed-based dungeons, saved by seed only (~30 bytes)

---

## Architecture Highlights

```
                          ┌─────────────┐
                          │  EventBus   │
                          └──────┬──────┘
                                 │
       publishes ───────┬────────┼────────┬─────────── subscribes
                        │        │        │
       ┌────────────┐   │        │        │   ┌────────────┐
       │ Inventory  │───┘        │        └───│   Quest    │
       └────────────┘            │             └────────────┘
       ┌────────────┐            │             ┌────────────┐
       │ Equipment  │────────────┤             │ Dialogue   │
       └────────────┘            │             └────────────┘
       ┌────────────┐            │             ┌────────────┐
       │  Crafting  │────────────┤             │  Ability   │
       └────────────┘            │             └────────────┘
                                 │
                                 └─→  SaveService, QuestLogView, ...
```

| Principle | Implementation |
|---|---|
| Data ≠ runtime | All definitions are ScriptableObjects, never mutated at runtime. Runtime state lives in plain C# classes. |
| Strategy via SO | Quest objectives, dialogue actions, and ability effects all use an abstract SO base with concrete subclasses as content assets. |
| Events over polling | Inter-system communication via `IEventBus`. Within-system via direct `event Action<T>`. |
| Composition over inheritance | Equipment items inherit `ItemData` (so they live in inventory); everything else is composed. |
| One save per system | Each `ISaveable` owns its DTO. `SaveService` is an opaque coordinator — zero references to gameplay code. |
| GUIDs over names | Items, quests, dialogues, recipes, abilities all carry a `SerializableGuid`. Asset renames don't break saves. |

---

## Unity Version

**Unity 2022.3 LTS** (also works on Unity 6000 LTS with no changes).
Built on the Legacy Input Manager — input is abstracted behind `IInputProvider`, so swapping to the new Input System is a single class change.

Required packages (already in `Packages/manifest.json`):
- `com.unity.textmeshpro` — UI text
- `com.unity.ugui` — UI canvas
- `com.unity.test-framework` — tests

---

## Folder Structure

```
Assets/_Project/
├── Scripts/
│   ├── Core/                Foundation — ServiceLocator, EventBus, Input, Stats, Player
│   ├── Systems/
│   │   ├── Interaction/     IInteractable + PlayerInteractor
│   │   ├── Inventory/       Items, slots, registry, pickup
│   │   ├── Equipment/       Slots + stat modifiers
│   │   ├── Quest/           QuestData, objective strategies, QuestService
│   │   ├── Dialogue/        Node graph, action strategies, DialogueService
│   │   ├── Crafting/        Recipes, atomic crafting service
│   │   ├── Ability/         Abilities, effect strategies, hotbar
│   │   ├── Save/            ISaveable contract, SaveService coordinator, JSON provider
│   │   └── LevelGen/        Generator + state + renderer
│   └── Demo/                StarterLoadout and scene helpers
├── Data/                    ScriptableObject assets (created in editor)
├── Scenes/                  GameplaySystemsDemo.unity
└── Prefabs/                 UI prefabs

Assets/Tests/
├── EditMode/                Unit tests for every service
└── PlayMode/                Scene smoke test
```

---

## How to Install

1. Clone or extract this repository.
2. Open **Unity Hub → Add → Add project from disk** and select the project root.
3. Open in **Unity 2022.3 LTS or newer**. Unity will regenerate `Library/` and `.meta` files on first import (≈ 1 minute).
4. If TextMeshPro prompts to import essentials, click **Import TMP Essentials**.

> **Note on `.meta` files.** This package ships without `.meta` files so each Unity install can generate fresh GUIDs. Scene/prefab references must be wired in the inspector on first open — see *How to Run the Demo Scene* below.

---

## How to Run the Demo Scene

1. Open the demo scene at `Assets/_Project/Scenes/GameplaySystemsDemo.unity` *(create it on first open — see below)*.
2. Press **Play**.

If the scene is empty on first open, build it like this:

| GameObject | Component(s) |
|---|---|
| `GameBootstrapper` | `GameBootstrapper`, `UnityInputProvider` (assign registries in the inspector) |
| `Player` | `CharacterController`, `PlayerController`, `PlayerStats`, `HealthComponent`, `PlayerInteractor`, `Camera` (as child) |
| `UI/Canvas` | `InventoryView`, `EquipmentView`, `QuestLogView`, `DialogueView`, `CraftingView`, `AbilityBarView`, `InteractionPromptView` |
| World content | `ItemPickup` × N, `QuestGiverInteractable`, `CraftingStationInteractable`, `DungeonPortalInteractable`, `DialogueNpcInteractable` |
| `Dungeon` | `PrimitiveDungeonRenderer`, `DungeonDebugView` |

A pre-wired scene file would normally ship here; in this distribution the scene is left empty so reviewers can inspect each system in isolation.

### Controls

| Key | Action |
|---|---|
| `WASD` | Move |
| `Mouse` | Look |
| `E` | Interact with focused object |
| `I` | Toggle Inventory |
| `Q` | Toggle Quest Log |
| `C` | Close Crafting |
| `1`–`5` | Use hotbar abilities |
| `F5` | Quick Save |
| `F9` | Quick Load |
| `R` | Regenerate dungeon (when inside one) |

---

## How to Use Each System

### Add an item
Create an `ItemData` (or `EquipmentItemData`) asset via **Assets → Create → Project → Items**. Open `ItemRegistry` and right-click → **Auto-Populate From Project**.

### Add a quest with a new objective type
1. Create an `ObjectiveData` subclass with `CreateRuntime()` returning your tracker.
2. Create an `ObjectiveRuntime` subclass that subscribes to whatever bus event it cares about.
3. Reference the new objective in a `QuestData` asset.

**`QuestService.cs` is unchanged.** That's the architectural promise.

### Add a new dialogue action
Create a `DialogueActionData` subclass overriding `Execute(ctx)`. Drop the new SO into any choice's Actions array.

### Add a new ability effect
Create an `AbilityEffectData` subclass overriding `Apply(ctx)`. Drop it into any ability's Effects array.

### Save / Load
Press `F5` to save to the quick slot, `F9` to load. Save files live at `Application.persistentDataPath/Saves/quick.json` and are human-readable.

### Procedural dungeons
Walk into the portal, or press `R` while inside the dungeon, to regenerate. The save file stores only the seed — restoring regenerates the same dungeon deterministically.

---

## Testing Instructions

1. Open **Window → General → Test Runner**.
2. Switch to the **EditMode** tab and click **Run All**.
3. Switch to **PlayMode** and run the smoke test (requires the demo scene to be in Build Settings).

The EditMode suite covers:

| Test file | What it verifies |
|---|---|
| `EventBusTests` | Publish/subscribe, multicast, mid-publish unsubscribe (no iteration corruption) |
| `InventoryServiceTests` | Stacking, capacity, events, bus publishing |
| `CraftingServiceTests` | Validation, atomic mutation, rollback on insufficient ingredients |
| `QuestServiceTests` | Cross-system reactivity — item pickup advances a quest objective without direct references |
| `AbilityServiceTests` | Cooldown, mana cost, ticking, event publication, using a hand-rolled `IPlayerStats` fake |
| `DungeonGeneratorTests` | Seed determinism (guarantees the seed-only save works) |
| `SaveSystemTests` | Round-trip through `SaveService` with stub provider |

`QuestServiceTests.CollectObjective_TicksOnItemAddedEvent` is the most architecturally meaningful — it tests the load-bearing claim of the project at the unit level.

---

## Future Improvements

Deliberately out of scope; documented for reviewers:

- Custom dialogue node graph editor (Yarn-style or NodeCanvas-style)
- Time-limited or chained quest objectives
- Localization layer for all displayed strings
- Tilemap-based dungeon rendering instead of primitive cubes (object pooling)
- Drag-and-drop inventory UI with split/merge stacks
- Visual feedback for damage numbers, healing, buff timers
- Save slot UI (the current build uses a single quick slot)
- Per-system assembly definitions for compile-time dependency enforcement
- Newtonsoft.Json instead of `JsonUtility` for richer DTOs and version tolerance

---

## What This Project Is Not

- A complete game
- A combat, animation, or VFX showcase
- A networking demo

It is an **architecture demo**. Every design choice favors clarity and modularity over content depth.

---

## Author

Built as a portfolio piece to demonstrate clean Unity architecture: ScriptableObject-driven content, interface-driven services, event-bus communication, and disciplined save/load design.

Feedback, questions, and pull requests welcome.

---

## License

MIT — see `LICENSE`.
