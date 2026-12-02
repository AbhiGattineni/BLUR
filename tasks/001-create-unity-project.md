# Task 001 — Create the Unity project

Status: TODO
Owner: User (needs Unity Hub on a PC; Claude on the phone cannot create a Unity project)

## Goal

Create the Unity 6 LTS project in this repo so the prototype has a place to live.

## Context

BLUR is an arcade combat racing game, Unity 6 LTS, C#, PC first. This repo is empty. Phase 0 is a prototype: one car, one oval track, drive and steer, one Nitro power-up, one AI opponent, a lap timer. No menus, no split-screen, no online yet. Scope lock: 6 power-ups, 3 tracks, 4-6 cars.

## Steps

1. On a PC with Unity Hub installed, create a new project:
   - Unity version: 6 LTS (6000.x, latest patch)
   - Template: Universal 3D (URP) — the default 3D template is fine too
   - Location: a local clone of this repo (clone it first, then create the project inside the repo folder, or create the project and move its contents into the repo folder)
2. Open the project once in the Unity Editor so Unity generates its project files.
3. Create the scene `Assets/_Project/Scenes/Prototype.unity` and save it. It can be empty for now (default camera and light are fine).
4. Create the folders `Assets/_Project/Scripts`, `Assets/_Project/Prefabs`, `Assets/_Project/Materials`, `Assets/_Project/Audio`. (Empty folders do not commit to Git on their own; add a small `.gitkeep` file in each, or leave them until a task adds files to them.)
5. Commit everything Unity generated except what `.gitignore` already excludes (Library, Temp, Logs, and the rest). Commit message: `task 001: Unity project scaffold`.
6. Push to `main`.

## Acceptance criteria

- The repo contains a Unity 6 LTS project that opens in the Unity Editor without errors.
- `Assets/_Project/Scenes/Prototype.unity` exists.
- `.gitignore` at the repo root is respected (no `Library/` or `Temp/` files committed).

## Out of scope

No car, no track, no gameplay code. That is tasks 002-005.

## How to verify

Open the project in the Unity Editor. It loads with no errors and the Prototype scene opens.

## Blocked

(none)

## What changed

(none yet)
