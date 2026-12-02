# Task 007 — Input System + controls mapping

Status: DONE (code committed; waiting for the user to check it in the Unity Editor)
Owner: Claude

## Goal

Replace the Phase 0 keyboard-only legacy input with Unity's Input System, mapped for gamepads (primary) and keyboard (fallback), ready for 4 players.

## Context

BLUR is an arcade combat racing game, Unity 6 LTS, C#, PC first. Phase 1 adds 4-player local split-screen. The design doc says gamepads are primary for couch play and keyboard is the fallback for testing, one button fires the held power-up, one button brakes and reverses, and the mapping must be set before building input. Phase 0 (task 002) used the legacy Input Manager (`Vertical`/`Horizontal`); that must be rewired, not left alongside. Builds on Phase 0 and assumes tasks 002-005 were verified in the Editor.

Design reference: `docs/GAME_DESIGN.md`, Section 5 Phase 1 and Section 7 Controls.

## Scope

- Install the Unity Input System package (via `Packages/manifest.json`, no other new packages).
- Create an input actions asset (for example `Assets/_Project/Input/PlayerInputActions.inputactions`) with one action map for driving: Accelerate, Steer, BrakeReverse, FirePowerUp.
- Bindings: gamepad (left stick or d-pad to steer, right trigger to accelerate, left trigger or one button to brake/reverse, one button to fire) and keyboard (WASD or arrows to drive, Space to fire). Write the exact mapping in this file under "Controls mapping" when done.
- Rewire `CarController.cs` (and `PowerUpHolder.cs`) to read from the new input actions instead of the legacy Input Manager. The car must still drive exactly as in Phase 0 when using the keyboard.
- Set Active Input Handling to Both in Project Settings so the change does not break the Editor, and note the setting in this file.

## Out of scope

Split-screen cameras (task 009), spawning 4 cars (task 010), per-player HUD (task 011), new power-ups, online.

## Acceptance criteria

- The Input System package is installed and the actions asset exists.
- Keyboard drives the car exactly as before (WASD/arrows, Space fires Nitro).
- A connected gamepad drives the car: stick steers, trigger accelerates, brake/reverse and fire buttons work.
- The controls mapping is written in this file.
- No legacy Input Manager reads remain in the driving code.

## How to verify (user, in the Unity Editor)

1. Open the Prototype scene, press Play.
2. Drive with the keyboard, then with a gamepad if one is connected.
3. Check every binding in the mapping, including brake/reverse and Space/button fire.

## Blocked

(none)

## Controls mapping

Action map `Driving` in `Assets/_Project/Input/PlayerInputActions.inputactions`:

| Action | Keyboard | Gamepad |
|---|---|---|
| Accelerate | W, Up arrow | Right trigger |
| BrakeReverse (hold to brake, keep holding to reverse) | S, Down arrow | Left trigger |
| Steer | A / D, Left / Right arrows | Left stick (X axis), D-pad left / right |
| FirePowerUp | Space | South button (A on Xbox, Cross on PlayStation) |

Player slots (the `CarInput` Player Slot field):

- 0 = any device: keyboard and every gamepad. This is for single-player testing and is what the setup script uses for now.
- 1 = keyboard only.
- 2, 3, 4 = the 1st, 2nd and 3rd connected gamepad.

Each car gets its own copy of the actions, limited to its slot's device, so players never share input.

**Active Input Handling: set to Both** (Edit > Project Settings > Player > Other Settings > Active Input Handling). The project doesn't exist in the repo yet (task 001), so Claude couldn't save this setting; the user sets it once.

## What changed

Files:

- Added `Assets/_Project/Input/PlayerInputActions.inputactions`: one action map, `Driving`, with the bindings above, plus Keyboard and Gamepad control schemes.
- Added `Assets/_Project/Scripts/CarInput.cs`:
  - Reads the actions and passes throttle (Accelerate minus BrakeReverse) and steer to `CarController.SetInput`.
  - Keyboard input ramps at 3 per second with snap, which is what the old Input Manager did, so keyboard driving feels the same as Phase 0. Gamepad input is passed through as-is.
  - Each car limits its actions copy to its player slot's device.
- Changed `Assets/_Project/Scripts/CarController.cs`: removed all legacy `Input.GetAxis` reads and the `useExternalInput` flag. Input now only arrives through `SetInput`. Driving values are unchanged.
- Changed `Assets/_Project/Scripts/PowerUpHolder.cs`: fire now uses the `FirePowerUp` action through `CarInput` instead of `Input.GetKeyDown(Space)`. The `fireKey` field is gone.
- Changed `Assets/_Project/Scripts/AIOpponent.cs`: switches off `CarInput` on its car, if present, instead of setting the old flag.
- Changed `Assets/_Project/Scripts/Editor/SetupPrototypeScene.cs`: adds `CarInput` (slot 0, actions asset assigned) to `PlayerCar`.
- A search of `Assets/` finds no legacy `Input.` reads left.

Not done by Claude: installing the package. Task 001 hasn't created the project yet, so there's no `Packages/manifest.json` to edit. Unity 6's URP 3D template already includes `com.unity.inputsystem`. If it's missing, install **Input System** from Window > Package Manager > Unity Registry. No other packages are needed.

How it was verified: Claude can't run the Unity Editor or compile C# here, so this hasn't been playtested. The actions file was generated as valid JSON in the Input System format, and the code was reviewed by hand against the Input System 1.x API.

How to verify:

1. Check the Input System package is installed (Window > Package Manager) and Active Input Handling is set to Both.
2. Run **BLUR > Setup Prototype Scene**, save, and press Play.
3. Keyboard: drive with WASD and the arrow keys, and fire Nitro with Space. It should feel like Phase 0.
4. Gamepad: right trigger accelerates, left trigger brakes and then reverses, the left stick or D-pad steers, and A / Cross fires.
