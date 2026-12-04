# Task 016 — 6 fictional arcade cars (`CarSpec` roster + body silhouettes)

Status: DONE (code committed; waiting for Unity Editor verification)
Owner: Claude

## Goal

Create a roster of 6 distinct fictional arcade vehicles (no real brands) with differing top speed, acceleration, grip, steering, durability, colors, and primitive body silhouettes — all sharing one `Car.prefab`.

## Context

Design doc scope lock (`docs/GAME_DESIGN.md` Sections 5 & 7): 4 to 6 fictional arcade cars. `CLAUDE.md` Rule 6: no real car brands or licensed names.

## Acceptance criteria

- `CarSpec` ScriptableObject defines name, class, color, driving stats, `maxHealth`, and silhouette proportions (`bodyScale`, `cabinScale`, `hasSpoiler`).
- Editor menu **BLUR > Rebuild Car Specs** generates 6 fictional `.asset` files in `Assets/_Project/Cars/`:
  1. **Apex Viper** (Balanced — 30 m/s, 100 HP)
  2. **Volt Surge** (Speedster — 34 m/s, 80 HP)
  3. **Ironclad Titan** (Heavy Bruiser — 27.5 m/s, 140 HP)
  4. **Drift Kitsune** (Agile Drifter — 29 m/s, high steering/grip, 90 HP)
  5. **Nova Phantom** (Quick Launch — 31 m/s, high accel, 95 HP)
  6. **Sandstorm Raider** (Off-Road Brawler — 28.5 m/s, loose drift, 120 HP)
- `CarSetup.ApplySpec` applies stats to `CarController` & `CarHealth` and updates the car's body/cabin/spoiler visuals.
- `SpawnManager` cycles through `carSpecs` across spawned racers so each car on the grid looks and drives differently.

## How to verify

1. Run **BLUR > Rebuild Car Prefab**, **BLUR > Rebuild Car Specs**, and **BLUR > Setup Prototype Scene**.
2. Inspect `Assets/_Project/Cars/` to see all 6 fictional `CarSpec` assets.
3. Press Play and confirm spawned cars display distinct colors, body proportions/spoilers, and health totals.

## Blocked

(none)

## What changed

Files:

- Added `Assets/_Project/Scripts/CarSpec.cs`: ScriptableObject for vehicle identity, handling, health, and primitive silhouette.
- Changed `Assets/_Project/Scripts/CarSetup.cs`: added `spec`, `bodyTransform`, `cabinTransform`, `spoilerVisual`, `DisplayName`, and `ApplySpec(...)`.
- Changed `Assets/_Project/Scripts/Editor/CarPrefabBuilder.cs`: added `Spoiler` child to `Car.prefab` and added **BLUR > Rebuild Car Specs** generating all 6 fictional `CarSpec` assets.
- Changed `Assets/_Project/Scripts/SpawnManager.cs` and `Assets/_Project/Scripts/Editor/SetupPrototypeScene.cs`: wired `carSpecs` so spawned racers use the 6-car roster.
