# Task 014 — Vehicle health, damage, wreck & respawn

Status: DONE (code committed; waiting for Unity Editor verification)
Owner: Claude

## Goal

Give every car a health pool, combat status effects (slow and spin-out), heavy-collision chip damage, wrecking at 0 HP, automatic track respawn with brief invulnerability, and a per-player health bar on the HUD.

## Context

Phase 2 introduces all 6 combat power-ups. Offensive power-ups (Shunt, Shock, Mine) need a vehicle health and status-effect layer, and Repair needs a health pool to restore.

Design reference: `docs/GAME_DESIGN.md`, Section 2 (Core Power-Up Mechanics) and Section 5 (Phase 2: vehicle damage and health mechanics).

## Acceptance criteria

- Every car spawned from `Car.prefab` has `CarHealth` (default 100 HP) and combat effects (`ApplySlow`, `ApplySpinOut`, `SetControlLocked`, `TeleportTo`) on `CarController`.
- `TakeDamage` reduces health, flashes the car red, respects active shields via `ShieldAbsorbCheck`, and ignores damage while wrecked or invulnerable.
- Reaching 0 HP wrecks the car (control locked for 2 s with red/dark pulse), then respawns it upright at the nearest track waypoint at full HP with 2 s of invulnerability.
- `Heal` restores health up to `maxHealth` and flashes green.
- Each player's split-screen quadrant displays a color-coded health bar (`HP cur/max` or `WRECKED — RESPAWNING`) and a live `KM/H` speedometer.

## How to verify

1. Run **BLUR > Rebuild Car Prefab** and **BLUR > Setup Prototype Scene**, then press Play.
2. Confirm the bottom-left health bar (`HP 100/100`) and bottom-right speedometer appear in each player's view.
3. Slam into a barrier at high speed (or hit a Mine / Shunt from Task 015) and verify HP drops and flashes red.
4. Drain HP to 0 and verify the car wrecks for 2 s, then respawns on the track facing forward with brief white invulnerability blink and full HP.

## Blocked

(none)

## What changed

Files:

- Changed `Assets/_Project/Scripts/CarController.cs`: added `ForwardSpeed`, `SpeedKmh`, `SetControlLocked`, `ApplySlow`, `ApplySpinOut`, `ClearStatusEffects`, and `TeleportTo`.
- Added `Assets/_Project/Scripts/CarHealth.cs`: vehicle integrity, collision chip damage, shield hook, wrecking, and nearest-waypoint respawn with invulnerability grace period.
- Changed `Assets/_Project/Scripts/Editor/CarPrefabBuilder.cs`: added `CarHealth` to `Car.prefab`.
- Changed `Assets/_Project/Scripts/SpawnManager.cs`: wired track waypoints and initial safe pose to `CarHealth` on spawn.
- Changed `Assets/_Project/Scripts/SplitScreenManager.cs` and `Assets/_Project/Scripts/PlayerHUD.cs`: wired `CarHealth` & `CarController` to `PlayerHUD` and drew the health bar + speedometer.
