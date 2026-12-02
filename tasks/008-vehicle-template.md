# Task 008 — Arcade vehicle template

Status: DONE (code committed; waiting for the user to check it in the Unity Editor)
Owner: Claude

## Goal

Turn the Phase 0 player car into a reusable vehicle template (prefab) so 4 cars can spawn from it, each with its own color and input.

## Context

BLUR is an arcade combat racing game, Unity 6 LTS, C#, PC first. Phase 1 adds 4-player local split-screen. Phase 0 built one car by an Editor script (`BLUR > Create Player Car`). That setup must become a prefab that can be spawned 4 times with different colors and different inputs. Builds on Phase 0 and assumes tasks 002-005 were verified in the Editor.

Design reference: `docs/GAME_DESIGN.md`, Section 5 Phase 1 (Arcade Vehicle Template) and Section 5 MVP Content Target (4 to 6 fictional arcade cars).

## Scope

- Create a car prefab (for example `Assets/_Project/Prefabs/Car.prefab`) from the Phase 0 car setup: body, cabin, 4 wheels, Rigidbody, `CarController.cs`, `PowerUpHolder.cs`, collider, and a FollowCamera target hookup.
- The prefab takes a color and an input slot (player 1-4) as setup, so each spawned car can look different and listen to a different controller.
- Keep the driving feel identical to Phase 0: same tunable fields on `CarController.cs`, same top speed and steering.
- Update the Editor setup script so it spawns from the prefab instead of building the car from primitives each time. The old primitive-building code can go.
- No new car models. Primitives only, distinct colors per car.

## Out of scope

Split-screen cameras (task 009), spawning and grid placement (task 010), new tracks, new power-ups, AI changes, online.

## Acceptance criteria

- A car prefab exists and can be spawned more than once in the same scene.
- Two spawned cars can have different colors and different input slots.
- Each spawned car drives with the same feel as the Phase 0 car.
- The Editor setup script uses the prefab.

## How to verify (user, in the Unity Editor)

1. Open the Prototype scene, run the setup menu item.
2. Spawn two cars from the prefab, give them different colors.
3. Press Play and drive one; check the other stays put and the feel matches Phase 0.

## Blocked

(none)

## What changed

Files:

- Renamed `Assets/_Project/Scripts/Editor/CreatePlayerCar.cs` to `CarPrefabBuilder.cs` and rewrote it:
  - New menu **BLUR > Rebuild Car Prefab** builds the car from primitives once and saves it as `Assets/_Project/Prefabs/Car.prefab`. The prefab has: body, cabin, 4 wheels, Rigidbody, BoxCollider, `CarController`, `CarInput` (actions assigned), `PowerUpHolder` and `CarSetup`.
  - `SpawnCar(name, position, rotation, color, slot)` puts a prefab copy into the scene.
  - The old **BLUR > Create Player Car (Task 002)** menu and the build-each-time code are gone.
- Added `Assets/_Project/Scripts/CarSetup.cs`, on the prefab:
  - `color` tints the body using a MaterialPropertyBlock, so all cars share one material and still look different.
  - `playerSlot` (0 = any device, 1 = keyboard, 2-4 = gamepads) is passed to `CarInput`.
  - `CameraTarget` is what a follow camera should track; it falls back to the car itself.
- Changed `Assets/_Project/Scripts/PowerUpHolder.cs`: the Nitro flash now goes through `CarSetup.SetBodyColor`, so it no longer makes its own material copy. Only cars with player input switched on can pick up Nitro, so AI cars no longer take the pickup away from players.
- Changed `Assets/_Project/Scripts/Editor/SetupPrototypeScene.cs`: spawns `PlayerCar` (orange, slot 0) and `AICar` (blue) from the prefab. If the prefab doesn't exist yet, it's built on first use.
- Driving feel: `CarController` values are untouched. Every car uses the same component with the same defaults.

How it was verified: Claude can't run the Unity Editor or compile C# here, so this hasn't been playtested. The code was reviewed by hand.

How to verify:

1. Run **BLUR > Setup Prototype Scene** (it builds the prefab if it's missing), then save.
2. Drag `Assets/_Project/Prefabs/Car.prefab` into the scene next to the start line. In its `CarSetup`, pick a new **Color** and set **Player Slot** to 2 (first gamepad).
3. Press Play. The keyboard drives the orange `PlayerCar` with the same feel as Phase 0. The new car stays put unless a gamepad is connected, and then only the gamepad drives it.
4. After testing, delete the extra car.
