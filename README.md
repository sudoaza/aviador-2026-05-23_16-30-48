# aviador

Unity 6 LTS air-combat prototype targeting Android tablets (Android 12+, ARM64, Vulkan-first).

## Status

In development. Currently working through Milestones 0 + 1 (project setup and flyable aircraft).

## Stack

- Unity 6 LTS, URP (Mobile profile), IL2CPP, ARM64
- Unity Input System, Cinemachine
- C#

## Layout

- `Assets/_Game/` — all gameplay code, scenes, prefabs, ScriptableObject configs
- `docs/PLAN.md` — full technical development plan (source of truth for design decisions)

## Bootstrapping (one-time, in Unity Hub)

1. Create a new Unity 6 LTS project at this folder using the **Universal 3D (URP)** template.
2. In Package Manager, ensure **Input System**, **Cinemachine**, and **Universal RP** are installed.
3. Accept the prompt to switch to the new Input System backend (Editor restarts).

## After opening the project for the first time

1. Wait for Unity to finish importing all assets (check the bottom-right progress bar).
2. From the menu, run **Tools > Aviador > Setup Scene (M0+M1)**.
   - This creates `Assets/_Game/Scenes/OceanArena_Prototype.unity`, `Assets/_Game/Prefabs/Aircraft/PlayerAircraft.prefab`, `Assets/_Game/Prefabs/UI/MobileHUD.prefab`, `Assets/_Game/ScriptableObjects/AircraftConfigs/PlayerAircraftConfig.asset`, and `Assets/_Game/Materials/Ocean.mat`, then registers the scene in Build Settings.
3. Open `Assets/_Game/Scenes/OceanArena_Prototype.unity` and press **Play**.
   - In the Editor, the desktop fallback input is active (forced via `AircraftInputSource.forceDesktopInEditor`).
   - Controls: **W/S** pitch, **A/D** roll, **Q/E** yaw, **LeftShift / LeftCtrl** throttle up/down, **Space** fire (M3), **C** camera switch (M2), **Esc** pause.
4. To build for Android: **File > Build Profiles > Android > Build And Run** with the tablet connected over USB (USB debugging enabled).

If `Tools > Aviador > Setup Scene` fails with "AircraftControls.inputactions not found", run it once more after Unity finishes importing — the first import sometimes lags creating the asset.

## See

- [docs/PLAN.md](docs/PLAN.md) — milestones, architecture, performance budget, hard constraints.
