# Task 011 — Per-player HUD

Status: DONE (code committed; waiting for the user to check it in the Unity Editor)
Owner: Claude

## Goal

Each player's quadrant shows that player's own lap time and Nitro state, and nothing else's.

## Context

BLUR is an arcade combat racing game, Unity 6 LTS, C#, PC first. Phase 1 adds 4-player local split-screen. Phase 0 had one HUD (lap times from `LapTimer.cs`, Nitro state from `PowerUpHolder.cs`) for one player. Each of the 4 quadrants now needs its own copy, bound to its own car. Builds on Phase 0 and assumes tasks 002-005 and 007-010 were verified in the Editor.

Design reference: `docs/GAME_DESIGN.md`, Section 5 Phase 1.

## Scope

- A HUD per player, drawn inside that player's split-screen quadrant (for example one Canvas per camera, or one Canvas with 4 anchored panels).
- Each HUD shows: current lap time, last lap time, best lap time (from `LapTimer.cs` for that car), and whether Nitro is held (from `PowerUpHolder.cs` for that car).
- With 1 player, the HUD is full screen, as in Phase 0.

## Out of scope

Menus, race-end screens, standings, new power-ups, performance (task 012), online.

## Acceptance criteria

- Each quadrant shows its own car's lap times and Nitro state.
- No quadrant shows another player's numbers.
- With 1 player, the HUD looks the same as Phase 0.
- Lap times update live while driving.

## How to verify (user, in the Unity Editor)

1. Open the Prototype scene with 4 cars, press Play.
2. Drive slot 1 and check its quadrant updates. Check the other quadrants show their own cars' numbers.

## Blocked

(none)

## What changed

Files:

- Added `Assets/_Project/Scripts/PlayerHUD.cs`: one per player camera. It draws inside that camera's viewport, which is its quadrant:
  - "NITRO READY" at the top left, from that car's `PowerUpHolder`.
  - LAP, LAST and BEST at the top right, from that car's `LapTimer`, updating every frame.
  - It uses built-in IMGUI with the same layout, sizes and colors as Phase 0, measured against the quadrant instead of the whole screen. With one full-screen player it looks the same as Phase 0.
- Changed `Assets/_Project/Scripts/SplitScreenManager.cs`: adds a `PlayerHUD` to each player camera, bound to that camera's car only.
- Changed `Assets/_Project/Scripts/LapTimer.cs`: removed its whole-screen HUD. Added `IsLapRunning` and made `Format` public for the HUD. The lap logic is unchanged.
- Changed `Assets/_Project/Scripts/PowerUpHolder.cs`: removed its whole-screen HUD. The HUD reads `HasNitro` instead.
- Changed `Assets/_Project/Scripts/Editor/CarPrefabBuilder.cs`: `LapTimer` is now on the Car prefab, so every car times its own laps.

How it was verified: Claude can't run the Unity Editor or compile C# here, so this hasn't been playtested. A search confirms `PlayerHUD` is the only HUD drawing code left, so no HUD draws across the whole screen.

How to verify:

1. If `Assets/_Project/Prefabs/Car.prefab` was made before this task, run **BLUR > Rebuild Car Prefab** so it gets `LapTimer`. Then run **BLUR > Setup Prototype Scene** and save.
2. Press Play with only the keyboard. You get one full-screen HUD, the same as Phase 0.
3. Tick **Show AI Car Views** on `SpawnManager` (or connect gamepads) and press Play. Each of the 4 quadrants shows its own lap times; the AI cars' times fill in as they lap. Grab the Nitro: only your quadrant says NITRO READY.
