# Germio Problems

> **Checked**: 2026-11-28, on `master`. The numbers were counted again on 2026-12-23, and each row was set against them
> **What this is**: a list of the problems in `germio`, found by reading the code, running the tests, and
> calling the tools. It is a picture of the day. It does not add any task to `TASKLIST.md`.

---

## 1. How healthy it is today

All the tests were run on 2026-12-23.

| No. | What | Result |
| --- | --- | --- |
| 1 | `CoreTests` (it holds `ModelTests` too) | 805 tests, all green |
| 2 | `ConventionTests` | 106 tests, all green |
| 3 | The tests of the browser editor (`Editor`) | 177 tests, all green |
| 4 | The code | 73 files, 12,670 lines. 33 tasks are open, and 5 are done in part |

---

## 2. Problems that are tasks already

These need no new task. Each one is in `TASKLIST.md` or `ROADMAP.md`.

| No. | The problem | Where |
| --- | --- | --- |
| 1 | An LLM given a short game spec cannot yet make a whole game. The way to it is PLAN-06: the record and the numbers of a play are built, and the part in the scene is not (TASK-103) | `ROADMAP.md`, PHASE-02 |
| 2 | The sound goes through `Quyno` and `Signo` only when `signo` is ready. It is held on `signo` | TASK-010 to TASK-013 |
| 3 | An NPC uses the same `Human` code as a player (TASK-070 and TASK-100 are done). The five parts for more than one NPC are not built | TASK-071 to TASK-075 |
| 4 | The timed line of steps (`play_sequence`) is not settled | TASK-002, TASK-089 to TASK-092 |
| 5 | Nothing checks a scene set-up while a person edits it | TASK-001, TASK-085 to TASK-088 |
| 6 | The guids go wrong on a real Windows Unity, in `flugi` and `tropika` | TASK-064, TASK-097, TASK-098 |
| 7 | **Put right on 2026-12-23.** The long plan paper `germio_roadmap.md` is kept as it was, and `ROADMAP.md`, PLAN-03, says where each part of it stands | TASK-007, TASK-093 to TASK-096 |
| 8 | One paper is not yet in Basic English (`germio_roadmap.md`). The others are done (2026-12-23) | TASK-006 |
| 9 | One tool is still in Python (`check_package.py`) | TASK-066 |

---

## 3. Problems that are not tasks yet

These were found on 2026-11-28 by reading the real files.

| No. | The problem | The proof | How bad |
| --- | --- | --- | --- |
| 1 | **Put right on 2026-12-22 (TASK-114).** The editor dropped `request_deed` and `update_need` on a save. It has no form for the two yet, but it keeps them and shows them | The tests of `Editor`, one of them against the list of `Data.cs` | None now |
| 2 | The checks are kept in two places, and they do not agree. The C# `Validator` has 29 rules, and the editor has 19. 10 rules are not in the editor, among them V028 to V034, V036, and V037 | The rule numbers in `Validator.cs` were set against the rule numbers in `Editor/src/lib/validator.js` | High |
| 3 | **Put right on 2026-12-22.** All 12 commands are in the examples of `dsl_cookbook.md`, and a test holds that. `request_deed` and `update_need` still do nothing in a game: no code in the family hears `DeedRequested` or `NeedRequested` | `CookbookExamplesTests`, and a search of the code of `germio`, `modio`, `animo`, and the three games | Middle, till `modio` TASK-015 is done |
| 4 | **Put right on 2026-12-22.** `package.json` names `com.unity.inputsystem` and `com.unity.ugui`, and `README.md` names every part, with how to get it. Not yet opened in a real Unity | `PackageNeedsTests` | Low |
| 5 | **Put right on 2026-12-22.** Both files say Unity 6 (6000.0). The code uses `linearVelocity`, so 2022.3 was wrong. `modio` and `animo` say 6000.0 too, and `briko` still says 2022.3 | `PackageNeedsTests`, `package.json` of the three | Low |
| 6 | 39 in every 100 lines of the code have no test. 29 files (4,904 lines) are in no test build. They are the parts that need Unity, for example `Human`, `GameSystem`, `CameraSystem`, `SoundSystem`, and `InputMapper` | The files in `CoreTests.csproj` were set against the files in `Scripts` | Middle |
| 7 | The present state is kept in a box that is named `initial_state`, and it is copied in from the saved state. A code note says `hotfix8`. So the state has two places | `Store.cs`, lines 115 to 142, 174, and 207 | Middle |
| 8 | `overview_JP.md` (385 lines, last changed in May) is still here, and two papers point at it. The rule is no Japanese files | The file, and the papers that point at it | Low |
| 9 | The version is still 0.1.0, but 80 commits came after it. The games take the package from a path on a disk (`file:`), so no version is used | `CHANGELOG.md`, `package.json` | Low |
| 10 | **Put right on 2026-12-23.** The top of `TASKLIST.md` says there are two test builds, with `ModelTests` in `CoreTests` | `TASKLIST.md`, the `.csproj` files | None now |
| 11 | The code has 3 `FIXME` notes and 4 `TODO` notes (4 of the 7 in `Human.cs`, and the start of the MCP server is not built). The build gives 2 warnings about a value that may be empty (`Store.cs` line 212, `Utils.cs` line 17) | A search of the code, and the build output | Low |

---

## 4. Things that look like problems and are not

| No. | The thing | Why it is left out |
| --- | --- | --- |
| 1 | A condition is read again each time it is used | It is used only when something happens, and not each frame |
| 2 | The key of the saved data goes with the game | `security_spec.md` says this is by design |
| 3 | A rule condition gets no history, so a Rule that asks `history.*` never fires in a game | It is a true fault, and TASK-075 is for it already |

---

## 5. What was not checked

| No. | What | Why |
| --- | --- | --- |
| 1 | A real Unity | Only what runs in the sandbox was tried |
| 2 | The save of a whole file in the editor (3.1) | Only the form functions were tried |
| 3 | If the game parts (`Human` and others) should be in the same package as the rule engine | This is a design question, and it was not weighed |
