# How to use — Procedural Level Generator

## 1. System purpose

A deterministic seed-based dungeon generator. Same seed always produces the same dungeon. The generator is pure C# (no Unity dependencies in `DungeonGenerator`, `GridMap`, `Room`), which means it's testable in EditMode without a scene.

A separate `IDungeonRenderer` turns the `DungeonResult` into actual GameObjects. The shipped renderer (`PrimitiveDungeonRenderer`) spawns one primitive cube per tile — fine for a demo, not for production. Swap it for a tilemap or instanced-mesh renderer without touching the generator.

The save layer persists only the seed (~30 bytes). On load, the dungeon regenerates from that seed in milliseconds. This is intentionally not a "save every tile" design.

## 2. Main classes

| Class | Role |
|---|---|
| `DungeonGenerator` | Pure C#. `Generate(seed)` returns a `DungeonResult`. |
| `GridMap` | 2D `TileType[,]`. No Unity dependencies. |
| `Room` | Read-only struct. Rectangle + helpers (`CenterX`, `Overlaps`). |
| `DungeonResult` | Seed + GridMap + list of rooms. |
| `DungeonState` | Service-layer object holding the current seed. ISaveable. |
| `IDungeonRenderer` / `PrimitiveDungeonRenderer` | Renders a result to the scene. |
| `DungeonDebugView` | MonoBehaviour. Wires R (regenerate), drives the renderer, teleports the player into the first room. |
| `DungeonPortalInteractable` | Pickup-like world object; entering generates a new dungeon. |

## 3. Main ScriptableObjects/data types

| Asset | Created via | Purpose |
|---|---|---|
| `DungeonGenerationSettings` | Assets → Create → Project → LevelGen → Settings | Grid size, room size range, max attempts, margin. |

## 4. Setup steps in Unity

1. **Create `DungeonGenerationSettings`** under `Data/`. Defaults are sensible (48×48 grid, 4-9 room size).
2. **In the scene, create an empty `Dungeon` GameObject.**
3. **Add `PrimitiveDungeonRenderer`**. Create two simple materials (floor + wall) and assign them.
4. **Add `DungeonDebugView`**. Assign:
   - `_settings` → the settings SO
   - `_renderer` → the `PrimitiveDungeonRenderer` component
   - `_player` → the player GameObject (for teleport-on-generate)
   - `_seedLabel` → a TMP_Text somewhere on the canvas, if you want the seed visible
5. **Add a `DungeonPortalInteractable`** somewhere in the world (any cube on the Interactable layer). Press E to generate a fresh dungeon.

## 5. Example usage

Generating from code (without a portal):

```csharp
var settings = ScriptableObject.FindObjectsOfType<DungeonGenerationSettings>()[0];
var generator = new DungeonGenerator(settings);
var result = generator.Generate(seed: 42);

Debug.Log($"Rooms: {result.Rooms.Count}");
for (int x = 0; x < result.Map.Width; x++)
    for (int y = 0; y < result.Map.Height; y++)
        if (result.Map.Get(x, y) == TileType.Floor) /* ... */;
```

Triggering generation from anywhere (this is what the portal does):

```csharp
var state = ServiceLocator.Get<DungeonState>();
state.SetSeed(UnityEngine.Random.Range(int.MinValue, int.MaxValue));
// DungeonDebugView listens on state.OnSeedChanged and handles render + teleport.
```

The seed-only save in action:

```csharp
// DungeonState.CaptureState() returns:
new DungeonSaveData { HasDungeon = true, Seed = 42 }
// Save file contains roughly 30 bytes for this system.
// On Load, RestoreState sets ActiveSeed and fires OnSeedChanged — DungeonDebugView regenerates.
```

## 6. How to extend the system

**Add a new room/corridor algorithm.** The current generator places rooms randomly, then connects each to the previous with an L-corridor. To swap algorithms, write a new method (e.g. `GenerateBspTree`) and have `Generate` call it based on a setting. Or make `DungeonGenerator` itself an interface and create multiple concrete generators.

**Add tile types** (doors, traps, water): add to `TileType` enum. Update `PrimitiveDungeonRenderer.SpawnTile` to handle the new types. Save format unaffected — only the seed persists.

**Spawn enemies / items deterministically.** Use the same seed: in `DungeonGenerator`, after placing rooms, iterate them with a *new* `System.Random(seed)` to pick spawn points. Same seed → same enemy placement on load. (Don't use `UnityEngine.Random` — it's global state.)

**Add a navmesh bake** after generation. `NavMeshSurface.BuildNavMesh()` works on the generated cubes. Trigger it in `DungeonDebugView.RenderFromSeed` after the renderer finishes.

**Tilemap rendering instead of cubes.** Write `TilemapDungeonRenderer : MonoBehaviour, IDungeonRenderer`. In `Render`, set tiles on a Unity Tilemap. Swap it in for `PrimitiveDungeonRenderer` in the scene. The generator and `DungeonState` are unchanged.

**Multiple dungeons (different biomes):** create multiple `DungeonGenerationSettings` SOs (`ForestSettings`, `IceCaveSettings`). Switch settings based on which portal the player used. Save the active settings reference (by name or GUID) alongside the seed.

## 7. Common mistakes

- **Using `UnityEngine.Random` inside the generator.** It's global; reseeding affects other systems. Use `System.Random` (the generator already does).
- **Spawning the player into the dungeon before the renderer has run.** `DungeonDebugView` handles this in `RenderFromSeed` — renderer first, then teleport. Don't bypass.
- **Spawning thousands of GameObjects without pooling.** `PrimitiveDungeonRenderer.Clear` destroys all and rebuilds. For a 48×48 dungeon that's a few hundred objects, which is fine for a demo but not for a real game. Pool by tile type.
- **Saving the full grid instead of just the seed.** Don't. The seed is the source of truth. If your generator becomes non-deterministic (e.g. by reading `Time.time`), saves break — fix the generator, don't bandaid the save.
- **Forgetting to clear the old dungeon before rendering a new one.** `PrimitiveDungeonRenderer.Render` calls `Clear()` first. If you write a custom renderer, do too — or you'll leak GameObjects.
- **Generating in `Awake`.** Other services haven't registered yet. `DungeonDebugView` uses `Start`, and only renders if `DungeonState.ActiveSeed` was already set (e.g. by save/load).
- **Forgetting to disable the player's `CharacterController` during teleport.** Setting `transform.position` while the CC is enabled gets immediately overwritten. The teleport code disables it, sets position, re-enables.

## 8. Minimal code example

The full save data for the dungeon system:

```csharp
[System.Serializable]
public sealed class DungeonSaveData
{
    public bool HasDungeon;
    public int Seed;
}
```

Two fields. A bool and an int. That's the entire on-disk representation of a procedurally generated dungeon.

The generator's public surface:

```csharp
public sealed class DungeonGenerator
{
    public DungeonGenerator(DungeonGenerationSettings settings);
    public DungeonResult Generate(int seed);
}
```

One constructor, one method. The method is pure (same input → same output, no side effects). Unit tests verify this directly; see `Assets/Tests/EditMode/DungeonGeneratorTests.cs`.
