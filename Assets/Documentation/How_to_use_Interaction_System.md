# How to use — Interaction System

## 1. System purpose

The interaction system is the contract between *anything in the world the player can interact with* and *the player*. The player's code never knows that pickups, NPCs, crafting stations, and portals are different things — it only knows `IInteractable`.

Every interactable in the scene implements one tiny interface. The player raycasts from the camera, finds the closest one in range, shows a prompt, and dispatches `Interact()` on E. That's it.

The system has no save state, no UI of its own beyond a label, and no dependency on any gameplay system. It's the thinnest of the nine and a good entry point for understanding the project's interface-first style.

## 2. Main classes

| Class | Role |
|---|---|
| `IInteractable` | The contract. Three methods: `Prompt`, `CanInteract`, `Interact`. |
| `InteractionContext` | Passed to `Interact()`. Holds the GameObject that triggered it. |
| `PlayerInteractor` | MonoBehaviour on the player. Raycasts each frame, manages focus, dispatches on E. |
| `InteractionPromptView` | The world-space label that says "Press E to pick up X". Optional. |

Other systems implement `IInteractable` directly on their own GameObjects: `ItemPickup`, `NpcInteractable`, `DialogueNpcInteractable`, `CraftingStationInteractable`, `DungeonPortalInteractable`.

## 3. Main ScriptableObjects/data types

**None.** Interaction has no data assets. Every interactable is a MonoBehaviour authored in the scene.

## 4. Setup steps in Unity

1. On the Player GameObject, add `PlayerInteractor`.
2. Assign `_rayOrigin` to the player's camera transform. (Defaults to `Camera.main` at runtime if left empty.)
3. Set `_range` to 2.5 or 3 meters.
4. Create an `Interactable` layer (Edit → Project Settings → Tags and Layers).
5. Set `_interactableMask` to that layer.
6. Optionally, drop an `InteractionPromptView` somewhere on the canvas, wire its `_label`, and assign it to the interactor.

That's the entire setup. Every interactable scene object goes on the `Interactable` layer.

## 5. Example usage

A wooden chest that gives the player gold on first interaction, then refuses:

```csharp
using Project.Core;
using Project.Systems.Interaction;
using Project.Systems.Inventory;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public sealed class TreasureChest : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemData _gold;
    [SerializeField] private int _amount = 50;
    private bool _opened;

    public string Prompt => _opened ? "(empty)" : "Press E to open chest";
    public bool CanInteract(InteractionContext ctx) => !_opened;

    public void Interact(InteractionContext ctx)
    {
        if (!ServiceLocator.TryGet<IInventory>(out var inv)) return;
        inv.TryAdd(_gold, _amount);
        _opened = true;
    }
}
```

Drop the script on a cube, set the layer to Interactable, assign the gold ItemData and amount. Done — no other system needs to know this exists.

## 6. How to extend the system

**Add a new kind of interactable:** Write a new MonoBehaviour, implement `IInteractable`, attach to a collider on the Interactable layer. The Player finds it through the interface — no registry, no factory.

**Add hold-to-interact (not just press):** Modify `PlayerInteractor` to track key duration on `InteractPressed` (you'd add an `InteractHeld` to `IInputProvider`). Pass the duration via `InteractionContext` so each interactable can decide what to do with it.

**Per-interactable range or shape:** Add a virtual `MaxRange` to `IInteractable` and use it in the raycast filter. Or use a `SphereOverlap` instead of a ray for AOE pickups.

**Highlight on focus:** Add a `Focused`/`Unfocused` pair of methods to `IInteractable` (default-implemented to no-op so existing types don't break). `PlayerInteractor` already tracks focus changes — wire them up to call these methods.

## 7. Common mistakes

- **Forgetting to set the Interactable layer** on the interactor's mask. Without it the raycast hits everything (or nothing) and focus jitters.
- **Calling `Camera.main` in `Update()`.** It's expensive. The interactor caches the camera transform on Start; do the same in custom interactables.
- **Returning `true` from `CanInteract()` unconditionally** in a stateful interactable. If the chest is empty, `CanInteract` must return false so the prompt hides cleanly.
- **Destroying the interactable inside `Interact()` without re-running focus.** The interactor calls `UpdateFocus()` after dispatch for exactly this reason — don't bypass it.
- **Placing an interactable's collider on a different GameObject than the script.** The interactor uses `GetComponentInParent<IInteractable>`, so the script must be on the collider or a parent.

## 8. Minimal code example

The full contract:

```csharp
public interface IInteractable
{
    string Prompt { get; }
    bool CanInteract(InteractionContext ctx);
    void Interact(InteractionContext ctx);
}
```

Three methods. Anything in the world that implements this is fully integrated with the player — no registration, no manager, no event hookup.
