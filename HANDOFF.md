# HANDOFF

> New chat starts here. Read this file first, before anything else.

## Read this first, in every new chat

**Read `CLAUDE.md`, in this repository, before any other work.** It
holds the one command that must be run once, for each clone
(`git config core.hooksPath .githooks`), and every rule the agent
holds to, here. **Every other repository in this family holds its own
`CLAUDE.md` too — read that one, in that repository, before any work
begins there.**

## Where things stand

State on 2026-11-07, checked against the code.

| # | Part | State |
| --- | --- | --- |
| 1 | The tools | `Editor/` (a plain browser page, no Unity) edits `germio.json`; `Command.request_notify` is built and shipped; every event ends in a plain past word form (a rule of `ConventionRules.cs`) |
| 2 | The newer parts | `WorldNames` and `Sight` (built 2026-09-22, tested; `TASK-067` stays in part: the scene-load edge in Unity) and `V037` (built, tested; the two holes left are `TASK-083` and `TASK-084`) |
| 3 | The Package move | `stemic` and `flugi` take `germio` in through the Package Manager (checked on GitHub 2026-11-07); `tropika` names the package and still holds its submodule line (`TASK-005`, `TASK-064`) |
| 4 | The tests | 805 in `Tests~/CoreTests` and 106 in `Tests~/ConventionTests`, all pass. The 805 hold the 115 tests of `Tests~/ModelTests` (2026-12-23) |
| 5 | Open work | See `TASKLIST.md`. An NPC that runs through the same `Human` code as a player: `TASK-070` and `TASK-100` (`InputMapper` reads every button through `IButtonState`) are built (2026-12-12); `TASK-071` to `075` are not |

## Next move

**First (2026-12-22):** `TASK-115`, a bug of `Human.cs`: a jump next to the line of two floors is taken as a landing and stopped. The code is made with tests (2026-12-23), and is not built in Unity yet. Next: the four checks on the PC, in the order of `TASK-115`. Row 1 is with the old `Human.cs`.

See `TASKLIST.md` for the full list. The biggest open items right now are the Scene wiring checker (TASK-001) and the last step of moving germio into a Unity
Package (TASK-005: `tropika`). Done 2026-11-15: `Tests~/ModelTests` is in `CoreTests.csproj` (115 tests, all pass). Done 2026-12-12: `TASK-070` (`IButtonState`, `ComputedButtonState`). Its three names stay as Unity has them, by the master's word, and stand only in `IButtonState` (see the note in `TASKLIST.md`). Done 2026-12-12: `TASK-100`, `InputMapper` reads every button through `IButtonState`, and `UseButtonSet` points the buttons at a `ButtonSet`. It was checked in a real run of `stemic` on the PC (see the note in `TASKLIST.md`). Done 2026-12-12: `TASK-101`, the record of a play as data (read and checked, given back frame by frame, written), with no Unity. Done 2026-12-12: `TASK-102`, the parts with no Unity that run a record and find the moments of choice, the frames of the pictures and the ground ahead. Done 2026-12-12: `TASK-104`, the file of the numbers of each picture (read and checked, written), with no Unity. Done 2026-12-12: `TASK-105`, the meter of how fast a record runs against the real time. Next, on the PC: `TASK-103`, the part in the scene, with a frame fixed at `1 / Env.FPS` seconds (not at the step of `FixedUpdate`; see `TASK-102`). While a game pad is joined, `InputMapper` reads the pad and not the keys.

## Giving a change to the master (the ask file)

This place cannot push to GitHub. A change goes to the master as an
ask file, and Webio pushes it from the PC of the master.

1. Make the change in a copy here, and run the checks of this
   repository.
2. Give the master one commit message, with its length, and wait for
   an OK.
3. Make the ask with `webio make-push <folder> "<message>" --out
   <folder>` (the program is in `app/src/CLI` of opinio). It runs the
   hooks, and makes `webio-ask-<id>.zip` only if they pass.
4. Give the file in the chat. The master clicks it in Webio, reads
   each file on the GO screen, and says Yes. Webio pushes, and the
   answer comes back in the same chat:
   `pushed <commit id> into refs/heads/master`.
5. When this place cannot get the newest head from GitHub, give that
   id with `--parent <commit id>`, and keep a copy with the same files
   as that commit.
6. For a change to more than one repository at once, make one group
   ask with
   `webio make-group "<message>" --out <folder> <folder> <folder> ...`.
   The master says Yes one time, and the answer is a list, one for each
   repository.

The rules of the ask file are in `docs/webio_bridge.md` of opinio.
