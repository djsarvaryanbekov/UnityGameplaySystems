# How to use — Save System

## 1. System purpose

The save system persists the state of every other system to disk and restores it on load. It uses a coordinator pattern: each system owns its own DTO and (de)serializes its own data; `SaveService` only knows how to iterate `ISaveable`s and route blobs by key.

**`SaveService` has zero compile-time references to any gameplay system.** Adding a new system that needs persistence doesn't touch save code at all — the new system implements `ISaveable`, registers itself, and inherits save support for free. The cleanest demonstration of OCP in the project.

The on-disk format is JSON. Save files are human-readable, which is excellent for debugging and tolerable for ship if you don't care about cheating.

## 2. Main classes

| Class | Role |
|---|---|
| `ISaveable` | The contract every persistent system implements. |
| `SaveService` | Coordinator. `Save(slot)` and `Load(slot)`. Knows nothing about specific systems. |
| `ISaveProvider` / `JsonFileSaveProvider` | Reads/writes raw payloads. File IO lives here. |
| `ISaveSerializer` / `JsonSaveSerializer` | Turns `GameSaveData` ↔ string. |
| `ISaveRegistry` / `SaveRegistry` | List of registered `ISaveable`s, in registration order. |
| `GameSaveData` | Top-level envelope. Version + two parallel arrays of keys and blobs. |
| `SaveInputHandler` | MonoBehaviour. Binds F5 → Save, F9 → Load. |

## 3. Main ScriptableObjects/data types

**None.** Saves are runtime data, not authored assets.

## 4. Setup steps in Unity

Set up by `GameBootstrapper` automatically. There's nothing for the user to wire in the inspector beyond the bootstrapper itself.

What the bootstrapper does (already in code, listed for reference):

1. Constructs `SaveRegistry`, `JsonFileSaveProvider`, `JsonSaveSerializer`.
2. Constructs `SaveService` with those four pieces.
3. Registers each gameplay system's `ISaveable` in a fixed order:
   - `inventory → equipment → quest → player → dialogue → ability → dungeon`
4. Adds a `SaveInputHandler` MonoBehaviour to itself, binding F5/F9.

Save files live at:

- **Windows:** `%USERPROFILE%\AppData\LocalLow\<Company>\<Product>\Saves\quick.json`
- **macOS:** `~/Library/Application Support/<Company>/<Product>/Saves/quick.json`
- **Linux:** `~/.config/unity3d/<Company>/<Product>/Saves/quick.json`

(All three derive from `Application.persistentDataPath`.)

## 5. Example usage

Saving from anywhere:

```csharp
var save = ServiceLocator.Get<SaveService>();
save.Save("quick");
```

Loading:

```csharp
if (save.Load("quick")) Debug.Log("Loaded.");
else                    Debug.Log("No save in that slot.");
```

Checking if a slot exists (e.g. to enable a Continue button):

```csharp
bool hasSave = save.Exists("quick");
```

What a save file looks like:

```json
{
  "Version": 1,
  "SavedAtUtc": "2026-05-12T15:11:00.0000000Z",
  "Keys": ["inventory", "equipment", "quests", "player", "dialogue", "abilities", "dungeon"],
  "Blobs": [
    "{"Slots":[{"ItemId":"...","Amount":3}, ...]}",
    "{"Equipped":[...]}",
    ...
  ]
}
```

Each blob is its system's DTO serialized via `JsonUtility.ToJson`. The save service never parses inside the blobs — that's the system's job during `RestoreState`.

## 6. How to extend the system

**Make a new system saveable.** Implement `ISaveable`:

```csharp
public sealed class SettingsService : ISaveable
{
    public string SaveKey => "settings";

    public object CaptureState() => new SettingsSaveData { MasterVolume = 0.8f };

    public void RestoreState(object state)
    {
        if (state is string json && !string.IsNullOrEmpty(json))
        {
            var dto = JsonUtility.FromJson<SettingsSaveData>(json);
            // apply dto values
        }
    }
}

[System.Serializable]
public sealed class SettingsSaveData
{
    public float MasterVolume;
}
```

Then register with the bootstrapper:

```csharp
var settings = new SettingsService();
ServiceLocator.Register(settings);
saveRegistry.Register(settings);
```

**Add multiple save slots:** the API already supports it — pass different `slot` strings. Build UI that lists `Directory.GetFiles(savesDir)` and lets the player pick.

**Add autosave:** add a MonoBehaviour that calls `Save("auto")` on a timer or on specific events (quest completion, area transition). The save service is reentrant — concurrent saves to different slots are fine.

**Encrypt save files:** write a new `ISaveSerializer` that wraps `JsonSaveSerializer` and applies AES. Replace the registration in `GameBootstrapper`. No other code changes.

**Switch to binary format:** same — new `ISaveSerializer` and `ISaveProvider`. Drop in. The interfaces are deliberately minimal so the implementation can swap.

**Migrate old save versions:** when bumping `CurrentVersion`, check `data.Version` in `Load` and run migration on the parsed `GameSaveData` before passing to systems. Each system's DTO has its own versioning if it needs it.

## 7. Common mistakes

- **Capturing a Unity object (Transform, GameObject) in your DTO.** `JsonUtility.ToJson` will silently produce garbage. Capture position as `Vector3`, not as a Transform reference.
- **Returning a non-`[Serializable]` class from `CaptureState`.** Unity's JsonUtility silently produces `{}`. Always mark DTOs `[Serializable]`.
- **Forgetting to clear state in `RestoreState` before applying the loaded blob.** Loading a save with 2 items into an inventory that already has 5 will leave 7 unless you reset first. Most services in this project do `_slots = empty` or `_quests.Clear()` at the top of `RestoreState`.
- **Subscribing to bus events in a service constructor, but not unsubscribing during `RestoreState` reset.** Quest service handles this correctly (`Deactivate()` on every objective, then rebuild). Do the same in custom systems.
- **Forgetting to register a new `ISaveable` with the bootstrapper.** The service exists, the save file omits it silently. Nothing is wrong at compile time; it just doesn't persist.
- **Loading mid-frame without thinking about ordering.** If `EquipmentService.RestoreState` runs before `InventoryService.RestoreState`, equipment can't be put back because inventory has nothing in it yet. The bootstrapper enforces the right order.
- **Treating Asset references as save-safe.** Always use GUIDs via registries. Direct object references will work in Editor but break in builds where serialization paths differ.

## 8. Minimal code example

The full contract:

```csharp
public interface ISaveable
{
    string SaveKey { get; }
    object CaptureState();
    void RestoreState(object state);
}
```

Three members. Anything that implements them participates in save/load with no further integration.

The handshake `SaveService` runs:

```csharp
// On Save:
var blob = JsonUtility.ToJson(saveable.CaptureState());
data.Set(saveable.SaveKey, blob);

// On Load:
if (data.TryGet(saveable.SaveKey, out var blob))
    saveable.RestoreState(blob);   // string passed in; system parses its own DTO
```

That's the whole save layer in two snippets.
