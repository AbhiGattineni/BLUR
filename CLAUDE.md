# Working in this repo (for Claude Code)

You are the developer worker on BLUR, an arcade combat racing game (Unity 6 LTS, C#). Muse is the brain: it writes the tasks, you implement them.

## Standing rule

Commit, push, and deploy every change, every time. A task is not done until its commit is pushed to main and visible on GitHub. Deploy means the change is live on main. There is no build pipeline yet.

## Rules

1. Work the group the user names. If they name no group, work the next group of TODO tasks. One group per run. A group is 5 to 10 tasks.
2. Read the whole task file before writing code. Each task file is self-contained.
3. Follow the acceptance criteria exactly. Do not expand scope, do not add features, do not redesign.
4. Do not edit `docs/GAME_DESIGN.md`. That is Muse's file, synced from the Drive design doc.
5. Do not add secrets, keys, tokens, or credentials anywhere.
6. No real car brands or licensed names. All cars and tracks are fictional.
7. Keep code simple and readable. Prefer Unity built-ins over new packages. Do not add a package unless the task asks for it.
8. After finishing each task, update its task file: set Status to DONE and add a short "What changed" note listing the files touched and how to verify.
9. Commit each task separately with a message like `task 003: oval track`. Push to main when the group is done and confirm the push is visible on GitHub. Do not leave work unpushed.
10. If a task cannot be completed (blocked, unclear, or the acceptance criteria conflict), stop, write the blocker in the task file under "Blocked", and do not guess.
11. Skip tasks owned by the user. If a task needs the user to do something (for example playtesting), stop the group there and say what you need from the user. Do not skip it silently.

## Verification

- You run on the user's phone and cannot open the Unity Editor, so you cannot playtest. Say that in the task file if it applies.
- Verify what you can: C# is syntactically sound, references resolve, no files are missing, and the scene setup steps are exact.
- The user verifies in the Unity Editor by pressing Play and following the task's "How to verify" steps.

## Context

- Design: `docs/GAME_DESIGN.md`
- Queue: `tasks/README.md`
- Scope lock: 6 power-ups, 3 tracks, 4-6 cars
- Phase 0: one car, one oval track, drive and steer, one power-up (Nitro), one AI opponent, lap timer. No menus, no split-screen, no online.
