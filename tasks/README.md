# Task queue — BLUR

Work top to bottom, one group at a time. A task is TODO until its acceptance criteria are met and the user has verified it in the Unity Editor.

## Groups

Tasks run in groups of 5 to 10. One Claude run takes one whole group, in order, skipping tasks already DONE.

| Group | Tasks | What it is | Status |
|---|---|---|---|
| 1 | 001-006 | Phase 0 prototype | In progress (002-005 done; waiting on the user for 001 and 006) |
| 2 | 007-013 | Phase 1: split-screen + 4 controllers | In progress (007-012 code done incl. proactive FPS optimization; 013 is the user's playtest) |
| 3 | 014-020 | Phase 2: 6 power-ups, damage, 6 cars, 3 tracks, 8-car race | In progress (014-019 code done & Roslyn compile-checked; 020 is the user's playtest) |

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
| 007 | Input System + controls mapping | Claude | DONE (code committed; waiting for the user to check it in the Unity Editor) |
| 008 | Arcade vehicle template | Claude | DONE (code committed; waiting for the user to check it in the Unity Editor) |
| 009 | 4-player split-screen rendering | Claude | DONE (code committed; waiting for the user to check it in the Unity Editor) |
| 010 | Player assignment + spawn | Claude | DONE (code committed; waiting for the user to check it in the Unity Editor) |
| 011 | Per-player HUD | Claude | DONE (code committed; waiting for the user to check it in the Unity Editor) |
| 012 | Split-screen FPS test + performance pass | Claude | DONE (proactive mesh-combining & camera pass committed; waiting for user's hardware FPS measurement) |
| 013 | Phase 1 playtest pass | User + Claude | TODO |
| 014 | Vehicle health, damage, wreck & respawn | Claude | DONE (code committed; waiting for Unity Editor verification) |
| 015 | All 6 combat power-ups (Shunt, Nitro, Shield, Shock, Repair, Mine) | Claude | DONE (code committed; waiting for Unity Editor verification) |
| 016 | 6 fictional arcade cars (`CarSpec` roster + silhouettes) | Claude | DONE (code committed; waiting for Unity Editor verification) |
| 017 | 3 distinct playable tracks (`TrackBuilder` + themed environments) | Claude | DONE (code committed; waiting for Unity Editor verification) |
| 018 | 8-car racing grid & combat-capable AI opponents | Claude | DONE (code committed; waiting for Unity Editor verification) |
| 019 | 3-lap race structure, live positions, countdown & results screen | Claude | DONE (code committed; waiting for Unity Editor verification) |
| 020 | Phase 2 combat & tracks playtest pass | User + Claude | TODO |

## Status meanings

- TODO — not started.
- DOING — being worked on now.
- DONE — implemented, committed, and verified in the Unity Editor.
- BLOCKED — cannot be completed; the reason is written in the task file.

## Notes for Claude (on phone)

- You cannot run the Unity Editor, so you cannot playtest. Write code and Editor setup scripts, and give the user exact steps to verify in the Editor.
- Task 001 is the user's job: only Unity Hub on a PC can create the project. Everything after that is yours.
