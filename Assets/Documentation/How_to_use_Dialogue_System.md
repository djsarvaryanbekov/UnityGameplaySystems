# How to use — Dialogue System

## 1. System purpose

Dialogues are node graphs stored in a single ScriptableObject. Each node has a speaker, body text, and zero-or-more choices. Each choice has display text, a list of actions to execute when chosen, and the index of the next node (-1 to end).

Choices have *consequences*. Those consequences are themselves ScriptableObject assets — `StartQuestAction`, `GiveItemAction`, `EndDialogueAction`, plus any custom action you write. This is the strategy-via-SO pattern at work: adding a new kind of consequence requires one C# file and one SO, with no changes to `DialogueService`.

When a dialogue starts, the system publishes `NpcTalkedEvent` with the NPC's ID. The quest system's `TalkToNpcObjective` listens to this event — dialogue and quests stay decoupled.

## 2. Main classes

| Class | Role |
|---|---|
| `IDialogueService` / `DialogueService` | Runs one dialogue at a time. `Begin`, `Choose`, `End`. |
| `DialogueActionData` (abstract) | Base SO for choice consequences. |
| `StartQuestAction` / `GiveItemAction` / `EndDialogueAction` | The three built-in actions. |
| `DialogueActionContext` | Read-only struct of services passed to each action. |
| `DialogueView` | UI panel with speaker, body, choice buttons. |
| `DialogueNpcInteractable` | Inherits `NpcInteractable`, starts a dialogue on interact. |

## 3. Main ScriptableObjects/data types

| Asset | Created via | Purpose |
|---|---|---|
| `DialogueData` | Assets → Create → Project → Dialogue → Dialogue | One per conversation. Array of `DialogueNode`s. |
| `DialogueNode` (struct, inline) | — | Speaker name, body text, array of choices. |
| `DialogueChoice` (struct, inline) | — | Display text, array of actions, next node index. |
| `StartQuestAction` | …→ Actions → Start Quest | References a `QuestData`. |
| `GiveItemAction` | …→ Actions → Give Item | References an `ItemData` + amount. |
| `EndDialogueAction` | …→ Actions → End Dialogue | No fields. Ends the conversation. |

## 4. Setup steps in Unity

1. **Create action SOs** as needed (`StartQuestAction` with the quest assigned, `GiveItemAction` with the item, etc.).
2. **Create a `DialogueData`** asset. The inspector shows a `Nodes` array. For each node:
   - Set speaker name and body text.
   - Add choices. Each choice has text, a `NextNodeIndex` (use -1 to end), and an `Actions` array (drop action SOs in).
3. **Add a `DialogueNpcInteractable`** to an NPC GameObject. Set `_npcId` (used for `TalkToNpcObjective` matching). Assign the `DialogueData`. Optionally assign `_repeatDialogue` for a different conversation after the first is completed.
4. **Add `DialogueView`** to the canvas. Wire `_root`, `_speakerLabel`, `_textLabel`, `_choicesParent`, `_choiceButtonPrefab` (any UI Button with a TMP_Text child).

## 5. Example usage

Authoring a quick "fetch quest" dialogue in the inspector:

```
Nodes:
  [0]
    Speaker: Smith
    Text: I lost my hammer in the woods. Can you bring it back?
    Choices:
      [0] "I'll find it." -> NextNodeIndex 1, Actions: [StartQuestAction(FindHammer)]
      [1] "Not interested." -> NextNodeIndex -1, Actions: []
  [1]
    Speaker: Smith
    Text: Thank you! Take this for your trouble.
    Choices: (empty — the dialogue auto-renders an "End" button)
```

Starting a dialogue from code (without an NPC):

```csharp
if (ServiceLocator.TryGet<IDialogueService>(out var dialogue))
{
    dialogue.Begin(myDialogueData, npcId: "TutorialVoice");
}
```

Reacting to dialogue completion:

```csharp
var bus = ServiceLocator.Get<IEventBus>();
bus.Subscribe<DialogueEndedEvent>(e => Debug.Log($"Finished: {e.Dialogue.name}"));
```

(Remember to store the delegate in a field for unsubscribing.)

## 6. How to extend the system

**Add a new action type.** This is the canonical extension. Example: an action that plays a sound.

```csharp
[CreateAssetMenu(menuName = "Project/Dialogue/Actions/Play Sound")]
public sealed class PlaySoundAction : DialogueActionData
{
    [SerializeField] private AudioClip _clip;
    public override void Execute(DialogueActionContext ctx)
    {
        if (_clip != null && ctx.Dialogue is MonoBehaviour mb)
            AudioSource.PlayClipAtPoint(_clip, Camera.main.transform.position);
    }
}
```

`DialogueService.cs` does not change. The new action shows up in the Create menu.

**Add conditional choices** (e.g. "show this choice only if player has X"): add an `ICondition` abstract SO with `Check(ctx)`. Add a `Conditions[]` field to `DialogueChoice`. In `DialogueView.BuildChoices`, skip choices whose conditions fail. The conditions are themselves the strategy-via-SO pattern.

**Add a node graph editor:** use GraphView (Unity 2022+ has `UnityEditor.Experimental.GraphView`). Maintains `DialogueData` as the source of truth — the editor reads and writes the same array. The runtime code doesn't change.

**Replace `NpcTalkedEvent` with NPC-specific events**: don't. The string ID is the right level of decoupling. NPC identity is content, not code.

**Allow dialogues to pause and resume** (combat interrupts a conversation): `DialogueService` is stateful; `End()` clears state, but a `Pause()` could preserve current node. Add `Resume()` and a save field. Make sure pause/resume rounds-trip through `ISaveable`.

## 7. Common mistakes

- **`NextNodeIndex` pointing to a non-existent index.** The system ends the dialogue gracefully but it's confusing. Use -1 for explicit end.
- **Actions modifying `_current` without going through `End()`.** The `DialogueService` snapshots `_current` before running actions and checks if it changed. If you write a custom action that swaps dialogues, do it via `ctx.Dialogue.End()` + a new `Begin()`, not by editing internal state.
- **Putting an `EndDialogueAction` AND a `NextNodeIndex >= 0` on the same choice.** The action ends the dialogue immediately; the next-node never fires. Either is fine; both is a bug.
- **Reusing one `DialogueData` for multiple NPCs with shared content.** SOs are shared. If "completed" state should be per-NPC, key the completion set by `(dialogue.Id, npcId)` instead of just `dialogue.Id` — currently it's per-dialogue.
- **Forgetting that `DialogueActionContext` services may be null** (in tests, or in a scene that doesn't have all services registered). Always null-check `ctx.Quests`, `ctx.Inventory` etc.

## 8. Minimal code example

The action contract:

```csharp
public abstract class DialogueActionData : ScriptableObject
{
    public abstract void Execute(DialogueActionContext ctx);
}
```

And the context it receives:

```csharp
public readonly struct DialogueActionContext
{
    public readonly IDialogueService Dialogue;
    public readonly IQuestService Quests;
    public readonly IInventory Inventory;
    public readonly string NpcId;
}
```

One abstract method, one struct of services. Every action in the system is just a different override of `Execute`.
