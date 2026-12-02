# BLUR (working title)

Arcade combat racing game, inspired by the Xbox classic Blur. Solo developer plus AI-assisted development.

> Working title only. Blur is an Activision trademark, so the shipped game needs an original name.

## Where things live

- `docs/GAME_DESIGN.md` — the design doc, mirrored from Google Drive. The Drive doc is the source of truth; Muse keeps this copy in sync. Do not edit it by hand.
- `tasks/` — the work queue. One file per task, with status, goal, acceptance criteria, and definition of done. Work the top TODO task first.
- `CLAUDE.md` — instructions for Claude Code working in this repo.

## How work happens

1. Muse (the brain) writes the next task into `tasks/`.
2. The user triggers Claude (on phone) to complete the top TODO task.
3. Claude implements it, commits, and marks the task DONE in its file.
4. Muse checks the repo, verifies the status, and queues the next task.
5. The user playtests in the Unity Editor. AI cannot judge whether the game is fun.

## Engine

Unity 6 LTS, C#. Locked Dec 2, 2026.

## Scope lock

6 power-ups, 3 tracks, 4-6 cars. Nothing new until those are fun.

## Status

Phase 0 — prototype. See `tasks/README.md`.
