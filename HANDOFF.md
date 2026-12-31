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

State on 2026-12-31, checked against the code.

| # | Part | State |
| --- | --- | --- |
| 1 | The tools | `Editor/` (a plain browser page, no Unity) edits `germio.json`, and keeps what it does not know (`TASK-114`); `Command.request_notify` is built and shipped |
| 2 | The world and the eye | `WorldNames` and `Sight` are built and tested. The part that fills `WorldNames` at scene load is not (`TASK-067`). `V037` is built; its two holes are `TASK-083` and `TASK-084` |
| 3 | The Package move | `stemic` and `flugi` take `germio` in through the Package Manager; `tropika` names the package and still holds its submodule line (`TASK-005`, `TASK-097`) |
| 4 | An NPC in the body of a player | Built: `InputMapper` reads every button through `IButtonState`, and `UseButtonSet` points the buttons at a `ButtonSet` (`TASK-070`, `TASK-100`). The NPC of `modio` runs this way in `stemic`. Not built: `TASK-071` to `TASK-075` |
| 5 | The play of the master as data | Built: the record, its numbers, the meter, the trace, and the play back of a trace (`TASK-101`, `102`, `104`, `105`, `110`, `111`). Not built: the part in the scene (`TASK-103`) |
| 6 | The tests | 1,153 in `Tests~/CoreTests` (with the 115 of `Tests~/ModelTests`), 106 in `Tests~/ConventionTests`: all pass (2026-12-31). 208 in `Editor`: all pass (2026-12-31) |

## Next move

**First:** `TASK-115`, a bug of `Human.cs`: a jump next to the line of two floors was taken as a landing and stopped. The code is made with tests (`bfc026a`, 2026-12-23), and Unity made it with no error on 2026-12-24, in `tropika`. Next: the four checks on the PC, in the order of `TASK-115`. Row 1 is with the old `Human.cs`.

**In thought, and not a task:** the climb goes into Germio, with a value of each block that says if a hand holds on it. Read `docs/climb_draft.md`. Its section 5 has what the master has to settle, and row 1 of it is the next question.

**The rules in JSON (2026-12-31):** `TASK-124` to `TASK-131` are made with tests, and `tropika` goes by them. `keep`, the rules of a node above and `KeepNow` were played on a phone with `tropika`, and all was good. `TASK-129` and `TASK-130` came after that. `stemic` goes by the rules and by `next` too, and plays itself in Unity with no fault. `sn2` and `flugi` go by the rules now, and play themselves in Unity with no fault. With that the words of single games are gone from Germio (`TASK-131`): a game says that a level has ended with `FireLevelEnded`. No game uses `GoneSignal` yet. What is left in the code of `tropika` is what a blow of an enemy does.

**Then**, each on its own GO of the master:

1. `TASK-113`: the memory made while a game runs. The code of five places is made (2026-12-25), and the check on the PC is open
2. `TASK-111`, `TASK-112` and `TASK-117`: the code is made, and the check on the PC is open
3. `TASK-103`: the part in the scene that records a play
4. `TASK-001`: the check of the scene set-up
5. `TASK-005`: `tropika` off its submodule

While a game pad is joined, `InputMapper` reads the pad and not the keys. The frame of a record is fixed at `1 / Env.FPS` seconds, and not at the step of `FixedUpdate` (`TASK-102`). See `TASKLIST.md` for the full list.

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
