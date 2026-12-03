# Task 010 — Player assignment + spawn

Status: DONE (code committed; waiting for the user to check it in the Unity Editor)
Owner: Claude

## Goal

Four cars on the starting grid, each bound to one player slot. Human players drive their own cars; slots without a controller are filled by the AI.

## Context

BLUR is an arcade combat racing game, Unity 6 LTS, C#, PC first. Phase 1 adds 4-player local split-screen. The design doc suggests 4 players plus 4 AI bots for an 8-car grid later; Phase 1 is 4 cars total. Player 1 is the keyboard (fallback); gamepads take the other slots in the order they connect. Builds on Phase 0 and assumes tasks 002-005 and 007-009 were verified in the Editor.

Design reference: `docs/GAME_DESIGN.md`, Section 5 Phase 1 and Section 7 Race structure.

## Scope

- A spawn manager (for example `Assets/_Project/Scripts/SpawnManager.cs`) that places 4 cars from the task 008 prefab on the starting grid, in order, facing along the track.
- Player assignment: slot 1 keyboard, slots 2-4 gamepads in connection order. Each car listens only to its own slot's input (from task 007).
- Slots with no controller are driven by the AI from task 005 (`AIOpponent.cs`), so a single player can still race 3 AI cars.
- The split-screen manager (task 009) gets one car per camera from this assignment.

## Out of scope

8-car grid, new tracks, new power-ups, per-player HUD (task 011), performance (task 012), online.

## Acceptance criteria

- Four cars spawn on the grid, in order, facing the right way.
- Keyboard drives slot 1 only. A connected gamepad drives its own slot only.
- Slots without a controller drive themselves with the AI and complete laps.
- Each split-screen camera follows the car of its slot.

## How to verify (user, in the Unity Editor)

1. Open the Prototype scene, press Play with only the keyboard.
2. Drive slot 1 and watch the other 3 cars race on their own.
3. If a gamepad is available, connect it and check it drives its own slot.

## Blocked

(none)

## What changed

Files:

- Added `Assets/_Project/Scripts/SpawnManager.cs`. On Play it spawns 4 cars from `Car.prefab` onto the grid in slot order (`Car_P1` to `Car_P4`), facing along the track. Colors: P1 orange, P2 blue, P3 green, P4 magenta.
  - Slot 1 is the keyboard. Slots 2 to 4 are the 1st to 3rd gamepad, in the order they were connected. Each car's `CarInput` is limited to its own device.
  - A slot with no controller gets `AIOpponent` (the name ends in `_AI`) and drives itself.
  - Human cars get a split-screen view each: keyboard only means one full-screen view.
  - Testing option **Show AI Car Views**: tick it to give AI cars a quadrant too, so you can see the 4-way split with only a keyboard. Off by default.
  - Gamepads must be connected before pressing Play; slots are assigned once, at the start.
- Changed `Assets/_Project/Scripts/AIOpponent.cs`: added `laneOffset`. Each AI car follows the waypoints shifted sideways to its grid lane (inner -3.5 m, outer +3.5 m), so the 3 AI cars don't all converge on the centerline and crash into each other.
- Changed `Assets/_Project/Scripts/Editor/SetupPrototypeScene.cs`:
  - Builds `PrototypeTrack/StartGrid` with `Slot_P1` to `Slot_P4` in two rows (6 m and 14 m behind the line; odd slots on the inner lane, even slots on the outer lane).
  - Builds a `SpawnManager` wired to the prefab, grid, waypoints and `SplitScreen`.
  - No longer puts `PlayerCar` or `AICar` in the scene, and removes them if an earlier run left them there.
- Changed `Assets/_Project/Scripts/Editor/CarPrefabBuilder.cs`: removed the now-unused edit-time `SpawnCar`.

How it was verified: Claude can't run the Unity Editor or compile C# here, so this hasn't been playtested. Slot assignment and grid maths were checked by hand.

How to verify:

1. Run **BLUR > Setup Prototype Scene**, then save.
2. Press Play with only the keyboard. Four cars should be on the grid. You drive the orange `Car_P1` in a full-screen view, and the blue, green and magenta cars (`_AI`) race on their own and complete laps.
3. With a gamepad connected before Play: `Car_P2` (blue) has no `_AI` tag. The gamepad drives only the blue car, the keyboard drives only the orange one, and the screen splits.
4. Optional: tick **Show AI Car Views** on `SpawnManager` to see 4 quadrants with only a keyboard.
