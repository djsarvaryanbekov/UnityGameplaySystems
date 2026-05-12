# Architecture Overview

This document describes the architectural foundation that all nine gameplay systems share. Every other doc in this folder assumes you've skimmed this one.

---

## The load-bearing rule

**Systems communicate through events and interfaces, never through concrete references.**

The Quest service subscribes to four bus events from four other systems and has zero compile-time references to any of them. Adding a new quest objective, dialogue action, or ability effect is a content task — no engine edits.

This rule is what the rest of the architecture exists to enforce.

---

## The three building blocks

### 1. ServiceLocator

A type-keyed registry of game services, populated once by `GameBootstrapper` at scene start.

```csharp
ServiceLocator.Register<IInventory>(inventory);
// later, anywhere in any MonoBehaviour Start():
var inv = ServiceLocator.Get<IInventory>();
```

Intentionally minimal: no scoping, no lifetimes, no auto-resolve. About 30 lines of code. Services that depend on other services receive them via constructor injection in `GameBootstrapper`; only MonoBehaviours read from the locator, and only at startup.

### 2. EventBus

Typed publish/subscribe. Inter-system messages go here.

```csharp
public readonly struct ItemAddedEvent
{
    public readonly ItemData Item;
    public readonly int Amount;
    public ItemAddedEvent(ItemData item, int amount) { Item = item; Amount = amount; }
}

bus.Publish(new ItemAddedEvent(ore, 3));
bus.Subscribe<ItemAddedEvent>(OnItemAdded);
```

Three rules that matter:

1. **Event types are `readonly struct`.** Events fire many times per second; structs avoid GC pressure.
2. **Store the handler in a field for clean unsubscription.** `bus.Subscribe(SomeMethod)` and `bus.Unsubscribe(SomeMethod)` create two different delegate instances at the call sites. The Unsubscribe silently fails. Store the delegate once, use the field on both sides.
3. **The bus snapshots its invocation list before dispatch** (`GetInvocationList()`), so a handler can unsubscribe itself during publish without corrupting iteration.

### 3. ISaveable

Anything with state worth persisting implements this:

```csharp
public interface ISaveable
{
    string SaveKey { get; }   // unique across the project
    object CaptureState();    // return a serializable DTO
    void RestoreState(object state);
}
```

The `SaveService` coordinator iterates over registered `ISaveable`s, serializes each one's DTO with its `SaveKey`, and writes a single file. **`SaveService` has zero references to any gameplay system.** The cleanest example of OCP in the codebase.

---

## The strategy-via-SO pattern

Used in three independent systems: quest objectives, dialogue actions, and ability effects.

The shape is always:

```
AbstractData (ScriptableObject)
├── ConcreteVariantA  → SO asset
├── ConcreteVariantB  → SO asset
└── ConcreteVariantC  → SO asset
```

Plus a runtime counterpart for stateful cases (objectives). The abstract base has one virtual method; subclasses override it.

Adding a new variant means: write one C# file, create one SO asset, drag it into a slot. The system that consumes them doesn't change.

| Pattern instance | Abstract SO | Runtime | Used by |
|---|---|---|---|
| Quest objectives | `ObjectiveData` | `ObjectiveRuntime` (subscribes to bus) | `QuestData` |
| Dialogue actions | `DialogueActionData` | (stateless — `Execute(ctx)`) | `DialogueChoice` |
| Ability effects | `AbilityEffectData` | (stateless — `Apply(ctx)`) | `AbilityData` |

Recognize the pattern once and the next two read instantly.

---

## Composition cheat sheet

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

Direct dependencies (not via the bus):

| Service | Depends on (interfaces only) |
|---|---|
| `InventoryService` | `IEventBus`, `ItemRegistry` |
| `EquipmentService` | `IInventory`, `IPlayerStats`, `IEventBus`, `ItemRegistry` |
| `QuestService` | `IEventBus`, `IInventory`, `QuestRegistry` |
| `DialogueService` | `IEventBus`, `IQuestService`, `IInventory` |
| `CraftingService` | `IEventBus`, `IInventory` (per call) |
| `AbilityService` | `IPlayerStats`, `IInventory`, `IEventBus`, `AbilityRegistry` |
| `SaveService` | `ISaveable`, `ISaveProvider`, `ISaveSerializer`, `ISaveRegistry` |
| `DungeonGenerator` | nothing |
| `PlayerController` | `IInputProvider` |

Every cross-system dependency is on an interface, not a concrete class. The interfaces are small (3–8 methods each). Fakes are easy to write for tests.

---

## ScriptableObject identity

Items, quests, dialogues, recipes, and abilities all carry a `SerializableGuid` (two longs, auto-assigned on first asset save). Save files reference assets by this GUID, not by name or path. Renaming an asset doesn't break existing saves.

The corresponding `ItemRegistry` / `QuestRegistry` / `AbilityRegistry` SOs map GUID → SO at load time. Each registry has an editor-only **Auto-Populate From Project** context menu that scans the project for assets of that type.

---

## Save coordination

`GameSaveData` is the top-level envelope. It holds:

- A version number (for forward compatibility)
- Two parallel arrays: `Keys` (each `ISaveable.SaveKey`) and `Blobs` (each system's DTO JSON-serialized)

Parallel arrays because Unity's `JsonUtility` cannot serialize `Dictionary<string, string>`. Each system owns the contents of its own blob; the save layer never parses them.

Load order matters when one system's restore produces events the next would consume. The fixed order in `GameBootstrapper` is:

```
inventory → equipment → quest → player → dialogue → ability → dungeon
```

Equipment after inventory because equipping an item moves it from inventory to slot. Quest after both because objectives observe events from both. Player early so position is set before anything dependent on transform fires.

---

## What this is not

- No DI framework (Zenject, VContainer). The 30-line `ServiceLocator` is sufficient at this scope.
- No reactive streams (UniRx, R3). The hand-written `EventBus` is enough, and dependency-free.
- No `Newtonsoft.Json`. `JsonUtility` is fine for these DTOs and keeps the project dependency-free.
- No per-system assembly definitions. One project-wide `Project.asmdef`. Namespace discipline does the same job for portfolio scope.

Each of these is documented in the README's "Future Improvements" section as a deliberate scope cut.
