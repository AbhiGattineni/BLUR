# Task queue — BLUR Phase 0

Work top to bottom. One task at a time. A task is TODO until its acceptance criteria are met and the user has verified it in the Unity Editor.

## How a task is done

Standing rule: commit, push, and deploy every change, every time. A task is not done until it is pushed to main and visible on GitHub.

1. Read the whole task file. It is self-contained.
2. Implement it.
3. Set the task file Status to DONE and fill in "What changed".
4. Commit everything with a message like `task 002: car controller`, push to main, and confirm the push is visible on GitHub.
5. Muse checks the repo and queues the next task.

## Queue

| # | Task | Owner | Status |
|---|------|-------|--------|
| 001 | Create the Unity project | User (needs Unity Hub on PC) | TODO |
| 002 | Car controller (drive and steer) | Claude | DONE (code committed; waiting for the user to check it in the Unity Editor) |
| 003 | Oval track (built by an Editor setup script) | Claude | TODO |
| 004 | Nitro power-up | Claude | TODO |
| 005 | AI opponent and lap timer | Claude | TODO |
| 006 | Prototype playtest pass | User + Claude | TODO |

## Status meanings

- TODO — not started.
- DOING — being worked on now.
- DONE — implemented, committed, and verified in the Unity Editor.
- BLOCKED — cannot be completed; the reason is written in the task file.

## Notes for Claude (on phone)

- You cannot run the Unity Editor, so you cannot playtest. Write code and Editor setup scripts, and give the user exact steps to verify in the Editor.
- Task 001 is the user's job: only Unity Hub on a PC can create the project. Everything after that is yours.
