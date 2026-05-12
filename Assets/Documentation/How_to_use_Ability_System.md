# How to use — Ability System

## 1. System purpose

Abilities are ScriptableObject definitions with a cost, cooldown, target type, and a list of *effects*. Effects are themselves ScriptableObjects — `HealEffect`, `DamageEffect`, `BuffEffect`, `DashEffect` — and each one's `Apply(context)` method does its job in isolation. The system composes effects: one ability can heal, dash, and buff in a single cast.

Stat buffs use source-tagged modifiers (same mechanism as equipment) with a unique-per-cast token, so multiple stacking buffs from the same ability remove independently. A coroutine helper handles delayed buff removal.

The `AbilityService` validates costs and cooldowns, applies effects, and ticks. The `AbilityBarView` is the hotbar UI. Pressing 1-5 fires the ability bound to that slot.

## 2. Main classes

| Class | Role |
|---|---|
| `IAbilityService` / `AbilityService` | Validates costs/cooldowns, dispatches effects, ticks cooldowns. |
| `AbilityRuntime` | Per-ability state (cooldown remaining). |
| `AbilityContext` | Read-only struct passed to each effect. Caster, stats, inventory, camera. |
| `AbilityEffectData` (abstract) | Base SO for effects. |
| `HealEffect` / `DamageEffect` / `BuffEffect` / `DashEffect` | The four built-in effects. |
| `BuffRemovalRunner` | MonoBehaviour helper attached on demand for time-delayed buff removal. |
| `IDamageable` / `HealthComponent` | Anything that can take damage or be healed. |
| `AbilityRegistry` | Maps ability GUID → `AbilityData` for save/load. |
| `AbilityBarView` / `AbilitySlotView` | Hotbar UI. Also drives `AbilityService.Tick`. |

## 3. Main ScriptableObjects/data types

| Asset | Created via | Purpose |
|---|---|---|
| `AbilityData` | Assets → Create → Project → Abilities → Ability | One per ability. Cost, cooldown, target, effects. |
| `HealEffect` | …→ Effects → Heal | Amount. |
| `DamageEffect` | …→ Effects → Damage | Amount, range, hit mask. |
| `BuffEffect` | …→ Effects → Buff | Stat, amount, duration. |
| `DashEffect` | …→ Effects → Dash | Distance, obstacle mask. |
| `AbilityRegistry` | …→ Registries → Ability Registry | Auto-Populate. |

## 4. Setup steps in Unity

1. **Create effect SOs.** E.g. `BasicHealEffect` (HealEffect with amount 25).
2. **Create `AbilityData`** assets. Set:
   - Display name, icon, description
   - Cost type (Mana / Stamina / None) and cost amount
   - Cooldown (seconds)
   - Target type (Self / ForwardLine / Area)
   - Effects array (drop one or more effect SOs in)
3. **Create `AbilityRegistry`** in `Data/Registries/`. Auto-Populate.
4. **Drop the registry into `GameBootstrapper._abilityRegistry`.**
5. **Add `AbilityBarView` to the canvas.** Set `_bindings` to the five abilities, one per slot. Set `_caster` to the player GameObject. Wire `_slotViews` to five `AbilitySlotView` prefabs.
6. **Ensure the player has `HealthComponent`** for `HealEffect` to work, and `PlayerStats` for `BuffEffect`.
7. **For `DamageEffect`**, give your enemy/target GameObjects an `IDamageable` (e.g. attach `HealthComponent`).

The `AbilityBarView` automatically drives `AbilityService.Tick(Time.deltaTime)` each frame in its own Update.

## 5. Example usage

Pressing 1 fires whatever's in slot 1. Under the hood:

```csharp
// In AbilityBarView.OnHotbarPressed(slotIndex):
var ability = _bindings[slotIndex - 1];
_service.TryActivate(ability, _caster);

// In AbilityService.TryActivate:
if (cooldown not ready) return false;
if (cost not affordable) return false;
foreach (var effect in ability.Effects) effect.Apply(ctx);
runtime.CooldownRemaining = ability.Cooldown;
_bus.Publish(new AbilityUsedEvent(ability));
```

Triggering an ability from code (e.g. an enemy's AI):

```csharp
var abilities = ServiceLocator.Get<IAbilityService>();
abilities.TryActivate(myAbility, enemyGameObject);
```

Reacting to ability use (this is how `UseAbilityObjective` works):

```csharp
private readonly Action<AbilityUsedEvent> _onAbilityUsed;
// Store in field, then bus.Subscribe(_onAbilityUsed) / Unsubscribe.
```

## 6. How to extend the system

**Add a new effect.** Subclass `AbilityEffectData`, override `Apply(ctx)`. Example: a teleport effect.

```csharp
[CreateAssetMenu(menuName = "Project/Abilities/Effects/Teleport")]
public sealed class TeleportEffect : AbilityEffectData
{
    [SerializeField] private float _range = 15f;

    public override void Apply(AbilityContext ctx)
    {
        if (ctx.CameraTransform == null) return;
        if (Physics.Raycast(ctx.CameraTransform.position, ctx.CameraTransform.forward,
                            out var hit, _range))
        {
            var cc = ctx.Caster.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            ctx.CasterTransform.position = hit.point;
            if (cc != null) cc.enabled = true;
        }
    }
}
```

`AbilityService` doesn't change. The new effect type appears in the Create menu.

**Add a charging / hold-to-channel ability**: the simplest path is a new effect type that listens to a "key held" duration via `AbilityContext`. Or: add an `IChannelable` interface to abilities and route hold input from `IInputProvider` separately.

**Add resource types** (e.g. rage, focus): extend `ResourceType` enum and add cases in `AbilityService.TryActivate`. `PlayerStats` would need parallel `TrySpendStamina` etc. Each new resource follows the same shape as `TrySpendMana`.

**Add ability slots beyond 5**: bump the array sizes on `AbilityBarView._bindings` and `_slotViews`. Update `UnityInputProvider` to handle keys 6-9. Nothing else changes.

**Add passive abilities** (always-on): on register, run their `Apply` immediately with the player as caster. They have zero cost / zero cooldown. Or build a `PassiveEffect` base that activates differently.

**Targeted abilities (click-to-cast on an enemy)**: extend `AbilityContext` to carry an explicit target. UI layer captures the click and calls `TryActivate` with the target.

## 7. Common mistakes

- **Not setting `_caster` on `AbilityBarView`.** Then hotbar presses do nothing — `TryActivate` returns false because caster is null.
- **Forgetting `SetCameraTransform`.** `DamageEffect` raycasts from the camera. Without it, no damage. `GameBootstrapper` does this; if you wire abilities yourself, do too.
- **Reusing `BuffEffect` modifier source between casts.** The effect already creates a new `object()` per cast — don't bypass it. If you do, two stacked buffs of the same kind will collapse into one.
- **Calling `Tick` more than once per frame.** Cooldowns drain twice as fast. `AbilityBarView.Update` does it; no other code should.
- **Adding a delay to an effect with `WaitForSeconds` directly in the effect SO.** SOs can't run coroutines. Use a helper MonoBehaviour like `BuffRemovalRunner`.
- **Targeting a `IDamageable` on a parent vs child mismatch.** `DamageEffect` uses `GetComponentInParent<IDamageable>` so the collider can be a child of the actor. Stick to that pattern.
- **Letting `AbilityRuntime` cooldowns persist forever after save/load.** Saved properly via `AbilitySaveData`; if you write your own, capture and restore.

## 8. Minimal code example

The effect contract and context:

```csharp
public abstract class AbilityEffectData : ScriptableObject
{
    public abstract void Apply(AbilityContext ctx);
}

public readonly struct AbilityContext
{
    public readonly GameObject Caster;
    public readonly Transform CasterTransform;
    public readonly IPlayerStats Stats;
    public readonly IInventory Inventory;
    public readonly Transform CameraTransform;
}
```

Effects never touch `ServiceLocator`. Everything they need comes through the context. This makes them trivially testable — pass a mock context.
