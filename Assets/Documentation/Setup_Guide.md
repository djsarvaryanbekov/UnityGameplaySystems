# Setup Guide

How to get this project running locally from a fresh extract.

---

## Requirements

| Tool | Version |
|---|---|
| Unity Editor | 2022.3 LTS (any patch). Also works on Unity 6000 LTS. |
| Disk space | ~500 MB after import (Library cache) |
| OS | Windows, macOS, or Linux — no platform-specific code |

You don't need any external SDKs, asset store packages, or git submodules.

---

## First-time setup

1. **Extract the ZIP** somewhere outside of `Downloads/` or system folders. Unity is happier with simple paths.

2. **Install Unity 2022.3 LTS via Unity Hub.** If you have a newer version that's fine — Unity will offer to upgrade the project on open. Click *Continue* if prompted.

3. **Open in Unity Hub → Add → Add project from disk** and select the project root (the folder containing `Assets`, `Packages`, and `ProjectSettings`).

4. **Wait for the first import.** Unity will:
   - Download any missing packages from `Packages/manifest.json` (TextMeshPro, UGUI, Test Framework)
   - Generate `Library/` (cache) — about 1 minute
   - Generate `.meta` files for every asset

5. **When TextMeshPro prompts to import essentials, click *Import TMP Essentials*.** This unlocks the UI fonts. You don't need the Examples & Extras package.

6. **Open the demo scene** at `Assets/_Project/Scenes/GameplaySystemsDemo.unity`. If the scene file doesn't exist yet, create it (see `Demo_Scene_Guide.md`).

7. **Press Play.**

---

## Verifying the install

Run the test suite to confirm everything compiled cleanly:

1. **Window → General → Test Runner**
2. Switch to the **EditMode** tab.
3. Click **Run All**.

You should see ~27 green checkmarks. If any are red, the console will show the failure line.

If you see compile errors in the console before this point, check:

- TextMeshPro essentials were imported (otherwise `using TMPro;` won't resolve)
- The Unity version is 2022.3 LTS or newer
- No leftover `.meta` files from a previous extract are out of sync — delete `Library/` and reopen if so

---

## About `.meta` files

This project ships *without* `.meta` files. Unity generates them fresh on first import, which means every install gets unique asset GUIDs.

**Consequence:** scene and prefab references must be wired in the inspector on first open. The project's `Data/` folder is empty by design — you create the SO assets, then assign references in the bootstrapper. The `Demo_Scene_Guide.md` walks through this.

If you'd prefer pre-wired assets, you can do one of:

- Open the project once, then commit the generated `.meta` files to your fork.
- Create the SO assets via the Create Asset menu, then run the *Auto-Populate From Project* context menu on each registry to fill them automatically.

---

## Project structure

```
Unity_Gameplay_Systems_Demo_Pack/
├── Assets/
│   ├── _Project/
│   │   ├── Scripts/        Production code (one assembly: Project.asmdef)
│   │   ├── Data/           ScriptableObject assets (created by you)
│   │   ├── Scenes/         Demo scene
│   │   └── Prefabs/        UI and dungeon prefabs
│   └── Tests/              EditMode + PlayMode tests (separate assembly)
├── Packages/manifest.json  Unity package dependencies
├── ProjectSettings/        Unity project version + settings
├── README.md
├── LICENSE                 MIT
└── .gitignore              Standard Unity ignores
```

For details on building the demo scene, see `Demo_Scene_Guide.md`.
For the architecture that ties everything together, see `Architecture_Overview.md`.
For per-system usage, see the individual `How_to_use_*.md` files.
