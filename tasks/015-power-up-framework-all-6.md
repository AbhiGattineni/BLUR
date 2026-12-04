# Task 015 — All 6 combat power-ups (Shunt, Nitro, Shield, Shock, Repair, Mine)

Status: DONE (code committed; waiting for Unity Editor verification)
Owner: Claude

## Goal

Implement the complete locked MVP set of 6 combat power-ups — Shunt, Nitro, Shield, Shock, Repair, and Mine — with generalized pickup pads, distinct visuals, and HUD feedback.

## Context

Phase 0 built Nitro only. Phase 2 requires all 6 core power-ups from `docs/GAME_DESIGN.md` Section 2 & Section 7 (scope lock: 6 power-ups, nothing more).

## Acceptance criteria

- `PowerUpType` defines all 6 MVP power-ups (`Nitro`, `Shunt`, `Shield`, `Shock`, `Repair`, `Mine`) with distinct names and colors.
- `PowerUpHolder` holds one power-up at a time and fires each with its design-doc behavior:
  - **Nitro**: speed boost + FOV kick + cyan flash.
  - **Shunt**: homing energy projectile (`ShuntProjectile`) targeting the nearest racer ahead; deals damage and spins them out.
  - **Shield**: temporary translucent barrier around the car absorbing incoming damage and spin-out/slow hits.
  - **Shock**: radial electric pulse (`ShockWaveEffect`) around the car that damages and temporarily slows nearby racers.
  - **Repair**: restores vehicle health and flashes green.
  - **Mine**: drops a proximity explosive (`MineHazard`) behind the car that arms after a brief delay and explodes on contact, damaging and spinning out the hit racer.
- `PowerUpPickup` pads spawn all 6 power-ups on the track, auto-colored per type, and respawn after 5 s.
- `PlayerHUD` displays the held power-up name in its color (`<NAME> READY`), plus active `SHIELD ACTIVE` and `SHOCKED!` indicators.

## How to verify

1. Run **BLUR > Setup Prototype Scene**, save, and press Play.
2. Drive through each of the 6 color-coded pads across the front and back straights and fire each with Space / A button:
   - **Cyan (Nitro)**: instant speed surge + FOV kick.
   - **Red-orange (Shunt)**: fires a homing red bolt toward a car ahead and spins it out.
   - **Blue (Shield)**: surrounds car in a translucent blue bubble and blocks incoming damage.
   - **Yellow (Shock)**: emits an expanding yellow ring around your car, slowing nearby rivals.
   - **Green (Repair)**: restores HP bar and flashes car green.
   - **Purple (Mine)**: drops a pulsing purple mine behind you; a trailing car hitting it spins out.

## Blocked

(none)

## What changed

Files:

- Added `Assets/_Project/Scripts/PowerUpType.cs`: enum, display names, signature colors, and URP/Built-in-safe runtime material helper.
- Added `Assets/_Project/Scripts/ShuntProjectile.cs`: homing projectile with raycast anti-tunneling and proximity hit detection.
- Added `Assets/_Project/Scripts/MineHazard.cs`: proximity trap with arming delay, pulsing visual, damage + spin-out on trigger.
- Added `Assets/_Project/Scripts/ShockWaveEffect.cs`: expanding radial pulse visual.
- Added `Assets/_Project/Scripts/PowerUpPickup.cs`: generalized pickup pad for all 6 power-ups (fixed or random).
- Changed `Assets/_Project/Scripts/PowerUpHolder.cs`: generalized to hold & fire all 6 power-ups, wired `CarHealth.ShieldAbsorbCheck`, added AI power-up support (`allowAIUse`).
- Changed `Assets/_Project/Scripts/PlayerHUD.cs`: displays all 6 held power-ups and active Shield/Shock statuses.
- Changed `Assets/_Project/Scripts/Editor/SetupPrototypeScene.cs`: places two rows of 3 power-up pads covering all 6 power-ups.
