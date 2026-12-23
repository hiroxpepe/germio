# ROADMAP

<!-- format: v2 | fields: status, phase, title | plans: status, plan, phase, title -->

+ [x] PHASE-01: Build the LLM-native DSL and its full test base
+ [~] PHASE-02: Have an LLM alone finish a real game (dogfood it)
+ [ ] PHASE-03: Play real-time sound through Quyno and Signo
+ [~] PHASE-XX: Work that came up outside the first plan
+ [ ] PLAN-01 [PHASE-XX]: Find and put right the scene set-up errors, at edit time
+ [ ] PLAN-02 [PHASE-XX]: Add a timed line of named steps to the DSL
+ [x] PLAN-03 [PHASE-XX]: Bring the long roadmap up to the real code
+ [ ] PLAN-04 [PHASE-XX]: Put right the Windows guid drift in every game
+ [ ] PLAN-05 [PHASE-XX]: Run the check on save in every DSL of the family
+ [~] PLAN-06 [PHASE-02]: Keep the play of the master and take out what an LLM needs to make levels
+ [~] PLAN-07 [PHASE-XX]: Move an NPC through the same Human code as a player

## Detail

### PHASE-01

Phases 1 through 5 of the older, detailed plan (in
`germio_roadmap.md`) are done: the DSL itself, the JSON Schema, the
LLM system prompts, a two-way Mermaid link, and a hardening pass
(Vault, persistence, a schema version). The `Migrator` of that plan was
built, and taken out in Phase 5.8 v2. Every `DoD` line
for these phases reads `[x]` in the older, detailed plan.

### PHASE-02

The next big goal, once picked back up: hand a short game spec to
an LLM alone, with no state chart, no JSON example, and no code
given, and see it build a real, playable game through `germio.json`,
fixed up round after round from the Validator's own error messages.
Every `DoD` line for this phase still reads `[ ]` in the older,
detailed plan. What has begun is the way to it set on 2026-12-12: PLAN-06.

The way was set on 2026-12-12: the LLM works on the Unity editor through MCP, from the chat, by the asks of Webio (`opinio`, `docs/webio_bridge.md`, sections 17.16 to 17.19). It made a scene, put things in it, saved it, played a level and read the log that way. To make levels that a person can play, it also needs numbers on how the master plays: that is PLAN-06.

### PHASE-03

**Master's own word, 2026-08-18.** Every `germio`-based game
(`stemic` first) already calls `SoundSystem.Play(SfxClip)` and
`SoundSystem.Play(MusicClip)` for its own sound. Today, inside
`SoundSystem.cs`, this plays a given `AudioClip` through a plain
Unity `AudioSource` — replace that inner true work alone with a
call through to `Quyno`/`Signo`, with **no change at all owed to
any game that calls `SoundSystem`** (`stemic`, `flugi`, `tropika`,
all at once, given the one shared true class).

**A germio-based game must never touch `Signo.Core` directly**
(Master's own word) — every true call passes through `Quyno.Bridge`.
`MusicClip` holds one true value today (`BeatLevel`); it must grow
to at least six, to match `stemic`'s own true song set (`Title`,
`Level1..3`, `Ending`, `BeatLevel`). `SfxClip` (seven true values:
`Item`/`Jump`/`Climb`/`Walk`/`Run`/`Grounded`/`Push`) does not map
one-to-one onto `Signo`'s own `SEType` (eight true values) — this
mapping is `TASK-011`, made against the sound effect table of `signo`'s main
record (Part 0.19, built by `signo`'s TASK-279). **This whole phase is held on `signo`'s own
TASK-027 (the sound-quality pass of the effect sounds, after TASK-279) landing first** —
a real check found `Signo`'s own SE sound not yet game-ready, the
true root gate behind every later step here. See `TASKLIST.md` for
the open work under this phase.

### PHASE-XX

Real, day-to-day work on `flugi`'s own level-clear bug turned up
gaps the older plan never named: `Command.request_notify` (a way
for a Rule to ask for a message on screen, with no need to touch
C#), and a browser-based `germio.json` editor tool, built with no
Unity needed at all. Both are built, and the editor is in use. A real
playtest of `request_notify` is still open (TASK-081). The older
plan's own phase numbers do not cover this kind of work; it is
tracked here, and in `TASKLIST.md`, instead.

**A second body of work of this kind landed 2026-08-22: what `modio`
needs.** `modio` is the HOW layer, standing between `animo` (WHY) and
this build (WHAT), and carrying a want through as a deed that takes
time. Four things were added here for it, each held to TDD, each with
its own tests:

| Added              | To        | What it does                             |
| ------------------ | --------- | ---------------------------------------- |
| `actor`            | `Rule`    | says whose rule this is                  |
| `update_need`      | `Command` | the one way anything reaches `animo`     |
| `request_deed`     | `Command` | starts work that takes time              |
| the `$target` mark | —         | stands for what a deed has not yet found |

Beside those: two events out of the `Store` (`NeedRequested`,
`DeedRequested`), 8 new checks (V028 to V034, V036), and V037 after them, a deep copy
for `Rule` and `Command`, a way to sort rules by actor, and the sums
behind a line spoken over a character's head.

**Two test builds were opened here for it** — `Tests~/ModelTests` and
`Tests~/CoreTests` — so this build now checks itself, rather than
leaning on a game to do it. `animo` has held its own tests all along;
this brings the same to a build made to be handed out as a package.

**A third body of work landed 2026-09-21: `WorldNames`, the world's
own name table** (a plain `Dictionary`, built once at scene load,
read by `modio`'s own `INameSource` through a thin joining piece —
5 tests, all green). The thin Unity edge that fills it at scene load
is not built yet (TASK-067).

**Beside it, on 2026-09-22, `Sight` (`Scripts/Sight.cs`) landed:** a
plain data holder for how far, and how wide, one character sees.
`modio` reads it through a thin edge of its own; `germio` turns
nothing toward anything.

**A fourth body of work opened 2026-09-22: can
an NPC (an enemy or a friend, run by `animo`'s own Engine) move,
jump, and climb through the very same `Human` code a player does?**
No repository here has tried this before.
**It can (2026-12-12):** `TASK-070` and `TASK-100` are built, and the NPC of
`modio` runs through `Human` in `stemic` (`docs/npc_input_compat_checklist.md`).
`TASK-071` through `TASK-075` hold five pieces, none yet built:
matching a rule to a whole kind, not one given body alone; a real
check for when a deed is Done or Failed; a whole put-in-place for a
found target's own id; and one body's own memory, never crossed with
another's.

See `TASKLIST.md` for the open work
under this phase.

### PLAN-01

Taken out of TASK-001 on 2026-11-21, as it is more than 8 hours: an Editor tool that checks the 3 kinds of scene set-up, reports, and puts them right. Tasks: TASK-001, TASK-085 to TASK-088.

### PLAN-02

Taken out of TASK-002 on 2026-11-21, as it is more than 8 hours: `play_sequence`, settled first on the master's word, then built in four parts. Tasks: TASK-002, TASK-089 to TASK-092.

### PLAN-03

Done on 2026-12-23. `docs/germio_roadmap.md` is a plan written in April and May 2026, and it is kept as it was. These tables say where each part stands. Where the plan and a table do not agree, the table holds. Tasks: TASK-007, TASK-093 to TASK-096.

**What has moved since the plan was written:**

| No. | In the plan | Now |
| --- | --- | --- |
| 1 | `game/Assets/Plugins/Germio/` | This repository is a Unity package (`com.meowtoon.germio`), and the code is in `Scripts/` |
| 2 | `game/tests/IntegrationTests/`, 154 tests | `Tests~/CoreTests` (805 tests) and `Tests~/ConventionTests` (106 tests) |
| 3 | `prompts/` and `schemas/` | In the repository of the game (`stemic`) |
| 4 | "Git commits: not allowed" | A change goes to the master as an ask file; see `HANDOFF.md` |
| 5 | `World` and `Level` (classes), `current_scene`, `fired_rules` | `Node`, `current_node`, and `history` (Phase 5.8 v2) |
| 6 | `Store.Dispatch` | `Store.DispatchTrigger` |
| 7 | `ExprAst.cs`, `McpServerMenu.cs`, `SchemaExportTests.cs` | `ExprAST.cs`, `MCPServerMenu.cs`, `SchemaExporterTests.cs` |

**Where each part stands:**

| No. | Section | Part | State |
| --- | --- | --- | --- |
| 1 | 0 | Why it was written again | Done, and kept as a record. The working terms of 0.3 are no longer wanted |
| 2 | 1 | The state of the field | A record of April 2026. It was not looked at again |
| 3 | 2 | The design rules G1 to G18 | Still held to. G2 and G5 spoke of `fired_rules`, which is now a part of `history`. `docs/llm_design_spec.md` has G9 to G21 |
| 4 | 3 | The table of new names | Done. `World` and `Level` then went into `Node` |
| 5 | 4 | The dates of the phases | Phases 4 and 5 were done before their dates. Phases 6 to 8 have not begun |
| 6 | 5 | P4-T1 to P4-T7: the parser, the grammar paper, the errors, the schema, the tests | Done. The address `https://germio.dev/` is planned, and was not checked |
| 7 | 6 | P5-T1, no `PlayerPrefs` | Done |
| 8 | 6 | P5-T2, the order of `fired_rules` | No longer wanted: `history` took its place |
| 9 | 6 | P5-T3 and P5-T4, `Bus.ClearActiveZones` and `persistence` | Done. `persistence` can be written, and a condition cannot read it |
| 10 | 6 | P5-T5, `schema_version` and `Migrator` | `schema_version` is done. `Migrator` was built, and taken out in Phase 5.8 v2 |
| 11 | 6 | P5-T6 and P5-T7, Mermaid both ways, and the prompts | Done. The prompts are kept in the game |
| 12 | 6 | P5-T8, the server | The design and an empty menu are done. The server is not built |
| 13 | 7 | An LLM makes a whole game | Still open, and not begun as it is written there. A new way was set on 2026-12-12: PLAN-06 |
| 14 | 8 | The test of more than one LLM | Still open, and not begun. Its parts in Python are no longer wanted: the family writes C# and JavaScript |
| 15 | 9 | Made public (phase 8) | Still open. `LICENSE` (MIT) is there. There is no `CONTRIBUTING.md` and no `v1.0.0` |
| 16 | 10 | The places of the files | A record of May 2026. The places now are in `docs/naming_spec.md`, part 3 |
| 17 | 11 | The task table | A record. The open tasks are in `TASKLIST.md` |
| 18 | 12 and 13 | The risks and the closing words | A record. They were not looked at again |
| 19 | 14 | Phases 5.10 to 5.14 | Done, in `stemic` |

### PLAN-04

Taken out of TASK-064 on 2026-11-21, as it is more than 8 hours: `flugi` and `tropika`, and the open `ShaderSetUp` question. Each needs a real Windows Unity. Tasks: TASK-064, TASK-097, TASK-098.

### PLAN-05

Taken out of TASK-084 on 2026-11-21, as it is more than 8 hours: first find which other `DSL` needs it, then one task for each. Tasks: TASK-084, and the tasks that come from it.

### PLAN-06

Put in on 2026-12-12, to bring the tasks of that day under one plan, for PHASE-02. The master plays a level; the play is kept and given back the same way every time (step A); a picture and the numbers are taken at each moment of choice (step B); then an LLM, from what step B found, writes keys to check a new level (step C, laid out once step B has numbers). Tasks: TASK-100 to TASK-105, TASK-110 and TASK-111. Open: TASK-103 (the part in the scene, made on the PC), and the check on the PC of TASK-111.

What step C starts from (read on 2026-12-12 from the scene files of `stemic` and from the code, not yet checked in a real play):

| No. | Point | Found |
| --- | --- | --- |
| 1 | Parts | Each of `Level_1` to `Level_3` has the same 22 parts: ground of 10, 5 and 2.5 (2, 4 and 4 of them), 11 blocks of 1, and 1 block of 0.5. Only the color is different |
| 2 | Place | Every part is on a grid of 0.25, and none is turned. The tops are on steps of 0.25 too |
| 3 | Goal | `Home` is 28.8 ahead of the start in each level: at the same height, 5 lower (`Level_2`), or 5 higher (`Level_3`) |
| 4 | Jump | Up at 4.8 a second when walking (to a height of 1.17), and at 6.0 when running or still (1.83): the power of `Pete.prefab` (10, or 1.25 times it) times 12 times 2, for one step of 0.02 (`Human.cs`, `Human_Acceleration.cs`) |
| 5 | Ahead | The top speed is 1.5 walking and 3.25 running (`Pete.prefab`). The body turns 120 degrees a second |
| 6 | The hardest jump | In `Level_3`, a gap of 2.75 up 1.5. By the numbers of rows 4 and 5, a running jump goes 2.84, only 0.09 more than it needs |

Row 6 says the speed ahead in the air may be over 3.25, or the numbers of rows 4 and 5 are not right. The numbers of a look (`TASK-104`) of the master's play put this right: the speed and the distance to the edge at each jump.

### PLAN-07

Put in on 2026-12-12, to bring the NPC tasks under one plan: an NPC is moved through the same `Human` code as a player, by buttons that are worked out and not read from a device. Tasks: TASK-070 and TASK-106 to TASK-109 (made), TASK-071 to TASK-075 (open).
