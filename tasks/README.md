# Task queue — BLUR

Work top to bottom, one group at a time. A task is TODO until its acceptance criteria are met and the user has verified it in the Unity Editor.

## Groups

Tasks run in groups of 5 to 10. One Claude run takes one whole group, in order, skipping tasks already DONE.

| Group | Tasks | What it is | Status |
|---|---|---|---|
| 1 | 001-006 | Phase 0 prototype | In progress (002-005 done; waiting on the user for 001 and 006) |
| 2 | 007-013 | Phase 1: split-screen + 4 controllers | In progress (running early at the user's direction, before group 1 is verified; rework risk accepted) |

## How a group is done

Standing rule: commit, push, and deploy every change, every time. A group is not done until it is pushed to main and visible on GitHub.

1. Read each task file in the group, in order. Each file is self-contained.
2. Implement one task at a time.
3. After each task, set its file Status to DONE and fill in "What changed".
4. Commit each task separately with a message like `task 003: oval track`.
5. When the group is done, push to main and confirm the push is visible on GitHub.
6. Muse checks the repo and queues the next group.

## Queue

| # | Task | Owner | Status |
|---|---|---|---|
| 001 | Create the Unity project | User (needs Unity Hub on PC) | TODO |
| 002 | Car controller (drive and steer) | Claude | DONE (code committed; waiting for the user to check it in the Unity Editor) |
| 003 | Oval track (built by an Editor setup script) | Claude | DONE (code committed; waiting for the user to check it in the Unity Editor) |
| 004 | Nitro power-up | Claude | DONE (code committed; waiting for the user to check it in the Unity Editor) |
| 005 | AI opponent and lap timer | Claude | DONE (code committed; waiting for the user to check it in the Unity Editor) |
| 006 | Prototype playtest pass | User + Claude | TODO |
| 007 | Input System + controls mapping | Claude | TODO |
| 008 | Arcade vehicle template | Claude | TODO |
| 009 | 4-player split-screen rendering | Claude | TODO |
| 010 | Player assignment + spawn | Claude | TODO |
| 011 | Per-player HUD | Claude | TODO |
| 012 | Split-screen FPS test + performance pass | Claude | TODO |
| 013 | Phase 1 playtest pass | User + Claude | TODO |

## Status meanings

- TODO — not started.
- DOING — being worked on now.
- DONE — implemented, committed, and verified in the Unity Editor.
- BLOCKED — cannot be completed; the reason is written in the task file.

## Notes for Claude (on phone)

- You cannot run the Unity Editor, so you cannot playtest. Write code and Editor setup scripts, and give the user exact steps to verify in the Editor.
- Task 001 is the user's job: only Unity Hub on a PC can create the project. Everything after that is yours.
