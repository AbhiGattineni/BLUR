# Task 019 — 3-lap race structure, live positions, countdown & results screen

Status: DONE (code committed; waiting for Unity Editor verification)
Owner: Claude

## Goal

Turn the sandbox track into a complete 3-lap arcade combat race with a 3-2-1-GO! start countdown, real-time 1st–8th positions, wrong-way detection, finish standings overlay, Restart Race, and Next Track cycling.

## Context

Design doc Section 7 ("Race structure"): 3 laps per race, 8-car grid, clear win condition and results flow across all 3 tracks.

## Acceptance criteria

- `LapTimer` tracks `CompletedLaps`, continuous `ProgressScore`, `TotalRaceTime`, `IsWrongWay`, updates `CarHealth` safe respawn pose at every checkpoint, and fires `OnLapCompleted`.
- `RaceManager` locks all 8 cars during a 3-second `3 / 2 / 1 / GO!` countdown, computes live positions `1..8` every frame, records finish order & finish times after 3 laps, and shows a centered **RACE COMPLETE** standings table once all human players finish.
- Results screen supports **Restart Race (`R`)** and **Next Track (`N`)** cycling across the 3 tracks in Build Settings.
- `PlayerHUD` renders live `1st / 8   LAP 1/3`, lap/last/best times, `WRONG WAY!` warning, and per-player `FINISHED — <RANK>` overlay inside each split-screen quadrant.
- `TrackBuilder` automatically adds and wires `RaceManager` to every generated track scene.

## How to verify

1. Run **BLUR > Build All 3 Track Scenes** (or **BLUR > Setup Prototype Scene**), save, and press Play.
2. Confirm cars stay locked during `3`, `2`, `1` and launch on `GO!`.
3. Overtake AI cars and confirm live position updates (`8th / 8` -> `1st / 8`) and lap counter advances (`LAP 1/3` -> `LAP 3/3`).
4. Turn around and drive backwards for 1 second to verify the `WRONG WAY!` warning appears.
5. Complete 3 laps to verify the **RACE COMPLETE** table, then click **Restart Race (R)** and **Next Track (N)**.

## Blocked

(none)

## What changed

Files:

- Changed `Assets/_Project/Scripts/LapTimer.cs`: added `CompletedLaps`, `ProgressScore`, `TotalRaceTime`, `IsWrongWay`, checkpoint safe-pose updates, and `OnLapCompleted`.
- Added `Assets/_Project/Scripts/RaceManager.cs`: 3-lap race loop, countdown banner, live rankings, results screen, Restart Race, and Next Track cycling.
- Changed `Assets/_Project/Scripts/PlayerHUD.cs` and `Assets/_Project/Scripts/SplitScreenManager.cs`: added live position/lap header, wrong-way alert, individual finish banner, and `RaceManager` wiring.
- Changed `Assets/_Project/Scripts/Editor/TrackBuilder.cs`: creates and wires `RaceManager` on every track build.
