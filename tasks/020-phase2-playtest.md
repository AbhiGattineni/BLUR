# Task 020 — Phase 2 combat & tracks playtest pass

Status: TODO
Owner: User + Claude

## Goal

Playtest the complete Phase 2 local combat racing loop across all 3 tracks, all 6 power-ups, 6 fictional cars, and 8-car grids, then record balance/feel tuning notes before Phase 3 (online multiplayer).

## Context

Phase 2 (Tasks 014–019) implemented vehicle health & damage, all 6 MVP power-ups (Shunt, Nitro, Shield, Shock, Repair, Mine), 6 fictional `CarSpec` vehicles, 3 distinct themed tracks (Sunbelt Oval, Harbor Circuit, Neon Canyon), an 8-car grid with combat-capable AI, and a 3-lap `RaceManager` with countdown, live positions, and results screen.

Design reference: `docs/GAME_DESIGN.md`, Section 5 (MVP Scope & Phase 2) and Section 7 (Playtesting & Scope lock).

## Scope

- Run **BLUR > Build All 3 Track Scenes** in the Unity Editor.
- Play a full 3-lap race on each track (**Sunbelt Oval**, **Harbor Circuit**, **Neon Canyon**) with 8 cars (and test 4-view split-screen via `Show AI Car Views` or gamepads).
- Test every power-up (Nitro, Shunt, Shield, Shock, Repair, Mine), wrecking + respawn, and the post-race **Restart Race (R)** / **Next Track (N)** flow.
- Record specific feel/balance notes under "Playtest notes" (e.g., Shunt homing too tight/loose, Mine spin-out too long, AI too slow/fast on Harbor Circuit).

## Out of scope

Online multiplayer / Photon Fusion / PlayFab (Phase 3), audio/music polish, menus beyond the results overlay.

## Acceptance criteria

- All 3 tracks completed in a 3-lap race in the Unity Editor.
- All 6 power-ups verified working (pickup, HUD indicator, fire effect, combat impact).
- Playtest notes and tuning fix list recorded in this file before moving to Phase 3.

## How to verify

1. Open the project in Unity 6 LTS.
2. Run **BLUR > Build All 3 Track Scenes** (rebuilds `Car.prefab`, all 6 `CarSpec` assets, and all 3 track `.unity` scenes in Build Settings).
3. Open `Assets/_Project/Scenes/Track_SunbeltOval.unity`, press Play, race 3 laps, then press **Next Track (N)** to cycle through `Track_HarborCircuit` and `Track_NeonCanyon`.
4. Write findings below.

## Blocked

(none)

## Playtest notes

(none yet)

## Fix list

(none yet)

## What changed

(none yet)
