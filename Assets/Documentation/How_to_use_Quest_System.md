# How to use — Quest System

## 1. System purpose

The quest system is the project's strongest demonstration of the architecture's core promise: a system that reacts to events from four other systems without holding a reference to any of them.

Quests are ScriptableObject definitions. Each quest is a list of *objectives*, and each objective is itself a ScriptableObject — `CollectItemObjective`, `TalkToNpcObjective`, `CraftItemObjective`, `UseAbilityObjective`. Each objective produces a runtime tracker that subscribes to a specific bus event and self-completes when its criteria are met.

`QuestService` only orchestrates: starts quests, watches for completion, grants rewards. It never inspects the kinds of objectives in play. That means **adding a new objective type requires zero changes to `QuestService`** — just one C# file and one SO asset.

## 2. Main classes

| Class | Role |
|---|---|
| `IQuestService` / `QuestService` | Starts quests, tracks active ones, grants rewards. |
| `QuestRuntime` | Per-quest state. Holds its list of `ObjectiveRuntime`s. |
| `ObjectiveData` (abstract) | Base SO type. Every concrete objective subclasses this. |
| `ObjectiveRuntime` (abstract) | Per-objective state tracker. Subscribes to a bus event when active. |
| `CollectItemObjectiveRuntime` | Tracks `ItemAddedEvent`. |
| `TalkToNpcObjectiveRuntime` | Tracks `NpcTalkedEvent`. |
| `CraftItemObjectiveRuntime` | Tracks `ItemCraftedEvent`. |
| `UseAbilityObjectiveRuntime` | Tracks `AbilityUsedEvent`. |
| `QuestRegistry` | Maps quest GUID → `QuestData` for save/load. |
| `QuestLogView` | UI panel toggled with Q. |
| `NpcInteractable` / `QuestGiverInteractable` | World-space NPC components. |

## 3. Main ScriptableObjects/data types

| Asset | Created via | Purpose |
|---|---|---|
| `QuestData` | Assets → Create → Project → Quests → Quest | A title, description, list of objectives, list of rewards. |
| `CollectItemObjective` | Assets → Create → Project → Quests → Objectives → Collect Item | Reference to an `ItemData` + amount. |
| `TalkToNpcObjective` | …→ Talk To NPC | An NPC ID string. |
| `CraftItemObjective` | …→ Craft Item | Reference to a `RecipeData` + amount. |
| `UseAbilityObjective` | …→ Use Ability | Reference to an `AbilityData` + amount. |
| `QuestRegistry` | …→ Registries → Quest Registry | One per project. Auto-Populate. |
| `QuestReward` (struct, inline) | — | Item + amount, edited inside a `QuestData` asset. |

## 4. Setup steps in Unity

1. **Create the objective SOs** the quest needs (e.g. "Collect 3 Iron Ore" → a `CollectItemObjective` asset).
2. **Create a `QuestData`** asset. Set its title, description, drop the objective SOs into the `_objectives` array, drop reward items into `_rewards`.
3. **Create `QuestRegistry`** in `Data/Registries/`. Right-click → Auto-Populate.
4. **Drop the registry into `GameBootstrapper._questRegistry`.**
5. **Place a quest giver in the scene:** either `QuestGiverInteractable` (gives the quest on interact) or use a `DialogueNpcInteractable` with a `StartQuestAction` in a choice.
6. **Add `QuestLogView`** to the canvas. Press Q in Play to toggle.

## 5. Example usage

The pickup→objective→completion flow, with no code in the scene:

1. Player presses E on a `QuestGiverInteractable` → `QuestService.TryStart(quest)` runs.
2. Each objective's `Activate()` subscribes to its bus event.
3. Player picks up an Iron Ore. `InventoryService.TryAdd` publishes `ItemAddedEvent`.
4. The `CollectItemObjectiveRuntime` receives the event, checks if the item matches, increments `Current`.
5. When `Current >= Target`, `QuestRuntime.OnObjectiveProgress` checks all objectives. If all complete, all subscriptions tear down and state becomes `Completed`.
6. `QuestService.HandleStateChange` sees `Completed`, grants the reward items, transitions to `Rewarded`.
7. `QuestLogView` (which subscribed to `OnProgressChanged` per quest) rebuilds its display.

No object in this chain holds a hard reference to the next. The bus carries everything.

Starting a quest manually from any code:

```csharp
var quests = ServiceLocator.Get<IQuestService>();
quests.TryStart(myQuestData);
```

Checking quest state:

```csharp
var runtime = quests.GetRuntime(myQuestData);
if (runtime != null && runtime.State == QuestState.Active)
{
    foreach (var o in runtime.Objectives)
        Debug.Log($"  {o.Definition.Description}  {o.Current}/{o.Target}");
}
```

## 6. How to extend the system

**Add a new objective type.** This is the canonical extension point. Example: "Defeat N enemies of type X":

1. Add an `EnemyKilledEvent` to `GameEvents.cs`. Publish it from wherever your combat resolution lives.
2. Create `DefeatEnemyObjective : ObjectiveData` with fields for the enemy type and amount, overriding `CreateRuntime`.
3. Create `DefeatEnemyObjectiveRuntime : ObjectiveRuntime` that subscribes to `EnemyKilledEvent` in `Activate`.

`QuestService.cs` does not change. The new objective type just appears in the Create Asset menu.

**Add objective failure** (e.g. timer-based quests that fail): add an `IsFailed` property to `ObjectiveRuntime`, a fail check in `QuestRuntime.OnObjectiveProgress`, and a `QuestState.Failed` enum value. `QuestService` reacts to the new state the same way it reacts to `Completed`.

**Add prerequisite quests**: add a `QuestData[] _prerequisites` field to `QuestData`. In `QuestService.TryStart`, return false if any prereq isn't `Rewarded`. Quest giver UI can grey out unavailable quests.

**Add branching rewards based on choices**: rewards become a list of `QuestRewardOption` records; the quest grants the option the player picked via a dialogue. Wire through `DialogueActionData`.

## 7. Common mistakes

- **Subscribing to events in `ObjectiveRuntime` constructor instead of `Activate`.** If the quest is created but never started (e.g. preview UI), the runtime should not have side effects on the bus.
- **Forgetting to store the handler delegate in a field.** Each `ObjectiveRuntime` does this correctly (`_onItemAdded = OnItemAdded`). Don't pass method groups directly to Subscribe/Unsubscribe.
- **Mutating `Current` without calling `RaiseProgressChanged`.** The UI won't update. Use the protected helper.
- **Reusing the same `CollectItemObjective` asset across two quests with different targets.** SOs are *shared*. If you want different counts for the same item in two quests, make two SO assets. The runtime is per-quest, but the definition is shared.
- **Granting rewards outside `QuestService.GrantRewards`.** All reward logic lives there so that future versions (alternate rewards, currency, reputation) have one place to change.
- **Reading `runtime.Objectives` without checking that `runtime` is not null.** `GetRuntime` returns null for inactive quests.

## 8. Minimal code example

A new objective type — visit a region:

```csharp
public readonly struct RegionEnteredEvent
{
    public readonly string RegionId;
    public RegionEnteredEvent(string id) { RegionId = id; }
}

[CreateAssetMenu(menuName = "Project/Quests/Objectives/Visit Region")]
public sealed class VisitRegionObjective : ObjectiveData
{
    [SerializeField] private string _regionId;
    public string RegionId => _regionId;

    public override ObjectiveRuntime CreateRuntime(IEventBus bus)
        => new VisitRegionObjectiveRuntime(this, bus);
}

public sealed class VisitRegionObjectiveRuntime : ObjectiveRuntime
{
    private readonly VisitRegionObjective _def;
    private readonly Action<RegionEnteredEvent> _onEntered;

    public override int Target => 1;

    public VisitRegionObjectiveRuntime(VisitRegionObjective def, IEventBus bus) : base(def, bus)
    {
        _def = def;
        _onEntered = e => { if (e.RegionId == _def.RegionId && !IsComplete) { Current = 1; RaiseProgressChanged(); } };
    }

    public override void Activate()   => Bus.Subscribe(_onEntered);
    public override void Deactivate() => Bus.Unsubscribe(_onEntered);
}
```

One C# file, one SO asset, one new event type. `QuestService` knew nothing about this and still doesn't.
