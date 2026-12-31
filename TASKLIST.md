# TASKLIST

Work still open for this repository. Any person may put in a new
item; the person who does the work marks it done (`+ [x]`) and puts
the change in as a commit.

## Before any change here is called done

**Two test builds stand in `Tests~`, and both must be green.**

| Build             | What it holds | Checks                                   |
| ----------------- | ------------- | ---------------------------------------- |
| `CoreTests`       | 897 tests     | the Store, Executor, Validator, and more |
| `ConventionTests` | **106 tests** | **how every line of C# here is written** |

The 115 tests of `ModelTests` (the model types, and their JSON) run in
`CoreTests`.

One more check stands beside them: `Tests~/PackageTests/check_package.py`
reads the package files (`package.json` and the `.asmdef` files). Run it
with `python3`, and it must say every package check passed.

`ConventionTests` is not about documents. **It reads every `.cs` file
in `Scripts/`** and holds it to the house rules: how names are formed,
what order members come in, where a section header goes, how wide a
divider runs, where a blank line may sit.

**Taken in the hard way, 2026-08-22.** 39 tasks were carried
out with `ModelTests` and `CoreTests` run each time, and
`ConventionTests` left alone throughout. 8 breaks of the rules had built up by
the end: a method named `CopyNeeds` where it should have been
`copyNeeds`, a `WriteId` where the house rule says `WriteID`, a
`DeepCopy` dropped in among the properties and breaking their order,
a section divider 4 letters short, `#nullable enable` in the wrong place,
properties named `width` and `font` where neither word is allowed.

**None of it would have shipped had `ConventionTests` been run once.**

Run both, every time, before calling anything done. A change to
one line of `Scripts/` is enough to need them.

<!-- format: v2 | fields: status, id, title, phase, plan -->

+ [ ] TASK-001 [PHASE-XX] [PLAN-01]: Check that every scene holds the objects it needs, by name
+ [ ] TASK-002 [PHASE-XX] [PLAN-02]: Settle the open points of `play_sequence`, on the master's word
+ [x] TASK-003 [PHASE-XX]: Add Command.request_notify
+ [x] TASK-004 [PHASE-XX]: Build a germio.json viewer and editor with no Unity (done)
+ [~] TASK-005 [PHASE-XX] [PLAN-XX]: Move `tropika` off the git submodule of germio (`stemic` and `flugi` are done)
+ [ ] TASK-006 [PHASE-XX] [PLAN-XX]: Put the long roadmap into Basic English
+ [x] TASK-007 [PHASE-XX] [PLAN-03]: Bring `germio_roadmap.md` sections 0 to 4 up to the real code
+ [ ] TASK-010 [PHASE-03] [PLAN-XX]: Grow MusicClip from one true value to six, for stemic's own songs
+ [ ] TASK-011 [PHASE-03] [PLAN-XX]: Map SfxClip's own seven values against Signo's own eight SEType values
+ [ ] TASK-012 [PHASE-03] [PLAN-XX]: Replace SoundSystem's own inner true work with a Quyno.Bridge call
+ [ ] TASK-013 [PHASE-03] [PLAN-XX]: Play it for real, in stemic, and check every SfxClip/MusicClip still sounds
+ [xx] TASK-014 [PHASE-XX]: Build one shared sensor — moved out, to modio
+ [xx] TASK-015 [PHASE-XX]: Give every level piece a mark — dropped, nothing is needed
+ [x] TASK-016 [PHASE-XX]: Read actor off a Rule, out of the JSON
+ [x] TASK-017 [PHASE-XX]: Take an actor on DispatchTrigger, and on Bus Publish
+ [x] TASK-018 [PHASE-XX]: Fire a rule with no actor, whoever calls
+ [x] TASK-019 [PHASE-XX]: Fire a rule with an actor only for that one
+ [x] TASK-020 [PHASE-XX]: Read update_need as a list, out of the JSON
+ [x] TASK-021 [PHASE-XX]: Fire a need out of the Store, one call to a list entry
+ [x] TASK-022 [PHASE-XX]: V028 — an empty need key is an error
+ [x] TASK-023 [PHASE-XX]: V029 — a delta of zero is a warning
+ [x] TASK-024 [PHASE-XX]: Read request_deed, all five parts, out of the JSON
+ [x] TASK-025 [PHASE-XX]: Read the Command held inside a request_deed
+ [x] TASK-026 [PHASE-XX]: Let a request_deed stand with no target at all
+ [x] TASK-027 [PHASE-XX]: Fire a deed out of the Store, once
+ [x] TASK-028 [PHASE-XX]: V030 — a motion outside the seven is an error
+ [x] TASK-029 [PHASE-XX]: V031 — an until with no key, or two, is an error
+ [x] TASK-030 [PHASE-XX]: V032 — a request_deed inside a request_deed is an error
+ [x] TASK-031 [PHASE-XX]: V033 — a kind outside the six type marks is an error
+ [x] TASK-032 [PHASE-XX]: Put a found id in place of the $target mark
+ [x] TASK-033 [PHASE-XX]: Leave text with no $target mark just as it stands
+ [x] TASK-034 [PHASE-XX]: Swap every $target in a line, not the first alone
+ [x] TASK-046 [PHASE-XX]: Leave $targets and $TARGET alone, mark or not
+ [x] TASK-047 [PHASE-XX]: Swap once, and never look at what was put in
+ [x] TASK-048 [PHASE-XX]: Reach every text field inside a held Command
+ [x] TASK-049 [PHASE-XX]: Write out an id with a letter in front of it
+ [x] TASK-050 [PHASE-XX]: Run a put-in-place condition through the Evaluator
+ [x] TASK-035 [PHASE-XX]: Read a whole deed, end to end, off a real JSON file
+ [x] TASK-036 [PHASE-XX]: Hold every Executor test already there, still green
+ [x] TASK-037 [PHASE-XX]: Read act off a request_deed, and let it be left out
+ [x] TASK-038 [PHASE-XX]: V034 — an act outside the three is an error
+ [xx] TASK-039 [PHASE-XX]: V035 — an until on a tie moving — dropped, no such until
+ [x] TASK-040 [PHASE-XX]: Add a NeedRequested event to the Store, and fire it
+ [x] TASK-041 [PHASE-XX]: Add a DeedRequested event to the Store, and fire it
+ [x] TASK-042 [PHASE-XX]: Find every caller of Bus Publish, and keep each one working
+ [x] TASK-043 [PHASE-XX]: Show a line over a character's head, for what it has in mind
+ [x] TASK-061 [PHASE-XX]: Read history inside and, or and not, however deep
+ [x] TASK-062 [PHASE-XX]: Take the deed questions on a target, not in a condition
+ [x] TASK-063 [PHASE-XX]: Bring germio own tests home, out of stemic
+ [ ] TASK-064 [PHASE-XX] [PLAN-04]: Put right the guid drift in `flugi`, on a real Windows Unity
+ [x] TASK-065 [PHASE-XX]: Add V037, a Need name check beside V036's own true precedent
+ [ ] TASK-066 [PHASE-XX] [PLAN-XX]: Rewrite check_package.py/check_manifest.py in JavaScript
+ [~] TASK-067 [PHASE-XX] [PLAN-XX]: Add the thin Unity edge that fills the world table at scene load
+ [ ] TASK-068 [PHASE-XX] [PLAN-XX]: Add a pool for anything made or gone while a game runs
+ [xx] TASK-069 [PHASE-XX] [PLAN-XX]: Add a slow turn toward the act's own target, on purpose
+ [x] TASK-070 [PHASE-XX] [PLAN-07]: Add IButtonState and its own computed fill-in, for an NPC
+ [ ] TASK-071 [PHASE-XX] [PLAN-07]: Add a kind-wide rule match, so one true rule set serves every NPC of one kind
+ [ ] TASK-072 [PHASE-XX] [PLAN-07]: Add UntilLogic, a real check for when a deed is Done or Failed
+ [ ] TASK-073 [PHASE-XX] [PLAN-07]: Add a whole put-in-place, covering condition and Until.meets too
+ [ ] TASK-074 [PHASE-XX] [PLAN-07]: Add an actor tag to history, so one NPC's own memory never crosses into another's
+ [ ] TASK-075 [PHASE-XX] [PLAN-07]: Add history to a rule's own top-level condition, still given as `null` today
+ [x] TASK-106 [PHASE-XX] [PLAN-07]: Add how far down the ground is past an edge, to GroundProbe
+ [x] TASK-107 [PHASE-XX] [PLAN-07]: Add MotionButtons, which turns a motion into the buttons held
+ [x] TASK-108 [PHASE-XX] [PLAN-07]: Add the length of the ground landed on, and jumps of each kind
+ [x] TASK-109 [PHASE-XX] [PLAN-07]: Add the room over the head on the way of a jump, to GroundProbe
+ [x] TASK-110 [PHASE-02] [PLAN-06]: Add the trace of a play by the master, one line a frame
+ [~] TASK-111 [PHASE-02] [PLAN-06]: Add the play back of a trace of the master, by the time of the level
+ [~] TASK-112 [PHASE-XX] [PLAN-XX]: Put right the fall of `mapGamepad()` when `Gamepad.current` is `null`
+ [~] TASK-113 [PHASE-XX] [PLAN-XX]: Stop the waste memory made while a game runs, with `UniRx` kept
+ [x] TASK-114 [PHASE-XX] [PLAN-XX]: Stop the browser editor from changing what it does not know
+ [~] TASK-115 [PHASE-XX] [PLAN-XX]: Put right how the body knows it is on the ground, so a jump is not stopped
+ [~] TASK-116 [PHASE-XX] [PLAN-XX]: Keep a body that is shifted by force out of walls and floors
+ [~] TASK-117 [PHASE-XX] [PLAN-XX]: Read a pad that came back, and end the look when its button is up
+ [~] TASK-118 [PHASE-XX] [PLAN-XX]: Read the rules of a game on an Android phone, and tell when there are none
+ [~] TASK-119 [PHASE-XX] [PLAN-XX]: Keep a finger of the scene before from the buttons of the new scene
+ [~] TASK-120 [PHASE-XX] [PLAN-XX]: Give each short sound a source of its own
+ [~] TASK-121 [PHASE-XX] [PLAN-XX]: Try a body that is not pushed the way it cannot go
+ [~] TASK-122 [PHASE-XX] [PLAN-XX]: Let a game begin and end a turn bit by bit
+ [ ] TASK-123 [PHASE-XX] [PLAN-XX]: Put a draft repository between the games and this one
+ [~] TASK-124 [PHASE-XX] [PLAN-XX]: Make the rules, the history and the save file do what the papers say
+ [~] TASK-125 [PHASE-XX] [PLAN-XX]: Let the JSON name the values that go from scene to scene
+ [~] TASK-126 [PHASE-XX] [PLAN-XX]: Let a rule of a node work in all nodes under it
+ [~] TASK-127 [PHASE-XX] [PLAN-XX]: Let an entry of next go to its node when its condition is true
+ [~] TASK-128 [PHASE-XX] [PLAN-XX]: Add signals for a second, a touch and a thing that is gone
+ [~] TASK-129 [PHASE-XX] [PLAN-XX]: Let a rule with once go the same way as the values of its scene
+ [~] TASK-130 [PHASE-XX] [PLAN-XX]: Let the JSON say what `sn2` needs, so that no rule of play stays in C#
+ [~] TASK-131 [PHASE-XX] [PLAN-XX]: Take the words of single games out of Germio
+ [x] TASK-076 [PHASE-03]: Settled — taken in by TASK-011
+ [ ] TASK-059 [PHASE-XX] [PLAN-XX]: Draw the line itself, on the Unity side
+ [x] TASK-060 [PHASE-XX] [PLAN-XX]: Tell every game holding this build about the two new files
+ [x] TASK-044 [PHASE-XX]: List a node's own rules by actor, so each may be read apart
+ [xx] TASK-045 [PHASE-XX]: Take like beside target_id — dropped, wrong build
+ [x] TASK-051 [PHASE-XX]: Hold V007 back where a rule names an actor
+ [x] TASK-052 [PHASE-XX]: Hold V008 back where a set_flag sits inside a deed
+ [x] TASK-053 [PHASE-XX]: Let V010 know the two new commands
+ [x] TASK-054 [PHASE-XX]: Put the three new words into the exported schema
+ [x] TASK-055 [PHASE-XX]: Give Rule and Command a deep copy of their own
+ [x] TASK-056 [PHASE-XX]: Check a deed condition after the mark is put in place
+ [x] TASK-057 [PHASE-XX]: Leave actor empty where a Zone fires the rule
+ [x] TASK-058 [PHASE-XX]: V036 — an actor no persona holds is an error
+ [x] TASK-077 [PHASE-XX] [PLAN-XX]: Put the paper on the scene sync into Basic English
+ [x] TASK-078 [PHASE-XX] [PLAN-XX]: Put the short English account and the safety paper into Basic English
+ [x] TASK-079 [PHASE-XX] [PLAN-XX]: Put the two papers on the language model into Basic English
+ [x] TASK-080 [PHASE-XX] [PLAN-XX]: Put the papers on saving, the server, and names into Basic English
+ [ ] TASK-081 [PHASE-XX] [PLAN-XX]: Play the `flugi` fix for `request_notify` in a real Unity build
+ [ ] TASK-082 [PHASE-XX] [PLAN-XX]: Look into `request_notify` and `record_event` saying the same thing twice
+ [ ] TASK-083 [PHASE-XX] [PLAN-XX]: Run the `DSL` validator in an `AssetPostprocessor` on every save
+ [ ] TASK-084 [PHASE-XX] [PLAN-05]: Find which other `DSL` of the family needs the check on save
+ [ ] TASK-085 [PHASE-XX] [PLAN-01]: Check that each scene node has its Scene part, with the same id
+ [ ] TASK-086 [PHASE-XX] [PLAN-01]: Check each scene name against its file and the build list
+ [ ] TASK-087 [PHASE-XX] [PLAN-01]: Give one clear report of every scene set-up error found
+ [ ] TASK-088 [PHASE-XX] [PLAN-01]: Put right the scene set-up errors found, when asked
+ [ ] TASK-089 [PHASE-XX] [PLAN-02]: Let the Executor hold a step waiting across frames
+ [ ] TASK-090 [PHASE-XX] [PLAN-02]: Add a Store event for each step of a timed line
+ [ ] TASK-091 [PHASE-XX] [PLAN-02]: Add Validator rules for a timed line of steps
+ [ ] TASK-092 [PHASE-XX] [PLAN-02]: Add the game side part that sends each named step on
+ [x] TASK-093 [PHASE-XX] [PLAN-03]: Bring `germio_roadmap.md` section 5 up to the real code
+ [x] TASK-094 [PHASE-XX] [PLAN-03]: Bring `germio_roadmap.md` section 6 up to the real code
+ [x] TASK-095 [PHASE-XX] [PLAN-03]: Bring `germio_roadmap.md` sections 7 and 8 up to the real code
+ [x] TASK-096 [PHASE-XX] [PLAN-03]: Bring `germio_roadmap.md` sections 9 to 14 up to the real code
+ [ ] TASK-097 [PHASE-XX] [PLAN-04]: Put right the guid drift in `tropika`, on a real Windows Unity
+ [ ] TASK-098 [PHASE-XX] [PLAN-04]: Check whether `ShaderSetUp` is truly needed, with the guids right
+ [ ] TASK-099 [PHASE-XX] [PLAN-XX]: Settle how the line over a head is drawn, on the master's word
+ [x] TASK-100 [PHASE-02] [PLAN-06]: Update InputMapper to read every button through IButtonState
+ [x] TASK-101 [PHASE-02] [PLAN-06]: Add the record of a play, read and written as data, with no Unity
+ [x] TASK-102 [PHASE-02] [PLAN-06]: Add the parts that run a record and find what to look at, with no Unity
+ [ ] TASK-103 [PHASE-02] [PLAN-06]: Add the part in the scene that records a play and plays it back
+ [x] TASK-104 [PHASE-02] [PLAN-06]: Add the numbers of each look, read and written as data, with no Unity
+ [x] TASK-105 [PHASE-02] [PLAN-06]: Add the meter of how fast a record runs against the real time

## Detail

### TASK-001

**Cut into PLAN-01 on 2026-11-21, so that each task is 8 hours or less.** This task now holds point 1 below (the singleton objects) alone; points 2 and 3, the report, and the fix are TASK-085 to TASK-088. **Done, once**: the tool reports a scene that has no `GameSystem` object, by name.

  a `germio.json` Node needs 3 kinds of set-up that no tool checks
  today, so an error breaks the game only while it is running,
  with no warning at build time or edit time.

1. **The singleton objects.** The `Scene` base class gets `GameSystem`
   by name, with `Find(name: GAME_SYSTEM)` (and a game will many
   times want `SoundSystem` too). If that GameObject is not in the
   scene, `GameSystem` keeps an empty value, and the first
   `signal_btn_*` publish gives a `NullReferenceException`. Every
   scene a person can play has to have these singleton objects, each
   with its own parts joined to it.

2. **A part built from `Scene`.** Each Node with a scene name set
   needs a GameObject in that scene, with the game's own leaf
   class built from `Scene` (say `Title` or `Level1`). That
   class's `[GermioSceneHandler(id: "...")]` method has to have
   the same id as the Node.

3. **The build list and the name.** Every scene name in a
   `Scenario` has to (1) match, letter for letter, a real `.unity`
   file's own name, and (2) be put in the scene list of the
   Build Profile in use. If a scene is not in that list, the game
   gives an error, but only when a person tries to change to that
   scene while playing — not before. A name that does not match
   (say, the `Scenario` gives `Level1` but the file is named
   `Level_1.unity`) gives the same kind of error.

Build an Editor tool that reads the `Scenario`, opens each named
`.unity` scene, checks all 3 kinds of set-up, gives a clear report
of what is wrong, and, if wanted, makes the fix itself (puts in
the GameObjects and parts not there, puts the scene in the build
list, points out a name that does not match). This would have
caught every `flugi` error where the game went from the title to
a level and broke — at edit time, and not, as it did, at play
time.

Tools in the code now that may give help with this: `SceneCodeSyncer`
(`germio.json` to a C# class tree) does the `.cs` side but does not
touch `.unity` files; `briko`'s `Exporter` and `Importer` show a
way to read and write `.unity` files for GameObjects and parts.

### TASK-002

**Cut into PLAN-02 on 2026-11-21, so that each task is 8 hours or less.** This task now holds the 15 points against it, below, alone: the master settles each one before any code. The four parts to build are TASK-089 to TASK-092. **Done, once**: each of the 15 points has a settled answer written here.

  right now, what has to happen after a Rule fires — a paused-game
  message, a level-clear message, a level-start name showing — is
  put right into the C# code (`Germio.Systems.NoticeSystem` waits
  for `GameSystem.OnPauseOn` / `OnCameBackHome` and puts up fixed
  English words). This is fine for one flat message, but breaks
  down the moment a game wants its own many-step, timed showing
  after a clear — the very kind of thing G11 (words in the file,
  not code) says should live in the JSON, not in C#.

**Old games studied, picked to show two different needs**:

+ *Super Mario 64* (grabbing a star): the moment the star is
  touched IS the win; every step after it (a pose, a camera move,
  a sound, a walk back to the lobby with no button push needed)
  is a fixed, straight-line run of small steps.
+ *Tomb Raider* (a room puzzle): clearing a room can need many
  switches thrown in some order, and the pay-off is often a full,
  made-ahead movie far too big for any DSL to hold the *content*
  of — only its *place in the line* is worth naming.

Both games point to one rule: **the DSL has to never hold what a
step does, only its name, its place in the line, and about when
it fires.** What a name does (play a sound, show words, run a
movie) is always left to the game's own C# (`GameDev`), the same
way `trigger` and `HistoryEntry.kind` are already free words the
game gives meaning to.

**A sketch of the shape**:

    "command": {
      "set_flag": { "key": "star_collected", "value": true },
      "play_sequence": [
        { "event": "star_get_pose",       "delay": 0.0 },
        { "event": "show_message",        "delay": 0.5, "params": { "text": "Star Get!" } },
        { "event": "play_movie",          "delay": 1.0, "params": { "clip": "ending_cutscene_01" } },
        { "event": "request_transition",  "delay": 0.0, "params": { "target": "lobby" } }
      ]
    }

**3 good points**:

+ closes the one real gap found this night: there is no way at
  all, right now, to say "show this text, in this order, with
  this time gap" in `germio.json` — only in C#.
+ stays open on purpose: a very new kind of step (a camera move,
  a locked input, a thing no one has thought of yet) needs no
  change to germio's own file shape, since `event` is a free name
  and `params` is a free bag, in the same way `trigger` and
  `HistoryEntry.kind` work.
+ covers both games at the same size: Mario's small pose and
  sound, and Tomb Raider's full movie, are both just one `event`
  name for each one — the DSL never has to know which is small and
  which is big.

**15 points against it, found before any code was written**:

1. `Executor.Execute` today runs a `Command` all at one time,
   with no way to hold a step waiting across many frames — this
   is not a small field to add, it is a change to how `Executor`
   runs at all.
2. a `play_sequence` step of `event: "request_transition"` would
   sit next to the top-level `Command.request_transition` that
   is there already, giving two ways to ask for the same thing
   with no rule for which one to pick.
3. the same risk holds for `set_flag`, or any other `Command`
   field, if a step ever wants to change state too.
4. a fully free `params` bag opens back up the very "put in
   almost any word" risk G13 (a small, closed word set) was
   written to close — this is a real pull, not a small one.
5. no rule is set for what happens when the game does not know an
   `event` name (does it do nothing? give a warning? stop hard?).
6. `delay`'s own starting point is not set (from the start of the
   line, or from the step before it?) — this alone would give an
   LLM, and a person, a hard time.
7. no thought was given to a Rule firing again in the middle of
   its own line (when `once` is false), maybe starting a second
   line on top of the first.
8. no thought was given to a player's button push in the middle
   of a line — should the line keep going, stop, or be ignored?
9. a line's own place, part-way through, cannot be put into a
   Snapshot at all under this shape, so a save made part-way has
   no way to pick back up right on load (a real G20 point).
10. no thought was given to whether a `play_sequence` step should
    also write a `HistoryEntry`, and if so, how that would differ
    from `record_event`.
11. no new Validator rule has been made for this at all (a missing
    `event`, a broken `params`, and more).
12. `CookbookExamplesTests.cs` checks known-good file shapes;
    with a free `params`, there is no fixed shape left to check
    against.
13. no thought was given yet to *who*, on the game side, hears a
    `Store`-level line-step and sends each named `event` on to
    real code.
14. the new words (`play_sequence`, `event`, `delay`, `params`)
    have not been checked against G16 (a rule for how words
    should read the same at every level) for whether they hold
    the same word type and the same size of meaning as
    `set_flag`, `update_counter`, and the rest.
15. building this for real needs 4 things at once — an `Executor`
    that can wait across frames, a new `Store` event, new
    Validator rules, and a game-side part to send each step on —
    too much to start the same night it came up; it needs its own
    design pass, on its own.

**Where this stands**: not started. No `animo` or `briko` case was
found for a timed, ordered line of steps (`animo`'s own file holds
only numbers — rates, cut-off points, weights; `briko`'s holds only
spots in space — grid units, block spots), so this would be new
ground for the whole family, not a thing to copy from a close one.

### TASK-003

  `play_sequence`, with known gaps left open on purpose**: this
  item keeps the full path taken to reach `request_notify`, so a
  later reader does not have to walk it again, and so the gaps it
  still holds are not read as things no one saw.

**The fast need**: in `flugi`, `NoticeSystem` showed "Level
Clear!" the moment `GameSystem.OnCameBackHome` fired — the moment
the player's own body touched the Home object, and not the moment
the level truly cleared (a press of the A button while `is_beat`
and `player_at_home` both hold true). The words came up too soon.

**Design paths tried, and why each one, but the last, was turned
down**:

1. *`show_message: string` as a new, seventh `Command` field.* Turned down:
   every `Command` field there is now (`set_flag`,
   `update_counter`, `update_inventory`, `request_transition`,
   `set_persistence`, `record_event`) makes a change to State or
   to History — a change to state. Showing words on a screen
   changes nothing that gets saved; it does not sit well next to
   fields whose whole point is a change to state.
2. *`message: string` as a new field on `Rule` itself, next to
   `command`.* Turned down as the same wrong move, one level up:
   nothing would stop the next need (a sound, a camera move) from
   asking for its own new top-level field too, and `Rule` grows a
   field for every new need, for all time, with no rule for where
   a new need should go.
3. *`notify: string`, a free word on `Rule`, in the same way as
   `Rule.trigger` and `HistoryEntry.kind`* (both already free
   words `germio` itself never reads the meaning of — the game
   gives them their meaning). This is the path that held up.

**5 good points weighed for path 3**: stays open to any meaning
to come, with no change to the file's shape; matches a thing
`germio` does now (`trigger`, `HistoryEntry.kind`); reads as the
right pair to `trigger` (`trigger` is the signal coming in,
`notify` the signal going out); a path stays open to keep the
real English words out of the JSON file at all (an id such as
`"level_clear"`, with the real words held in a C# table) if the
game is ever put into another language; keeps `Command` itself
untouched, so its "every field is a change to state" shape stays
clean.

**5 bad points weighed, and what was done about each**:

1. the string's meaning cannot be seen from the JSON alone — **not
   put right**, only taken on, on the grounds that `trigger`
   already carries the same weak point and `germio` has lived
   with it from the start.
2. the Validator cannot check that a given string is ever truly
   acted on, on the game side — **put right in part** (an empty
   string can be flagged), the deeper question (does the game
   truly act on this id) stays open, for the same reason as #1.
3. the order `command` and the notify fire in, held against each
   other, was not set — **put right**: a plain rule (`command`
   first, then the notify) closes this with no hard part at all.
4. whether `once` covers the notify too was not set — **put
   right** the same way: a plain rule (`once` covers the whole
   Rule, notify held in it too) closes it.
5. one Rule firing cannot carry more than one notify at once,
   since the field holds a single string — **not put right**;
   this is a real, hard limit. Turning it into a list would, in
   fact, open `play_sequence` back up (see the item above) by a
   side door, which is not in this fix's own reach tonight.

**10 old games checked against a single-string notify, to see how
far "one notify to a Rule" truly goes**:

| Game                                   | Moment checked                                                | Does a single notify fit?                                                                                                                                     |
| -------------------------------------- | ------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Super Mario Bros.                      | touching the goal flag                                        | yes — the moment is simple, and there is only one                                                                                                             |
| Super Mario 64                         | grabbing a star                                               | for the most part — one notify covers "cleared", but the pose/sound/walk *line of steps* after it still needs C#, or `play_sequence` later                    |
| Tomb Raider                            | a many-switch door opening                                    | yes — "door opened" is one notify; the movie's own content is always the game's own job, never the DSL's                                                      |
| The Legend of Zelda (a dungeon clear)  | boss put down, item shows                                     | for the most part — one notify fires the sound, but the sound-then-item-shows staging still needs C#, or `play_sequence` later                                |
| Dragon Quest (going up a level)        | after a fight's own points are added                          | no — more than one party member can go up a level in the same fight; a single string cannot carry more than one at once                                       |
| Mega Man (a boss put down)             | screen flash, way out, stage pick                             | for the most part — one notify fires it, but the flash-then-way-out-then-change staging still needs C#, or `play_sequence` later                              |
| Pac-Man (clearing a board)             | the last dot eaten                                            | yes — one fixed, plain flash-then-move-on way                                                                                                                 |
| Final Fantasy (a fight won)            | the outcome screen                                            | no — points, things won, and going up levels have to be shown all at once; one string cannot carry all 3                                                      |
| Sonic the Hedgehog (100-ring bonus)    | the ring count going past 100                                 | for the most part — a sound and a life-count showing are two different things a single notify string is pushed hard to carry at once                          |
| this `flugi` fix (Level Clear)         | the A-button-held clear                                       | yes — this is right what tonight's fix needs, and no more                                                                                                     |
| Bomberman (clearing a stage)           | reaching the way out door                                     | yes — the notify alone covers it; the door's own showing is a separate Rule                                                                                   |
| Family Circuit (a race's end)          | crossing the line                                             | for the most part — the notify can fire the outcome screen, but rank and time are read from `counters` already there, not carried by the notify string itself |
| Sky Kid (landing well)                 | landing on the carrier                                        | yes — the bonus score itself runs through `update_counter` already there, next to the notify                                                                  |
| Tokimeki Memorial (a love-words event) | more than one game person's own liking crosses a line at once | no — this needs picking one out of many, which a single string cannot say on its own                                                                          |
| Daisenryaku (a turn's end report)      | many fights and land-takes in one turn                        | no — this needs many different things that took place put together and grouped, which is `record_event` and History's own job, not one notify string's        |

A first look said Tokimeki Memorial and Daisenryaku could be
put right today with Rule order (first one to match wins) and
`History` grouping. On a harder look, both did not hold up: Rule
firing order, across Rules that share one `trigger`, was said to
be true but never read from `Store`'s own real code, so
"first-in-JSON wins" is not checked; and pointing at `History`
for Daisenryaku only moves the whole problem into C#, it does not
show `germio`'s own DSL saying anything about it. Both stand as
open, real gaps against `germio`'s own claim that it works for
any kind of game, in `germio_roadmap.md` §1.3 — put down here,
not hidden away.

**Why an `event`, and not a plain write of data**: `Executor` was
read line by line for this. 5 of the 6 `Command` fields there
were before this fix (`set_flag`, `update_counter`,
`update_inventory`, `set_persistence`, `record_event`) only ever
write straight into `store.Scenario.initial_state.*` or into
History — no event fires; the game side has to poll that data
itself, at any time it wants to. Only `request_transition` calls
`store.RequestTransition(...)`, which fires the one event `Store`
had: `OnTransitionRequested`. The reason for this holds up well:
a flag is a state that holds true across many frames, so polling
suits it; a change of scene matters for one moment only, so a
push-style event is the only sure way to not miss it. A notify is
the very same kind of one-moment thing a flag is not, so it
should be wired the same way `request_transition` is — a new
field, `request_notify: string?`, calling a new
`store.RequestNotify(notify_id: ...)`, firing a new
`OnNotifyRequested` event — not the plain-write way the other 5
fields use.

**The choice made**: take on `Command.request_notify` (a single,
free string, wired through a `Store` event in the same way as
`request_transition`) as tonight's fix, on the understanding that
this is **a small, stop-gap shape, on purpose** — it covers this
`flugi` fix and the "yes"/"for the most part" rows in the table
above, and it knowingly leaves the "no" rows, and bad point #5
(more than one notify to a Rule), for `play_sequence` (or some
other, bigger redesign) to close later.

**What was built** (through TDD, checked against the real
`Data.cs`, `Store.cs`, `Executor.cs`, and `Validator.cs` in a
throw-away test set-up, since this box has no way onto the net
to bring back `stemic`'s own `IntegrationTests.csproj`):
`Command.request_notify`; `Store.NotifyRequested` and
`Store.RequestNotify(notify_id)`, wired the same way
`TransitionRequested` already is; `request_notify` does not set
`mutated` on its own, but a `Rule` that puts it next to `set_flag`
(or any other state-changing field) still does; V010 no longer
says a `request_notify`-only command has no effect; a new V027
catches an empty or blank `request_notify` value. `NoticeSystem`
now waits for `Store.NotifyRequested` and shows the level-clear
words only for the `"level_clear"` id, in place of the old,
too-fast `HomeReturned` (was `OnCameBackHome`) hook.

Also done in the same pass, since it touched the same files: 6
events (`Despawn.Despawned`, `Home.Returned`, `GameSystem.Paused`,
`.Resumed`, `.LevelStarted`, `.HomeReturned`,
`Store.TransitionRequested`) had their old, wrong-shaped names
(`OnDespawn`, `OnCameBack`, `OnPauseOn`, `OnPauseOff`,
`OnStartLevel`, `OnCameBackHome`, `OnTransitionRequested`) put
right to a plain past form of the word, with no `On` in front,
matching `midiplayer`'s own `Started`/`Ended` way over
`meowziq`'s `On`-first way; `ConventionRules.cs` got a new
`check_participle` check (11 new tests) that holds every event
name to this shape from here on; `coding_standard.md`'s Events
row and `stemic`'s `Levels.cs` were both put up to date to match.

**Still open, on purpose, for a later pass**: the risk of
`request_notify` and `record_event` being used to say the same
thing twice, in two different spots, with no rule against it; a
real Unity playtest of the `flugi` fix this was all built for
(the master's own next step, on the real Windows 11 build) —
everything above was checked by test code alone, never inside
Unity itself.

**Closed 2026-11-14.** It is built and was checked by test code, as written above. The two points that were left open are now their own tasks: `TASK-081` and `TASK-082`.

### TASK-004

  web page that opens a `germio.json` file, shows its full tree in
  a clear way, and lets a person add, change, and take out a Node
  or a Rule with forms — with no need to write raw JSON by hand,
  and no need for the Unity Editor to be open at all.

**Why this is wanted**: right now, the only way to change
`germio.json` is to write JSON by hand. This is a real risk for a
small writing mistake (one missing comma breaks the whole file)
and a real wall for any person who does not want to read raw
JSON. A person should be able to set up a full Scenario with just
this page and a plain text tool for `germio.json` — the Unity
Editor is not needed for it.

**What was looked at first**: `Animo`'s own `Monitor/dashboard.html`.
Its live, frame-by-frame link (a `WebSocket` to a C# engine that
is running) is NOT wanted here — `germio` does not run on its own
outside Unity the way `Animo`'s own console can. What IS wanted,
and was carried over as it was, is its look: an old, dense,
engineering-tool style (`--window` `--panel` `--field` `--line`
color names, thin, 1-pixel line borders, a grey button that goes
from light to dark, small 11-12px words, a panel head with words
in bold). A later pass put in rounder button corners (closer to
the real Unity Editor's own look), a way to move a Node by
dragging it, lists that fill in a key field (`trigger`,
`condition`, `value`) as a person types, and a table of fields
styled like an old `Visual Studio` (`VB6`-time) build tool — a
name-and-value table with rows in two colors, one after the
other.

**A first mock was shown, and checked over 15 points.** A flat
list of 15 jobs, some big, some small, with no order to them, was
not a good way to split the work, since some jobs need others
done first, and some are far bigger than others. The work is now
split into phases, each phase built on top of the one before it,
and each phase split into small, clear tasks:

+ [ ] **Phase 0 — the base: real nested data.** Every later phase
        leans on this one.
  + [ ] 0-1: rebuild the tree's own data around germio's real,
        nested `children: []` array, not a flat `parent` pointer.
  + [ ] 0-2: redraw the tree by walking `children` on its own.
  + [ ] 0-3: redo drag-and-drop to add the dragged Node straight
        into the drop target's own `children`.
  + [ ] 0-4: before a drop is allowed, check the drop target is
        not a descendant of the dragged Node itself (the same
        loop check as the real V026 rule); block the drop if it
        is.
+ [ ] **Phase 1 — read and write a real file.**
  + [ ] 1-1: open a file with `showOpenFilePicker`, for browsers
        that support it.
  + [ ] 1-2: a fallback open path with a plain
        `<input type="file">`, for browsers that do not.
  + [ ] 1-3: parse the read text into the Phase 0 data shape.
  + [ ] 1-4: save back to the same file with
        `showSaveFilePicker`, for browsers that support it.
  + [ ] 1-5: a fallback save path with a plain download link.
  + [ ] 1-6: turn the data shape back into germio.json's own
        exact field order and types.
+ [ ] **Phase 2 — widen what can be edited.**
  + [ ] 2-1: check a new or renamed `Node.id` is unique across
        the whole file.
  + [ ] 2-2: check a new or renamed `Rule.id` is unique inside
        its own Node.
  + [ ] 2-3: a Node property block (`scene`, `name`) pinned
        above the Rule list.
  + [ ] 2-4: a "State" tab: `flags`, `counters`, `inventory`, and
        `persistence`, each as a list plus an add-row form.
  + [ ] 2-5: a "Next" block in the Node's property grid, each
        row holding an `id` and a `condition`.
  + [ ] 2-6: a small `once: true/false` badge on each rule card.
+ [ ] **Phase 3 — a real Command editor (more than one kind at
        once).**
  + [ ] 3-1: turn the single command-kind picker into a
        checklist; each checked kind shows its own small form.
  + [ ] 3-2: a `set_flag` form (a key, plus a bool).
  + [ ] 3-3: an `update_counter` form (a key, a delta, an op).
  + [ ] 3-4: an `update_inventory` form (a key, a delta).
  + [ ] 3-5: a `request_transition` / `request_notify` form (one
        plain string each).
  + [ ] 3-6: a `set_persistence` form (a key, plus a string
        value).
  + [ ] 3-7: a `record_event` form (a kind, a target_id).
  + [ ] 3-8: a `reset_*` form (three bools: flags, counters,
        inventory).
  + [ ] 3-9: write out only the checked kinds into the Command
        object on save.
+ [ ] **Phase 4 — a safety net: undo.**
  + [ ] 4-1: keep a stack of full-file JSON snapshots, one per
        change made.
  + [ ] 4-2: a button (and Ctrl+Z) that steps the stack back one
        and redraws.
+ [ ] **Phase 5 — link to the Validator (the biggest job here).**
  + [ ] 5-1: pick how: hand-port the checks to JavaScript, or
        compile the real `Validator.cs` to WASM and call it.
  + [ ] 5-2: build all of V001-V027 under the picked way.
  + [ ] 5-3: run every rule again after each change and keep the
        results.
  + [ ] 5-4: a small warning icon on a Node's own tree row when
        it fails a rule, click for the detail.
  + [ ] 5-5: autocomplete a known key right after typing
        `flags.` / `counters.` / `inventory.` in a condition.
  + [ ] 5-6: a small parser that flags a broken condition before
        save, the same way V009 would.
+ [ ] **Phase 6 — work without a mouse.**
  + [ ] 6-1: up/down buttons on each tree row.
  + [ ] 6-2: indent/outdent buttons on each tree row.
  + [ ] 6-3: `role="tree"`, `role="treeitem"`, `aria-expanded`,
        and the rest of the ARIA a real tree needs.

**Where this stands**: built, working, and checked in a real
browser by the master on a real machine — done. `Editor/` in this
repo has a Vitest test suite (177 tests) covering the pure logic
in `src/lib/`, real end-to-end integration tests that load the
actual `main.js` in a jsdom page and drive it through the
open/select/edit/save/undo flow, and one test built from a real,
unmodified `germio.json` pulled from stemic itself (`real_data.test.js`)
— every earlier fixture in this suite had spelled out
`"children": []` on every leaf node by hand, which is not how a
real file looks (germio's own C# JSON writer skips an empty array
field entirely), and this gap only surfaced once the master opened
the tool in a real browser and hit a real, live error. Every phase
(0 through 6) and every task under them is done; V009 (a true DSL
parse check) stays out of scope on purpose, replaced by a light,
best-effort sanity check in `condition_syntax.js`. Two real bugs
were found and fixed along the way: an XSS hole (every
user-supplied string from the loaded file is now escaped before it
ever touches innerHTML) and a missing `.gitignore` that would have
committed the whole `node_modules` folder. The look was reworked
twice more after the first pass shipped — first away from a
retro, Windows-95-style bevel look (too dated), then rebuilt with
a real 8px spacing scale, colored badges per command kind, and a
proper "Selected node" header, matched detail-for-detail against
an agreed design mock rather than left as a rough first pass.

**How to run it**: `Editor/` ships as part of germio itself, so it
reaches a game repo (stemic, flugi, tropika) the same way the rest
of germio's own Scripts do — through the git submodule at
`game/Assets/Plugins/Germio/`. From that path:

    cd game/Assets/Plugins/Germio/Editor
    npm install
    npm run dev

Then open the printed `http://localhost` address in a browser, and
use the "Open germio.json" button to browse to the real file for
that game — for stemic, that is
`game/Assets/StreamingAssets/germio.json`, three directories up
from `Editor/` itself. ES modules, the File System Access API, and
the Clipboard API all need a real server behind `http://`, not a
plain double-clicked `file://` page — `npm run dev` is what gives
that.

### TASK-005

  URL in the Package Manager)**: right now, every game repo
  (`stemic`, `flugi`, `tropika`) pulls `germio` in as a git
  submodule. A plain user most likely looks for `Window > Package
  Manager > + > Add package from git URL`, and not a submodule,
  since Unity's own Package Manager already works with a git URL
  right out of the box.

**Why this does not go against how `germio` itself gets built**:
the master builds `germio` in one part, and uses it in another. As
the builder, the master keeps a plain, separate git clone of
`germio` (the same kind of clone this whole long chat ran with
tonight) to change, commit, and push from. As a user (working
inside `stemic`, `flugi`, or `tropika`), the master would then
pull `germio` the same way any other person would — through the
Package Manager's git URL, pointed at the latest tag or commit.
Trying out a new, not-yet-pushed `germio` change inside a game
repo would only mean pointing that git URL again, once the change
has been pushed from the separate builder clone. The two parts
never work against each other.

**What is not there today**: `package.json` (the file Unity's
Package Manager reads to know a folder is a package at all) and
any `.asmdef` file (a file that names a group of code as one
build part — not a hard need, but it makes building faster and
makes clear what `germio` itself needs). Neither is in `germio`
right now.

**The work this would take**:

1. add a `package.json` at `germio`'s own root (`name`,
   `version`, `displayName`, and the rest of the standard fields
   a Unity Package needs).
2. add an `.asmdef` that covers `Scripts/`.
3. take out the `.gitmodules` line in `stemic`, `flugi`, and
   `tropika`, and bring `germio` back in through `Add package
   from git URL` in each.

**Where this stands, 2026-08-23**: parts 1 and 2 are done. `Tests~/PackageTests/check_package.py` holds it there, since no real Unity stands here to check it itself:

+ `package.json` sits at the root, named `com.meowtoon.germio`
  at version `0.1.0` — the very version `animo`'s own `package.json`
  already asked for, months back.
+ `Scripts/Germio.asmdef` covers the whole of `Scripts/`, and
  `Scripts/Editor/Germio.Editor.asmdef` covers the Editor tools alone,
  Editor-only, and points at `Germio`.
+ Checked against `stemic`: copying these two files in beside the
  existing `.cs` files changes nothing at all — all 513 tests still
  pass.

**Part 3, for `stemic`: done, 2026-08-23.** `.gitmodules` and
`Assets/Plugins/Germio/` are both gone there, and
`game/Packages/manifest.json` names `com.meowtoon.germio` at
a real, given local disk path instead (a Windows-form `file:`
line, found true and fixed in TASK-064).

`stemic`'s own `dotnet test` cannot read a real Unity Package Cache —
that path holds a commit hash Unity gives out only once it truly
opens. So `IntegrationTests.csproj` reads Germio's own source through
`GERMIO_PATH`, an environment variable naming a plain clone; where nothing is given, a folder next to `stemic` at the same level is tried instead. Three files
there once read straight off `Assets/Plugins/Germio/` by a hard-coded
path, and now go through this instead:
`Scripts/Core/EnvSceneConstantsTests.cs`,
`Scripts/Systems/NoticeSystemLevelNameTests.cs`.

`stemic`'s own `Tests~/PackageTests/check_manifest.py` holds it there:
no `.gitmodules` line for Germio, no `Assets/Plugins/Germio/` folder,
`manifest.json` naming a real, given local disk path (never a
git URL, this whole time). 87 tests plus these checks are
green, with `GERMIO_PATH` set and without it both.

**Checked on GitHub, 2026-11-07.** `stemic` holds no `.gitmodules` line for `germio`, and its `manifest.json` names `com.meowtoon.germio`, `com.meowtoon.animo`, and
`com.meowtoon.modio`, each by a local disk path (`file:C:/Users/hiroxpepe/Projects/...`). `flugi` holds no `.gitmodules` line for `germio` either, and its `manifest.json`
names `com.meowtoon.germio` by the path `file:/Users/hiroxpepe/Projects/germio` (the form that `TASK-064` is to check on Windows). `tropika` names `com.meowtoon.germio`
in its `manifest.json` and still holds the `germio` line of `.gitmodules`; whether it is moved the same way is not yet asked.

### TASK-006

Cut out of the old TASK-006 on 2026-11-14, so that each task is 8 hours or less. `docs/germio_roadmap.md` (102) do not pass the Basic English check (the number is of words not allowed, counted 2026-11-14). The rule of the master: a word that has a simple word to take its place is replaced; only a word that no simple word can take the place of goes into `draft_words.md`, and no hard word goes there. The word lists in the `vocabulary` folder are not changed by these tasks. **Done, once**: `tools/basic_english_cli.js` gives no error on each of these files, and the commit hook takes them.

### TASK-007

**Done on 2026-12-23**, with TASK-093 to TASK-096: the state of each part is in `ROADMAP.md`, PLAN-03. The plan itself is kept as it was written.

**Cut into PLAN-03 on 2026-11-21, so that each task is 8 hours or less.** This task now holds sections 0 to 4 (lines 1 to 429) alone; the rest are TASK-093 to TASK-096. **Done, once**: each part of sections 0 to 4 is marked done, still open, or no longer wanted.

`germio_roadmap.md` (2326 lines) holds both a record of real, done
work and a plan for work still ahead, but its own last update was
2026-05-04 — well before tonight's `request_notify` fix and the
`germio.json` editor tool, and before that, a long stretch of other
real work. Read through the document again, phase by phase, and mark
each part done, still open, or no longer wanted, the way
`animo_roadmap.md` and `docs/live_monitor_spec.md` were just brought
up to date. Given the size of this document, split the work itself
into a few smaller passes rather than one long one.

### TASK-010

`SoundSystem.cs`'s own `MusicClip` enum holds one true value
(`BeatLevel`) today. Grow it to at least six, to match `stemic`'s
own true song set (`Title`, `Level1..3`, `Ending`, `BeatLevel`),
given TASK-008/009 land first.

**Waits for** (from TASK-008, taken out on 2026-11-14, as waiting is not a piece of work): Wait on signo's own true SE spec and sound brush-up. `signo`'s own TASK-027 (a true spec and a real, by-ear sound-quality pass for its own SE engine) is a true, needed step before this whole phase — a real check already found `SEType.Jump` not yet game-ready. A plain, given wait/check gate, marked done once that true work lands. **2026-10-03:** the spec is settled in `signo`'s main record, Part 0.19, and the table and its entries are built by `signo`'s TASK-279; TASK-027 then does the sound itself, by ear, on that table. This gate waits on TASK-027, after TASK-279.

**Waits for** (from TASK-009, taken out on 2026-11-14, as waiting is not a piece of work): Wait on quyno's own true Germio-bridge entry point. `quyno`'s own PHASE-06 (joining `Quyno` to a real `germio` game) is a true, needed step before this whole phase — `Quyno.Bridge` must give this repository a true, given call-in point (its own exact shape still open, held on `signo`'s own TASK-027 first). A plain, given wait/check gate, marked done once that true work lands.

### TASK-011

`SoundSystem.cs`'s own `SfxClip` enum (seven true values:
`Item`/`Jump`/`Climb`/`Walk`/`Run`/`Grounded`/`Push`) does not map
one-to-one onto `Signo`'s own `SEType` (eight true values:
`Laser`/`Explosion`/`Pickup`/`Powerup`/`Jump`/`Hit`/`Blip`/`Alarm`).
Work out a true mapping between the two sets (`Push`, say, has no
plain `Signo` match today; `Explosion`/`Powerup`/`Hit`/`Blip`/
`Alarm` have no plain `SfxClip` match), given TASK-008/009 land
first.

**Given 2026-10-03, on the master's word, in `signo`'s own main record
(`docs/appendix/appendix_system_spec.md`, Part 0.19):** a bank holds a game's
sound effects in a table of their own, each entry found by its name, and which
`SfxClip` plays which entry is this game's own choice. So the mapping is made
against that table, not against the eight `SEType` values alone. Do this after
`signo`'s TASK-279 (the table and its entries); the sound of the eight effect sounds is
`signo`'s TASK-027, worked on top of it. (`TASK-076` held the same work, and was
taken in here.)

**How to check it:**

1. Each `SfxClip` names one entry of the table, written down in one place in
   this repository
2. Each entry's form is written with it: a one-shot or a loop (walking and
   running may be loops), the pitch or note it plays at, and its priority
3. A `SfxClip` that names no entry is found at load time and named in the
   fault, never silent

### TASK-012

Replace `SoundSystem.cs`'s own inner true work (today, a given
`AudioClip` played through a plain Unity `AudioSource`) with a call
through the true entry point TASK-009 built, given TASK-010/011
settle the true shape first. **The public `Play(SfxClip)`/
`Play(MusicClip)` shape must not change at all** — every game that
already calls `SoundSystem` (`stemic`, `flugi`, `tropika`) must
keep working with no change owed on its own true side.

### TASK-013

Play the true, live-built sound for real, inside `stemic` (the
first game checked), and check every `SfxClip`/`MusicClip` value
still plays true — the true, final check that closes this whole
phase, before `flugi`/`tropika` are checked the same true way.

### TASK-014

**Dropped 2026-08-21, and moved to `modio`.** This once held a plan
for a shared sensor class here, with its own full design in
`docs/sensor_spec.md` (now taken away).

Held up against what `modio` truly asks, that plan broke in three
places, all from one cause: **seeking had been cut off from
remembering.**

+ It picked things by `layer_mask`. `stemic` holds only Unity's own
  five stock layers — no Block, Ground or Player layer at all — while
  `germio` picks by name (`Like()`) through all three builds.
+ It gave back one thing only. "Find a Block not yet met" needs every
  near thing, then a choice against memory; one thing back leaves no
  second try.
+ No fading rate for that memory could be settled with seeking here
  and memory there.

The drop-off check went too. A character that walks to the same drop,
turns away, and walks back again has taken in nothing: **knowing an
edge is dangerous is remembering it.**

`germio` holds no part of it. `modio` calls Unity's own `Physics`
straight. See `modio`'s own `docs/modio_spec.md` §3.3.

### TASK-015

**Dropped 2026-08-21.** This once asked for a mark on every level
piece, so `modio` could say "I have been to that one before".

Nothing is needed. **Unity's own `GetInstanceID()` already gives every
`GameObject` a mark, and it holds while that one thing stands.**

Three other ways were weighed first, and each was dropped:

| Tried                      | Why it was dropped                                                                                                                                         |
| -------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------- |
| The object name            | Not one to a piece. Counted: `stemic`'s own `Level_1` holds 24 pieces, and three names are used twice over.                                                |
| A mark added to each piece | It would take a `MonoBehaviour`, and `Common` runs three `FixedUpdate` chains. On 24 pieces that is 72 chains, every step of the motion work, for nothing. |
| Where it stands            | Two ways of doing one job — one for things that move, one for things that do not. **One way, no exceptions.**                                              |

`GetInstanceID()` is made new when a scene is read again, and that is
right: a scene read again is a world built new, and the old pieces are
gone with it. `modio` holds the memory of a **place** apart from the
memory of a **thing**, so what is worth keeping is kept (see `modio`'s
own `docs/modio_spec.md` §4.5).

### The order these run in

TASK-016 to TASK-034 stand on their own, and may be taken in any
order. **TASK-035 and TASK-036 come last**: TASK-035 reads a whole
deed, so it cannot go green until every part before it does, and
TASK-036 holds what already stands.

Within each group, the first task reads a thing off the JSON, and the
rest lean on it:

| Group          | First    | Then                 |
| -------------- | -------- | -------------------- |
| `actor`        | TASK-016 | TASK-017 to TASK-019 |
| `update_need`  | TASK-020 | TASK-021 to TASK-023 |
| `request_deed` | TASK-024 | TASK-025 to TASK-031 |
| `$target`      | TASK-032 | TASK-033, TASK-034   |

### TASK-016

`Rule` today holds `id`, `trigger`, `condition`, `command`, `once`.
Add `actor`, a plain name, and read it off the JSON.

**Test first:** a rule with `"actor": "npc_01"` gives back `npc_01`;
a rule with none gives back empty.

### TASK-017

`Store.DispatchTrigger(string trigger_id)` and
`Bus.Publish(string signal_id)` take no actor today, so no caller can
say whose rule to fire.

Add an actor to both, able to be left out. Left out, it stands for the
world.

**Test first:** `DispatchTrigger(id, actor: "npc_01")` builds and runs.

### TASK-018

A rule with no `actor` belongs to the world, as every rule does today.
**It must fire whoever calls** — with an actor named or not.

**Test first:** a rule with no actor, called with `actor: "npc_01"`,
still fires.

### TASK-019

A rule with an `actor` belongs to that one character.

**Test first:** a rule with `actor: "npc_01"`, called with
`actor: "npc_02"`, does **not** fire. Called with `npc_01`, it does.

### TASK-020

Add `update_need` to `Command`, **as a list**:

    "update_need": [ { "key": "loneliness", "delta": -30 },
                     { "key": "separation", "delta": -40 } ]

A list even where it holds one. `modio`'s own `docs/modio_spec.md`
§5.4 sets out why: one arrival must be able to quiet two wants, or a
Need climbs with no way down.

**Test first:** a two-entry list reads back as two.

### TASK-021

`germio` knows nothing of `animo`. So the Executor does not call it;
it fires an event out of the `Store`, the same way
`request_notify` fires `NotifyRequested` today.

**Test first:** a two-entry `update_need` fires **twice**, each
carrying its own key and delta.

### TASK-022

V028: a `update_need` entry with an empty `key` names no Need at all.
**Error.**

### TASK-023

V029: a `delta` of zero moves nothing. Nothing breaks, but nothing
happens either, so it is likely a slip. **Warning**, matching V008 and
V027, which warn rather than stop.

### TASK-024

Add `request_deed` to `Command`, beside `request_transition` and
`request_notify` — all three ask for what does not finish on the spot.

Five parts: `target`, `condition`, `motion`, `until`, `command`. Full
shape in `modio`'s own `docs/modio_spec.md` §7.3.

**Test first:** all five read back off the JSON.

### TASK-025

`request_deed.command` is `germio`'s own `Command` type, held inside,
so every command there is works within a deed with nothing new added.

**Test first:** a `request_deed` holding `update_need` **and**
`record_event` reads both back.

### TASK-026

A deed that seeks nothing — standing still to rest, or calling out —
holds no `target` at all.

**Test first:** a `request_deed` with no `target` reads back with
`target` empty, and throws nothing.

### TASK-027

The Executor fires a deed out of the `Store`, the same way TASK-021
fires a need.

**Test first:** one `request_deed` fires the event once, carrying all
five parts.

### TASK-028

V030: `motion` must be one of the seven doing-states — `idle`, `walk`,
`run`, `backward`, `jump`, `abort_jump`, `stop`. Anything else names
no motion the body has. **Error.**

### TASK-029

V031: `until` holds exactly one key, out of `near`, `meets`,
`elapsed`, `while` (see §7.6 there). None, and the deed never ends;
two, and which one wins is anyone's guess. **Error.**

### TASK-030

V032: a `request_deed` inside a `request_deed` would set one stretch
of time running inside another, with no way to say which lock holds.
**Error.**

### TASK-031

V033: `target.kind` must be one of the six type marks in `Env.cs` —
`Ground`, `Block`, `Wall`, `Human`, `Item`, `Home`. Anything else
names nothing in the world. **Error.**

### TASK-032

A deed cannot name up front what it has not yet found, so `$target`
stands for it. Before the Evaluator or the Executor runs, the text is
put aside for the id the deed found.

**Test first:** `"target_id=$target"` with `g_1042` gives
`"target_id=g_1042"`.

### TASK-033

**Test first:** text holding no `$target` comes back just as it was.
So does empty text, and so does text that is not there at all.

### TASK-034

**Test first:** `"like=$target, target_id=$target"` takes the id in
both places, not the first alone.

### TASK-046

`$target` is a whole word. `$targets` is another word, and `$targe` is
not the mark at all. Big and small letters count, as they do
everywhere else in `germio`.

**Test first:** `$targets`, `$targe` and `$TARGET` all come back
untouched.

### TASK-047

A value holding the mark inside it — were one ever to — must not be
looked at a second time, or the change could run away with itself.

**Test first:** putting a value that itself holds
`$target` in place of the mark gives that value back once, and stops.

### TASK-048

`request_deed.command` holds a whole `Command`, and a `Command` holds
other things again (`set_flag`, `record_event`, and the rest). **The
mark must be reached wherever text sits inside it.**

**Test first:** a `request_deed` whose held `Command` carries
`record_event.target_id = "$target"` comes back with the id in place.

**And nowhere else:** `Rule.trigger`, `Rule.id` and `actor` name the
rule itself, never what a deed found, and are left alone.

### TASK-049

Measured 2026-08-21: a value inside
`history.count(kind=..., target_id=...)` must be an Identifier, and
`ExprLexer` reads an Identifier as `[a-zA-Z_][a-zA-Z0-9_-]*`. **It may
not start with a number.**

`GetInstanceID()` gives back a plain number, so `1042` on its own
throws at parse time. **Write it out with a letter in front:
`g_1042`.**

**Test first:** an id of 1042 is written out as `g_1042`, and
`"target_id=g_1042"` is read through with nothing thrown.

### TASK-050

**Test first:** `history.time_since(kind=met, target_id=$target) > 60`,
once put in place, runs through the Evaluator and gives back a true or
false. `$` belongs to no token kind today, so nothing else is touched.

### TASK-035

**Done 2026-08-22**, with 7 tests reading
`Tests~/ModelTests/TestData/deed_rule.json` off disk.

Both rules `modio`'s own spec sets out are read end to end: an
`Explore` that needs no act, and a `Give` that hands a thing over.
`actor`, `request_deed` with all its parts, the `Command` held inside,
and `$target` standing in three places — the condition, the `until`,
and a `record_event`.

Two things worth holding to are checked there:

+ **One arrival may quiet two wants at once.** `Give` carries two
  `update_need` entries, or `Call` would win for ever.
+ **A deed may hold three commands at once**, since the Executor runs
  a plain row of `if` checks and not a `switch`.

### TASK-036

**Test first:** every test already standing stays green — not the 13
in `ExecutorTests.cs` alone, but `CommandTests.cs` (17),
`ValidatorTests.cs` (24), `NodeTests.cs`, `ScenarioTests.cs`,
`HistoryTests.cs` and the rest. **Over 50 together.** Nothing added
here may break what stands.

### TASK-037

Some of them end in a doing that no motion covers: handing a thing
over, taking one up, putting one down, holding one up to be seen, or
caring for another. These take an `act`, written beside `motion`
(`modio`'s own `docs/modio_spec.md` §7.5).

7 of the 10 need none, so it may be left out.

**Test first:** a `request_deed` with `"act": "hand_over"` reads it
back; one with no `act` reads back empty, and throws nothing.

### TASK-038

V034: `act` must be one of `hand_over`, `take_up`, `put_down`, `show`,
`tend`. Anything else names nothing that can be done. **Error.**

Counted off against every deed the two given personas hold: `ShowFind`
takes `show`, `Tend` takes `tend`, `Give` takes `hand_over`. The other
7 take no act at all.

### TASK-039

**Dropped 2026-08-21.** This asked for a check on
`{ "reparented": ... }`, an `until` that waited on the parent-child
tie moving.

**No such `until` stands any more.** Handing a thing over is an `act`,
and an act ends on its own clock. A deed that hands something over is
watched to the point of arrival — `{ "near": 1.5 }` — and the handing
is what follows. See `modio`'s own `docs/modio_spec.md` §7.6.

### TASK-040

`Store` holds two events today: `TransitionRequested` and
`NotifyRequested`. Add `NeedRequested`, in the same shape, and a
method that fires it.

`request_notify` shows the whole road: the Executor calls
`store.RequestNotify(id)`, `Store` fires `NotifyRequested`, and
`NoticeSystem` hears it. **`update_need` takes the same road**, and
`modio` is what hears it.

**Test first:** a `update_need` holding two entries fires the event
twice, each carrying its own key and delta.

### TASK-041

The same again, for `request_deed`: add `DeedRequested`, and a method
that fires it.

**Test first:** one `request_deed` fires the event once, carrying all
five of its parts.

### TASK-042

TASK-017 adds an actor to `Bus.Publish`, able to be left out. Every
caller standing today must go on working with nothing changed.

`Despawn.cs` is one such caller
(`_game_system.Bus?.Publish("sig_despawn")`). **Find them all before
changing the shape**, and leave each as it stands.

**Test first:** a call with no actor named still fires every rule with
no actor of its own.

---

## A note on V numbers

V numbers are never used twice. **V035 was taken and then let go**
(TASK-039), and its number stays empty — a reader of an older file
should never find it meaning something new.

### TASK-043

**Done 2026-11-21, on the master's word.** The part of this task (the sums, `Scripts/SpeechSize.cs`, 11 tests) is done; the drawing is TASK-059.

`Store.NotifyRequested` shows a line for the whole screen. There is no
way to show a line over one character's head.

`super-nekokun`'s own `Enemy.cs` had one (`say()`), and used it to
show what a character had in mind: "I change direction", "I wait...",
"I hit the wall...". **A mind that cannot be seen cannot be checked by
eye**, and with `modio` driving characters, a great deal will need
checking that way.

**Split in two, 2026-08-22.** Drawing a line takes Unity; working out
how big to draw it, and whether it is worth drawing at all, does not.

| Part        | Where                        | Done?                               |
| ----------- | ---------------------------- | ----------------------------------- |
| The sums    | `Scripts/SpeechSize.cs`      | **yes** — 11 tests, no Unity at all |
| The drawing | TASK-059 below               | no                                  |

**Where it sits (not yet fixed, 2026-08-22).** `Scripts/` itself, beside
`Env.cs` and `Utils.cs` — things any part may reach for. Not `Core/`,
which holds what works on a `germio.json` (`Store`, `Executor`,
`Validator`), and `SpeechSize` knows nothing of one. **This may move
again; nothing rests on it.**

`SpeechSize` carries over `super-nekokun`'s own sums: the box and the
letters both get smaller as the reader stands further off, and neither
ever comes out at nothing. `WorthDrawing` is asked first, and asked
here where it is cheap — with 64 characters running, most lines are
not worth drawing at all.

### TASK-059

Draw the line itself: a box over one character's head, holding a few
words, sized by `SpeechSize` (TASK-043 above).

**A shape to build to (not yet fixed, 2026-08-22 — this may change).**

`germio` already holds `NoticeSystem`: it hears `NotifyRequested` off
the `Store` and puts a line on the screen, for the whole screen.
**A `SpeechSystem` would stand beside it, in the same shape**, and put
a line over one character's head instead.

|          | `NoticeSystem` (standing) | `SpeechSystem` (to build)    |
| -------- | ------------------------- | ---------------------------- |
| Hears    | `Store.NotifyRequested`   | a line asked for, by actor   |
| Shows    | one line, whole screen    | one line, over one head      |
| Sized by | the screen                | `SpeechSize`, by how far off |

Why here, and not in a game: this build is handed out as a package,
and every game taking it would otherwise write the same thing again.
Why not in `modio`: that build holds no Unity drawing at all
(`modio`'s own `docs/modio_spec.md` §3.6), and must not start.

This part takes Unity — a Canvas, a text field, a look at where the
character stands — and so cannot be checked by `dotnet test`.
**Check it by eye, in a running game.** The sums behind it are checked
already, and apart (TASK-043).

### TASK-044

Rules for the world (no `actor`) and rules for each character (an
`actor` named) sit side by side under one `Node`. With many
characters, which rule belongs to which character grows hard to see.

**Done 2026-08-22: `Grapher.RulesByActor(scenario)`**, with 7 tests.
It walks the whole tree and gives back every rule under the name it
answers to, the world's own under an empty name.

**Nothing calls it yet, and that is right.** A reader is what calls
it — a tool, a page, an editor — and none stands today. What is
owed is that a reader be built; the sorting itself is here and ready.

### TASK-045

**Dropped 2026-08-22, and moved to `modio`.** This asked for `like`
beside `target_id`, so a rule could ask after every row of a sort with
the one named.

**The rows here cannot answer it.** `HistoryEntry` holds three things
— `kind`, `target_id`, `timestamp` — while being of a sort is judged on what
Perceive hands back: the kind, how far off, how far up or down
(`modio`'s own `docs/modio_spec.md` §4.7.1). **Neither distance nor
height is written down here, and neither belongs here.**

There is a deeper reason. §4.2 of that spec sets out whose past each
side holds: this `Store` holds **the world's** past, one for the whole
game — "a rule fired", "a node was entered". `like` asks *"how did it
go for **me**, with things of this sort"*, and that is a first-person
question. **It belongs to the memory `modio` keeps for each character,
not to the world's own record.**

Nothing is added here. `history.count(kind=..., target_id=...)` stands
as it is.

### TASK-051

V007 warns where a rule holds an empty `condition`, since such a rule
fires every time its trigger comes.

**Every deed rule will hold one.** `animo` has already settled what to
do (§7.10 in `modio`'s own spec); the rule's own `condition` is for
the world, and a deed leaves it empty. Of the 10 the two given
personas hold, **8 would warn every time**, and with 64 characters
running the log would fill with warnings that mean nothing, hiding the
ones that do.

**Hold V007 back where `actor` is not empty.**

### TASK-052

V008 warns where `once` is false and the command holds `set_flag`,
since such a rule could set the same flag over and over.

**Every deed rule holds `once: false`**, and `Give` holds a `set_flag`
inside its own deed. But a deed sets that flag only where it truly
lands — once, at the end of a stretch of work — so there is no loop
at all.

**Hold V008 back where the `set_flag` sits inside a `request_deed`.**

### TASK-053

V010 warns of a command it does not know. Its list already grew once,
for `reset_flags`, `reset_counters` and `reset_inventory`.

**Add `request_deed` and `update_need`**, or every deed rule will read
as unknown.

### TASK-054

**Done 2026-08-22, and nothing had to be added.**

`Scripts/Schema/SchemaExporter.cs` builds the schema off the C# types
themselves, through NJsonSchema. **So the moment `actor`,
`update_need` and `request_deed` stood in `Data.cs`, the schema knew
them.**

10 tests in `Tests~/CoreTests/SchemaDeedTests.cs` hold it that way:
each of the three new words, each of the three new types with all its
own parts, and every word that stood before, still standing.

**One thing is owed elsewhere.** A game holding a static copy of the
schema — `stemic` keeps one at `schemas/germio.schema.json` — must
build it again. `stemic`'s own `SchemaExporterTests` holds a test for
just that (`RegenerateStaticSchemaFile`), and it is that game's own
work, not this build's.

### TASK-055

`request_deed` holds a `Command` inside it, and that Command holds
others again. Nothing in `germio` copies a `Rule` or a `Command`
deeply today, so two rules built off one another would share what
sits inside.

`animo`'s own `Data.cs` gives every model type its own `DeepCopy()`
for this reason.

**Give `Rule`, `Command` and `RequestDeed` one each.**

### TASK-056

Two things are called `condition`, and they are not the same:

| Where                    | Asks                          | Holds `$target`? |
| ------------------------ | ----------------------------- | ---------------- |
| `Rule.condition`         | should this deed begin at all | no               |
| `request_deed.condition` | which found thing to take     | **yes**          |

V009 checks a condition's types by reading it. **A deed condition
cannot be read until `$target` is put in place**, and at check time no
deed is running.

**So V009 runs on `Rule.condition` as it does today, and on a deed
condition only after a stand-in id is put in.** A well-formed
stand-in (`g_0`) is enough to check the shape.

### TASK-057

`Rule.trigger` matches either a `Zone.zone_id` or a `Bus` signal. A
Zone belongs to the world — a place a body walks into — not to any
character.

**Where a Zone fires a rule, `actor` is left empty**, so only the
world's own rules answer. A character's rules are reached through
`Bus.Publish` with an actor named, and no other way.

### TASK-058

V036: an `actor` names a persona. A slip in the name — an `O` for a
`0` — would leave a rule that fires for nobody, and nothing would say
so.

**Check every `actor` against the `agent_id` list the personas hold.**
**Error** where no persona answers to it.

**Done 2026-08-22**, with 7 tests. The names are handed in:

    Validate(scenario)                       the check does not run
    Validate(scenario, known_actors: [...])  the check runs

`germio` holds no persona of its own, so it can only check against
what it is given. **Nothing hands the names in yet**: `modio` is what
will, once it reads them off `animo.json`. Until then the check stands
ready and idle, and every caller today goes on as it was.

### TASK-060

**Done, checked on 2026-12-23.** The list of `stemic` names both files. `flugi` and `tropika` hold no such list.

Two files stand here now that did not before:

    Scripts/Core/TargetMark.cs
    Scripts/SpeechSize.cs

**A game holding this build as a copy must be told about both.**
`stemic` keeps its own list at
`game/tests/IntegrationTests/IntegrationTests.csproj`, naming every
germio file its tests read, one `Compile Include` to a line. Left out,
that project will not build at all: checked 2026-08-22, leaving
`TargetMark.cs` out gives `error CS0103: The name 'TargetMark' does
not exist in the current context`, from `Validator.cs`.

This is the whole of what a game must do for these two — no other list
names them.

### TASK-061

**Done 2026-08-22**, with 13 tests.

`docs/dsl_spec.md` §6 held a limit: a `history.*` call "does not work right when nested inside `&&`, `||` or `!`", and a writer was told
to split such a rule in two, or work the answer out ahead into a flag.

**Measured that day, the limit was wider than written.** `true && true`
gave back `false`. So did `false || true`, and `!false`. **No history
call worked inside any of the three at all** — not a corner case, but
the whole of it.

The cause was plain once looked for. `AndNode` held `_left` and
`_right` private, so `Evaluator` could not reach them; it fell back to
reading plain state alone, where a history node throws, and the throw
was caught and turned into `false`. The comment in the code said as
much: *"we can't access the private _left and _right fields"*.

**Both sides are now held open** — `AndNode.Left`, `AndNode.Right`,
`OrNode.Left`, `OrNode.Right`, `NotNode.Operand` — and history is
carried down through every one of the three, however deep.

Why it matters here: a deed may ask two things of the past at once.
`Explore` asks **not met before, and not like a fall** — two questions,
one rule. Before this, that rule gave back `false` and the deed never
began.

Nothing that stood before was touched: a history call standing alone
works as it did, and 513 tests in `stemic` are green.

### TASK-062

**Done 2026-08-22**, with 3 tests.

`Target` now takes four more words: `not_in_memory`, `not_given_to`,
`keep_from` and `new_again_after`. These are the questions a deed puts
to its own past, and they are written on the target rather than in a
`condition`.

**Three reasons, each on its own enough** (`modio`'s own
`docs/modio_spec.md` §7.4):

| Why not a condition      | Measured                                                                          |
| ------------------------ | --------------------------------------------------------------------------------- |
| read too late            | the Evaluator reads it, and it holds `$target` — known only once modio has looked |
| reads the wrong past     | `history.*` reads this `Store`, one for the whole game, not a character's own     |
| `keep_from` will not fit | it matches on kind, reach and height, and `HistoryEntry` holds none of the three  |

`condition` stands as it was, for what it was always for: gating a
deed on plain state.

### TASK-063

**Done 2026-08-23.** `germio`'s own logic had been tested from inside
`stemic` all along — `Executor`, `Evaluator`, `Store`, `Validator`, and
34 more test files, none of them named after anything `stemic` itself
wrote. **Brought home.**

| Moved to `germio`    | Count    |
| -------------------- | -------- |
| `Tests~/ModelTests/` | 11 files |
| `Tests~/CoreTests/`  | 50 files |

`stemic`'s own `IntegrationTests` went from 513 tests to 87 — what is
truly its own: `SceneClassHierarchyTests`, `NoticeSystemLevelNameTests`,
`EnvSceneConstantsTests`, and the one static-file check
(`RegenerateStaticSchemaFile`) that writes to `stemic`'s own
`schemas/` folder.

`germio` itself runs 646 tests of its own (checked 2026-11-07): 540 in `Tests~/CoreTests` and 106 in `Tests~/ConventionTests`. The 11 files of `Tests~/ModelTests/` (115 tests) are in `CoreTests.csproj` (done 2026-11-15, all pass; the test data is copied under `TestData`).

Two small fixes came with the move: `SceneLoader.cs` and three test
files were missing `using System.Collections.Generic;`, since
`stemic`'s own project turns every using on by default, and
`germio`'s own does not.

### TASK-064

**Cut into PLAN-04 on 2026-11-21, so that each task is 8 hours or less.** This task now holds `flugi` alone; `tropika` is TASK-097, and the `ShaderSetUp` question is TASK-098. **Done, once**: `flugi` opens in a real Windows Unity with no missing script and no pink shader.

**`stemic`'s own real part: done, checked live, 2026-09-13. `tropika`
and `flugi` still hold the same real gap, not yet fixed.**

**The true root cause, found live, checked against a real Windows
Unity open:** the Windows-side `.meta` files under `germio`'s own
folder had drifted well away from the ones this whole repo's own git
history holds — a real Unity open there had rewritten almost every
one of them, giving fresh guids of its own. `stemic`'s own
`Scene`/`Material` files still named the old ones, giving the
"Missing script"/pink-shader state seen across `stemic`, `tropika`,
and `flugi` all three. The macOS-form `file:` line (no drive letter)
was a real, given bug too, fixed alongside this, but never the whole
true cause on its own.

**The one, true rule found: Unity's own real, given guids — the ones
truly at work on the local Windows machine — stand as the record.
Never git's own older guids.** Where the two disagree, the fix reads
Unity's own current `.meta` files, commits those from the Windows
side itself, and updates every dependent repo (here, `stemic`) to
match — never the other way round.

**`stemic`'s own real, given fix, done and checked live:**

+ [x] `manifest.json`'s own `file:` line for `germio`/`briko`, given
      the true Windows drive-letter form (`file:C:/...`).
+ [x] Every one of `germio`'s own `.meta` files, re-committed from
      the Windows side, holding whatever fresh guid Unity itself now
      truly gives each one.
+ [x] Every `stemic` `Scene`/`Material` naming one of `germio`'s own
      shaders or scripts, updated to match those same, given guids.
+ [x] `germio`'s own new `ShaderSetUp` (an Editor tool,
      `[InitializeOnLoad]`) keeps every one of `germio`'s own
      shaders in `GraphicsSettings`' own Always Included Shaders
      list — closing a real gap where a shader reached only through
      `UsePass` could fail to import in the right order inside a
      Package.

**A real, given doubt, never settled: was `ShaderSetUp` truly owed
at all?** It was built and fixed alongside the true guid fix, given
a real, given `UsePass` failure ("All subshaders removed") seen once
in a real Console log — but that same failure was never once
checked against the true guid fix *alone*, with `ShaderSetUp` held
back. The `UsePass` failure may have been nothing but one more real
symptom of the same guid drift, closed the moment the guids
themselves were fixed — never a real, given problem of its own.
`ShaderSetUp` stays in, given it does no real harm either way, but
its own true worth here is not truly proven.

**Still real, given open work, `tropika` and `flugi` both:**

+ [ ] Fix each game's own `manifest.json` `file:` line to the true
      Windows drive-letter form.
+ [ ] Open each game once in a real Windows Unity, letting it
      re-resolve `germio`'s own shaders/scripts against whatever
      guids Unity itself now holds.
+ [ ] Update every `Scene`/`Material` in that game to match those
      same, given guids, the same true way `stemic` was fixed.
+ [ ] Commit each game's own real, given fix from its own true
      Windows checkout.

### TASK-065

**Where it stands, 2026-09-30.** `V037` itself is built, in
`Scripts/Core/Validator.cs`, with tests in
`Tests~/CoreTests/ValidatorNeedKnowledgeTests.cs`, all green. The two
holes named below are still open.

**Found true, checked live, this same session — a real, given gap
found while designing an `animo`/`Modio` bridge (see `modio`'s own
`TASKLIST.md`, TASK-021): `germio`'s own `Rule` shape lets a
`command.update_need` name any given `Need` key at all, with no
real check at all that the named `Need` truly exists in the
`Persona` the `Rule`'s own `actor` points to.**

**How this was found, kept whole as a true record:** a first, given
design drafted this whole check *inside* a new `animo`-side adapter
class, throwing loud at construction once a mismatch was found.
**This was itself caught as a real, given wrong turn, this same
session**: `animo.Engine`'s own true `Need` set is never fixed in
real code — it comes whole from a real, given `Persona.needs.values`
(`Dictionary<string, float>`), built once at construction and never
changed after. A check buried inside one running adapter instance
only ever fires once real gameplay has already begun — far too
late, the same true mistake TASK-053 already named and fixed, in
reverse.

**Real, given `V037` design, following `V036`'s own true shape:**
`germio`'s own `Validator.cs` already holds the one, true, matching
precedent: `V036` ("an actor no persona answers to"), fed a real,
given `known_actors` collection from outside, checked against every
real `Rule.actor` found, only run at all where names are truly
given.

| Piece | What it holds |
| --- | --- |
| New, given input | `known_needs`, a real map: `agent_id -> its own true set of Need names` |
| Checked against | every real `command.update_need[].key` a `Rule` holds, matched to that `Rule`'s own `actor` |
| Fires only where | `known_needs` is truly given at all (`null` by default) |
| Level | `Error`, matching `V036`'s own true level |

**Two real, given holes found in this whole plan, this same
session — neither one closed by `V037` itself:**

1. `known_actors` is fed today only from `Tests~/CoreTests/ValidatorActorTests.cs`.
   No real, given caller — no build-time `CLI`, no `stemic`-side test
   — ever passes it in outside a test. `V036` stands true in code,
   never once run against a real game's own `Rule` file. Adding
   `V037` beside it, unwired the same way, would only double the
   count of checks nobody truly calls.
2. Even a wired, given `dotnet test` check asks a real, given thing
   of whoever writes `Rule`/`Persona` `JSON` for a game: remember to
   run it. A `git` hook (the family's own true `pre-commit` shape)
   asks one thing more: `core.hooksPath` truly set, and `--no-verify`
   always stands as a real, given way round it. Neither guarantees
   a thing for anyone outside this family's own true discipline.

**The one, true home found, this same session, that asks nothing at
all of whoever writes the `JSON`:** `Unity`'s own
`AssetPostprocessor.OnPostprocessAllAssets`, firing the moment a
changed `germio.json` (or a paired `Persona` file, once one truly
exists) is saved and reimported — no command run, no hook set up, no
step remembered. `germio`'s own `Scripts/Editor/Dashboard.cs` already
reads the file, turns it into a `Scenario` object, and calls
`Validator.Validate` on it — the exact three real, given pieces this
whole plan needs, proven live.

**Done, checked live, this same session — three real, given pieces,
each proven true by its own real `dotnet test` run:**

+ [x] `V037` itself, wired into `Validator.cs` beside `V036`, carried
      through Red then Green: a Need name is checked only where a given
      `known_needs` map is truly handed in, matching `V036`'s own
      shape outright. 9 own tests, all green.
+ [x] `Validator.ValidateJSON`, holding the same three-step shape
      `Dashboard.cs` already had (read the whole file, deserialize,
      call `Validate`), held Unity-free this time so it runs with no
      Unity open at all — `Dashboard.cs`'s own shape had never once
      been tested until now. Carried through Red then Green, 3 own
      tests, one
      round of Refactor (`ValidateJson` renamed `ValidateJSON`,
      `germio`'s own naming check caught the slip). All green.
+ [x] Real, given regression checked live, both sides: `germio`'s own
      whole `CoreTests` (535 tests) and its own Convention tests (106
      tests) both green; `stemic`'s own `IntegrationTests` (104
      tests) green too.

**Real, given work still owed — the part `dotnet test` cannot ever
truly check, a real Windows Unity open the only way:**

`Dashboard.cs` fires its own real work only from a `[MenuItem]` — a
real, given manual step. **Real, given work owed:** wire the same read +
deserialize + `Validator.Validate` call into an
`AssetPostprocessor`, given `known_actors`/`known_needs` built from
whatever real `Persona` file sits beside `germio.json` (a
`Persona` file's own real path/shape is not yet settled — no game
ships one today, see `modio`'s own TASK-021), and print every real
finding straight to `Unity`'s own Console the moment the file is
saved — the same real, given feedback a `C#` compile error already
gives, asking nothing extra of anyone.

**Once checked live and truly found to work, this whole shape (an
`AssetPostprocessor` running each `DSL`'s own true validator on
every save) is to be carried, side by side, into every other `DSL`
this family holds — never `germio` alone.**

**Closed 2026-11-14.** `V037` itself is built and checked (see above). The work that was still owed is cut out into `TASK-083` and `TASK-084`.

### TASK-066

**Found true, checked live, this same session: `Tests~/PackageTests/check_package.py`
and `stemic`'s own `Tests~/PackageTests/check_manifest.py` are both
written in Python — a real, given break from this whole family's
own true language rule.**

`docs/standard/coding_standard.md` names exactly two languages for
every repo in this family: "C# in one repository, JavaScript in the
next." No line anywhere names Python as a true, given third option.
Checked live: no record at all, in `TASKLIST.md` or any doc, of why
Python was picked for these two files, or of anyone's own true
sign-off for it — every other tool here (`validate_tasklist.js`,
`basic_english_check.js`, and the rest) follows the true rule; these
two stand alone as the one, given break.

**Real, given fix owed:** rewrite both files in JavaScript (Node.js,
matching every other tool under `tools/`), holding the exact same
real checks each already runs — no check dropped, no check added,
this whole task is a language swap alone.

### TASK-067

**Where it stands, 2026-09-30.** The logic piece, `WorldNames`
(`Scripts/Core/WorldNames.cs`), is built, with 5 tests in
`Tests~/CoreTests/WorldNamesTests.cs`, all green. The thin Unity edge,
that walks the colliders at scene load, is not built.

**Why this is `germio`'s own:** `germio` names the world (`Env.cs`, the
11 type marks, read through `Like()`), and `modio` reads the world
the way `germio` names it (`modio`'s `docs/modio_spec.md` §3.4). So the
table that says *this collider is a `Ground`, and its id string is
`g_1042`* belongs here, written once, and read by whoever asks — `modio`'s
own `Runtime/` (its TASK-024) first.

**Why a table at all — found 2026-09-19, checked against Unity's own
docs:** `GameObject.name` makes a new string every time it is read, and
Unity gives no way to cache it. `Like()` reads `name`. One seeking, calling
`Like()` on 16 colliders, for 64 characters, 50 times a second, would
make over 50,000 strings a second — garbage on the hot path, the one
thing `modio` may never do (its TASK-009). So `name` is read **once per
thing, at scene load**, and never on a tick.

**Held, 2026-09-21 — the shape this table must answer to, without a
tie to `modio` at all.** `modio`'s own `Runtime` reads a name through
its own `INameSource` (`(string Kind, string ID) NameOf(int
instance_id)`, `modio`'s own `TASK-029`). `germio` holds nothing to
depend on at all (`package.json`, checked again — `{}`), so `germio`
itself never names `Modio.Core.INameSource`, nor implements it
outright. **`germio`'s own table matches that same shape, in its own
words, on its own type** — a plain method with the same true input
and the same true output, ready for a thin, given piece (not built
here, `modio`'s own true side of the line) to wrap it later, the same
way `EngineMind` wraps `animo`'s own `Engine` without `Modio` ever
naming `Animo`.

**What to build, split thin edge from logic, the same shape TASK-024
through TASK-036 already hold:**

| Piece | Holds |
| --- | --- |
| `WorldNames` (logic, no Unity at all) | a plain `Dictionary<int, (string Kind, string ID)>`. `Fill(IReadOnlyList<(int InstanceId, string Kind)> found)` builds it whole, once — held true against a repeated `InstanceId` (one `GameObject`, more than one `Collider`), by the indexer (`dict[id] = value`), never `.Add()`, so the last kind matched for that id holds, and nothing throws. **`WorldNames` itself turns each `InstanceId` into its own `ID` string (`g_<InstanceId>`) — the thin edge hands over a plain `int` and a `Kind` alone, never a string made ahead of time.** `NameOf(int instance_id)` reads it — the same true shape as `modio`'s own `INameSource`, `(string, string)`, `("", "")` where the id is not held, never thrown |
| the thin edge (Unity, not built here) | **makes a true, new `WorldNames` at every scene load — never one held over from the scene before, and never a re-`Fill` of an old one.** Walks every collider once; for each, calls `Like()` against the 11 type marks, in a fixed, given order; hands `(GetInstanceID(), matched Kind)` to the new `WorldNames`'s own `Fill` for every collider that truly matched one mark. (`WorldNames.Fill` itself still holds true against a second call, on its own — a real, given safety net, not the true, held way this is used) |

**Held, 2026-09-21 — sizing, held exact, not "plus room."** The
world is closed at scene load (checked true, below) — **so the
count found at fill time is the whole, final count, forever, until
the next scene load throws the table away.** No entry is ever added
after `Fill` runs. `Dictionary<int, (string, string)>(found.Count)`
holds the whole true count, once, with no growth ever asked of it —
the "plus room" this task once called for was never true; a closed
world needs no margin at all.

**Held, 2026-09-21 — a collider matching no true type mark.** It is
left out of `found` outright, by the thin edge, before `Fill` ever
sees it. `NameOf` on such an id, later, reads `("", "")` — the same
"not held" shape `Choice.None()` already holds in `modio`. No branch
for this case stands inside `WorldNames` itself; the thin edge's own
filter is where it is truly settled.

**How to check `WorldNames` — write these Red first, no Unity
needed at all:**

1. `Fill` with three given entries; `NameOf` on each of the three own ids reads back its own true `Kind` and `ID`, whole
2. `NameOf` on an id never handed to `Fill` reads `("", "")` — never thrown, never `null`
3. calling `Fill` a second time (a new scene load) throws away every row the first `Fill` held — `NameOf` on the first scene's own id, after the second `Fill`, reads `("", "")`
4. `Fill` with the same `InstanceId` given twice (one `GameObject`, two colliders) never throws — the last given `Kind` for that id holds
5. `NameOf`, called 10,000 times against a table `Fill` has already built — the true hot-path read, matched to §3.7's own worry — shows `GC.GetTotalAllocatedBytes` at **0**, matching `TASK-009`'s own bar. `Fill` itself runs once, at scene load, never on a tick, so its own cost is not this bar's true concern

**Things not yet settled:** where the table lives (`GameSystem`,
which already holds the `Bus` and runs at scene start, is the
natural home); whether inactive pooled things (TASK-068) are walked
at load too (they should be — Physics will not return them while
inactive, so a table row for them costs nothing).

**The title was changed on 2026-11-14.** The logic piece, `WorldNames` (`Scripts/Core/WorldNames.cs`), is built and green (5 tests, found in the code). This task now holds the thin Unity edge only.

### TASK-068

**Not needed today; needed before the first thing is made mid-play.**
`germio` and `stemic` call neither `Instantiate` nor `Destroy` at all
right now, so the world is closed at scene load and TASK-067's own table
holds. But the first game's own plan (`documents`,
`X_ファーストゲーム企画.md`) makes block-breaking with flying debris the
heart of play, and its own model `super-nekokun` makes 8 debris pieces a
block and drops them after 5 seconds — made and gone, mid-play, by the
dozen.

**`Instantiate` and `Destroy` mid-play are themselves garbage.** Every
`Instantiate` allocates and every `Destroy` leaves work for the
collector; done by the dozen, that is a frame stop. Unity's own
answer, and its own class since 2021 (`UnityEngine.Pool.ObjectPool<T>`),
is the pool: make every piece that will ever be needed at load, hidden
(`SetActive(false)`); show one when needed; hide it again when done.
Nothing made, nothing gone, no garbage.

**The pool is not enough on its own — the sizing is.** Unity's own
reference: a pool past its `maxSize` lets returned things go to the
collector, and `ObjectPool.Get()` with an empty pool calls `Instantiate`
on the spot. So the rule is the one `modio` already lives by: **measure
the peak, make that many at load, never go past it in play.** This is
the same rule as `modio`'s buffer of 16 and TASK-067's own sizing at load.

**What to build:** one pool type, given a prefab and a peak count,
that fills at load and hands out / takes back by `SetActive`. Debris
first (when block-breaking lands, `briko`'s own work), then anything
else found to be made mid-play.

**Ties to TASK-067:** pooled things exist from load, so they are in the
table from load. While hidden, Physics does not return them, so no
one seeking sees them; when shown, they are seen with a `kind` and `id`
already in place, no read of `name` needed.

### TASK-069

**Dropped.** The turn of a head is the work of `stemic`, and `Sight` (`Scripts/Sight.cs`) holds the five values. The words below say why.

**Held wrong at first, set right 2026-09-21 — see `modio`'s own
`docs/sight_checklist.md` §4.8, in that repository, for the full
turn.** This task first held that `germio` itself would turn a
thing toward what it looks at, moving `Sight.eyes` (then thought of
as `modio`'s own name for a `Transform`). That did not hold up, on
two true counts:

+ `Sight` itself moved to `germio` (§4.7), not `modio` — so
  `Sight.eyes`, if it stood at all, would be `germio`'s own name,
  never `modio`'s.
+ **The whole turn is dropped from `germio` outright.** `stemic`
  alone turns a head, through Unity's own Humanoid Look-At IK
  (`OnAnimatorIK`), since that call is only ever made on the
  `GameObject` holding the `Animator` — `Pete`, in `stemic`, never a
  `GameObject` in `germio`. `germio` cannot be the one to call it;
  there is no such call to make from outside.

**`germio`'s own true part, narrowed:** hold `Sight`'s own five
plain values (`reach`, `halfYaw`, `halfPitch`, `eyeHeight`, `eyes`)
as a `MonoBehaviour`, for `modio`'s own sight check to read. `germio`
calls no turn, here or anywhere, for a head. This task is closed —
no further build owed on `germio`'s own side. `Human.cs`'s own
`faceToFace`, written but never called, stands as it was; nothing
here asks for it.

### TASK-070

**Held, 2026-09-22 — the one true piece of `docs/npc_input_compat_checklist.md`
ready for a real, given test, no Unity needed at all.** The rest of
that checklist (opening up `mapGamepad()`, the shared UI object, the
vibration calls, the `Look` field, the `partial class` question, and
where an NPC's own five true wants first come from) still needs a
real Windows Unity open, or is not yet worked out at all — held
there, not here.

**`IButtonState`** — the one true grain `Human` itself already asks
for, and no more: a true `bool` property named `isPressed`, one
named `wasPressedThisFrame`, and one named `wasReleasedThisFrame` —
the same three true names `ButtonControl` itself already holds.

**`ComputedButtonState`** — turns one plain, given "is this held down
right now" signal into all three true answers above, checked once a
frame against its own last-held value. No Unity type stands behind
it at all. Its own true shape: `void Tick(bool held)`, called once,
and only once, every frame — reading the three properties before
`Tick` runs, or twice in one frame, both read wrong.

**Held true, found on this closer look — two real, given limits, not
yet settled:**

+ **Order matters.** `Tick` must run before `Human`'s own
  `UpdateAsObservable()` chain reads these three properties that same
  frame, or the whole frame reads one tick behind. Unity's own Script
  Execution Order must be set by hand for whatever calls `Tick` — not
  yet decided where that call itself belongs.
+ **One held value a frame, never two.** A real `ButtonControl` can,
  in principle, read both `wasPressedThisFrame` and
  `wasReleasedThisFrame` true at once (pressed and let go within one
  frame, on a real device). `ComputedButtonState` cannot — it reads
  one plain `held` value a frame, so a press and a release can never
  both read true on the same tick. Held as a known, accepted limit,
  not a bug to close.

**How to check it — write these Red first, no Unity needed at all:**

1. given `false` held, then `true` held (first true frame):
   `isPressed` true, `wasPressedThisFrame` true, `wasReleasedThisFrame` false
2. given `true` held, held again `true` a second time running:
   `isPressed` true, `wasPressedThisFrame` false (only the first true
   frame reads true)
3. given `true` held, then `false` held: `wasReleasedThisFrame` true
   that one frame, `isPressed` false
4. given `false` held, held again `false`: every one of the three
   reads false
5. `Tick` called a second time in one frame, given the same held
   value both times: the second call's own `wasPressedThisFrame`/
   `wasReleasedThisFrame` read false, even where the first call's own
   true edge just fired — held true as the known, given shape, not
   fixed as a bug
6. checked across 10,000 given frames, `GC.GetTotalAllocatedBytes`
   shows **0** — matching `TASK-009`'s own bar; a plain bool check
   against a held field makes nothing new, ever

**Settled on 2026-12-12, by the master's word.** The three names stay as Unity gives them in `ButtonControl` (`isPressed`, `wasPressedThisFrame`, `wasReleasedThisFrame`). So no game that reads the buttons has to change: 69 lines read them, in this package and in the three games. The rule of `Tests~/ConventionTests` wants PascalCase, but it does not check the members of an interface, or a member given only through one. So `ComputedButtonState` gives the three names only through `IButtonState`, and the note on `IButtonState` marks them as names from Unity. `naming_exceptions.md` is not changed. `Tick` goes into `draft_words.md`. The test of zero garbage here, and the one of `WorldNames`, count the bytes of the test's own thread alone: counted over every thread, the `WorldNames` test failed in 9 of 10 runs once these tests were in. The files of 2026-11-14 were kept only in a box that is now gone, so the work is made again from this task: `Scripts/Core/IButtonState.cs` and `Scripts/Core/ComputedButtonState.cs` (namespace `Germio.Core`), and the 6 tests in `Tests~/CoreTests/ComputedButtonStateTests.cs` (namespace `Germio.Tests.Core`). Test 6 makes 64 frames, not 10,000 (the master rule: a new test is short).

### TASK-071

**Found true, checked live 2026-09-22 — a rule can never truly serve
more than one NPC at once today, and beyond that, no NPC's own rule fires
at all yet, given by which name.**

`Store.DispatchTrigger(string trigger_id, string actor = "")`
(checked against `Store.cs` line 172) skips a rule outright the
moment `rule.actor` is set and does not match the given `actor`,
letter for letter (line 188). **Checked against `animo`'s own
`Agent.cs` line 135: `_bus?.Publish(signal_id)` is called with no
`actor` at all — every signal any `Agent` has ever fired reads as
the empty, "world's own" actor.** So a rule naming
`"place_curious_01"` has never once truly matched a real `Agent`'s
own call — not for one NPC, and surely not for many, all at once.

**Held true even once that one-line miss is closed:** `rule.actor`
still asks for one, single, given id, letter for letter. Many
`place_curious`-kind bodies, each its own true `agent_id`
(`place_curious_02`, `place_curious_03`, ...), would still need one
true copy of every rule for each one — a way of building a real game
that never truly holds up.

**What to build — held across both repository builds:**

| Change | Where |
| --- | --- |
| `public string kind_id => _composed_persona?.kind_id ?? "";` (the same true, `null`-safe shape `agent_id` already holds) | `animo`, `Agent.cs` |
| `_bus?.Publish(signal_id: signal_id, actor: agent_id, actor_kind: kind_id);` — closes the found miss above | `animo`, `Agent.cs` |
| `Bus.Publish` and `Store.DispatchTrigger` both take a new, given `actor_kind = ""` | `germio`, `Bus.cs` / `Store.cs` |
| `Rule` holds a new `actor_kind` field, the same true shape as `actor` | `germio`, `Data.cs` |
| Matching order, in `Store`: `rule.actor` set → match it alone, letter for letter, the same true way as today; `rule.actor` empty and `rule.actor_kind` set → match the given `actor_kind` instead; both empty → matches whoever calls, the same true way as today | `germio`, `Store.cs` |
| A new Validator check: a rule holding both `actor` and `actor_kind` at once is a real, given error — never let through | `germio`, `Validator.cs` |

**Held true, found on a closer look — `Validator.cs` already checks
`rule.actor` against `known_actors` (its own `V036`) and against
`known_needs` (its own `V037`), keyed by exact `agent_id`.** A rule
holding `actor_kind` instead deserves the same true care: a new
check (`V038`) naming a `kind_id` no persona truly answers to, the
same true shape `V036` already holds — held apart from this task's
own core (`SeekResolver`-shaped work is `Modio`'s; this whole table
is `germio`'s), but real, given work still owed within it.

**How to check it — write these Red first:**

1. a rule holding `actor_kind` (`actor` left empty) fires true when
   `DispatchTrigger`'s own `actor_kind` argument matches, whatever the
   given `actor` string itself reads
2. two given agents, different `actor` strings, the same
   `actor_kind`, both fire the one true, shared rule — the real proof
   this closes the found gap
3. a rule holding `actor` alone still fires only for that one given
   id, letter for letter — unchanged from today, checked again so
   this task never breaks it
4. a rule holding neither `actor` nor `actor_kind` still fires for
   whoever calls — unchanged from today, checked again the same true
   way
5. a rule holding both `actor` and `actor_kind` at once is caught by
   the new Validator check, and by that check alone
6. a rule holding `actor_kind` naming a `kind_id` no known persona
   answers to is caught by the new `V038`, the same true shape `V036`
   already holds for `actor`

### TASK-072

**Found true, checked live 2026-09-22 — `Until` is checked for shape
alone (`Validator.cs` line 557 on), never for whether it truly holds.
No line anywhere in this family reads a running deed's own
`Until` against the real world and says Done, Failed, or still
running.** Given `TASK-038` and `TASK-071` both land, an NPC would
truly start toward a real target — and then walk on forever, its
own `Until` never once asked.

**`UntilLogic`** — one real check, held apart from Unity outright
(no `Time.time`, no `Transform`, no `Collider` read inside it at
all; every real-world number it needs is handed in, not read by
itself). **Held true, matched on purpose to `Modio`'s own `DeedEnd`
(`Modio.Core.Deed.cs`, its own four true words: `Running`, `Done`,
`Failed`, `Dropped`) — `germio` holds no tie to `Modio` at all
(`package.json`, checked again — `{}`), so `UntilLogic` reads back
its own true words alone, never `Modio`'s own type. `Dropped` is
never this piece's own word to give — that word belongs to whatever
calls `UntilLogic`, given a Behavior or a Node truly changed, not to
a check against `Until` at all.** Given this, `UntilLogic` reads
back one of three true words alone: `Running`, `Done`, `Failed`.

+ given `Until.elapsed` is set: Done once how far `now` sits past the deed's own
  given start time reads at or past it
+ given `Until.near` is set: Done once a given real distance to the
  target reads at or under it
+ given `Until.meets` is set: Done once a given real touch flag
  reads true
+ given `Until.@while` is set: **Failed**, never Done, once a given
  real state flag reads false (its own written words: "a deed ending
  this way ends Failed, never Done")
+ exactly one of the four is ever true at once (`Validator`'s own
  V-check already holds this true); `UntilLogic` itself trusts that,
  and reads whichever one is truly given

**What still stands apart, not built here, needs a real Windows
Unity open:** the thin edge that measures a real distance, a real
touch, and hands `now` in each tick — and, once `UntilLogic` reads
Done, calls the true, whole put-in-place (`TASK-038`'s own still-open
question) and fires the deed's own inner `command`.

**How to check it — write these Red first, no Unity needed at all:**

1. `Until.elapsed` set to `5`; given `now` at `4` reads `Running`;
   given `now` at `5` reads Done
2. `Until.near` set to `1.5`; given a distance of `2.0` reads still
   running; given `1.5` itself, or under it, reads Done
3. `Until.meets` set (holds `$target`); given the touch flag `false`
   reads `Running`; given `true` reads Done
4. `Until.@while` set; given the state flag `true` reads still
   running; given `false` reads **Failed**, never Done
5. checked across 10,000 given ticks, `GC.GetTotalAllocatedBytes`
   shows **0** — matching `TASK-009`'s own bar; a plain number and
   flag check makes nothing new, ever

### TASK-073

**Found true, checked live 2026-09-22 — `TargetMark.PutInPlaceOn`
covers a `Command`'s own fields alone.** `RequestDeed`'s own
`condition` and `Until.meets` can hold `$target` too (`RequestDeed`'s
own written words say so outright), yet `PutInPlaceOn` never touches
either. `TargetMark.PutInPlace` (the plain, one-string form) can put
either right, but the only true caller of it at all, in this whole
family, is `Validator.cs` line 613 — on `condition` alone, at design
time, never a real run.

**`PutInPlaceOnDeed`** — one plain, static method, held beside
`PutInPlaceOn` in the same file, its own true shape:
`static void PutInPlaceOnDeed(RequestDeed? deed, string id)`.

Given a `RequestDeed`, puts the given id in place through its own
`condition`, its own `Until.meets` (where `Until` itself is not
`null`), and its own `command` (through the already-built
`PutInPlaceOn`) — all three, in one true call. A `null` deed does
nothing at all, the same true shape `PutInPlaceOn` itself already
holds.

**How to check it — write these Red first:**

1. a `RequestDeed` holding `$target` in its own `condition` alone:
   `PutInPlaceOnDeed` puts the given id in place there, true
2. a `RequestDeed` holding `$target` in its own `Until.meets` alone:
   the same, true, there
3. a `RequestDeed` holding `$target` in all three places at once
   (`condition`, `Until.meets`, and inside its own `command`): all
   three read the given id, true, after one true call
4. a `RequestDeed` whose own `until` is `null`: nothing thrown, and
   `condition`/`command` still put in place true
5. a `null` `RequestDeed`: nothing thrown, nothing done

### TASK-074

**Found true, checked live 2026-09-22 — walking through given plays, one after another,
turned up a deeper hole than `TASK-071` alone can close.** `Store`
itself is one single, given whole for a whole level (`GameSystem.cs`
line 179, `new Store(...)`, called once) — every `Agent` shares the
one true `_snapshot.history`. **Checked against `Data.cs`:
`HistoryEntry` holds `kind`, `target_id`, and `timestamp` — never an
actor at all.**

This breaks two true things, once more than one NPC of a kind stands
at once (`TASK-071`'s own whole point):

+ `rule.once`'s own guard (`Store.cs` line 215,
  `RecordHistoryEvent(kind: "rule_fire", target_id: rule.id)`) is
  checked with no actor at all. The first `wanderer`-kind body to
  fire a shared rule writes the one true entry every other
  `wanderer` body then reads as already true — the rule never fires
  for a second one, ever again, in that whole session.
+ `history.time_since(kind=..., target_id=...)` and
  `history.count(...)` (`Evaluator.cs`, checked against
  `evaluateHistoryCount`/`evaluateHistoryTimeSince` and the rest)
  read every true entry in the whole history, with no actor split at
  all — checked against the real, given `rule_explore` (held in
  `Tests~/ModelTests/TestData/deed_rule.json`), whose own
  `request_deed.condition` reads
  `history.time_since(kind=met, target_id=$target) > 60`. One body's
  own true meeting would read as every other body's own meeting too.

**What to build — one true field, threaded through what already
stands, held apart from Unity outright:**

+ `HistoryEntry` holds a new `actor` field, the same true shape
  `Rule.actor` already holds — empty where a "world" event, given
  where one true `Agent`'s own call made it
+ `RecordHistoryEvent(string kind, string target_id, string actor = "")`
  — one new, given field, passed straight through to the entry it
  makes
+ `DispatchTrigger`'s own call to it (`Store.cs` line 215) hands its
  own `actor` argument straight through
+ **Found true, checked live: a second true path to `RecordHistoryEvent`
  exists, and drops `actor` outright today.** `DispatchTrigger` calls
  `Executor.Execute(command: rule.command, store: this)` (`Store.cs`
  line 212) with no `actor` at all; `Execute` itself
  (`Executor.cs` line 28) holds no `actor` parameter, yet calls
  `store.RecordHistoryEvent(...)` on its own (`record_event`
  commands, line 97) — this call, too, must carry `actor`, or a
  `record_event` fired once a deed itself is truly Done never
  tags who it truly belongs to. `Executor.Execute` itself needs a
  new, given `actor = ""`, threaded from `DispatchTrigger`'s own call
  straight through to its own inner call
+ the `once`-guard itself: where `rule.actor` or `rule.actor_kind` is
  given (this rule is one true NPC's own, or one true kind's own),
  the guard reads true only where a past entry's own `actor` matches
  too; where both are empty (a true "world" rule), the guard reads
  the same true way it does today — the same for anyone, once for the whole
  level, forever
+ `evaluateHistoryCount`/`Has`/`Last`/`TimeSince` each take a new,
  given `for_actor` (empty by default): given, they read only the
  entries whose own `actor` matches; empty, they read every entry,
  the same true way they do today — a true "world" check never
  breaks
+ **`Store.DeedRequested` itself gains the same true `actor` its own
  `RequestDeedStart` now truly carries** —
  `event Action<RequestDeed, string>? DeedRequested;`, so whatever
  listens (a new task, not built here) may know whose own deed this
  is, not only what it asks for

**Held true — zero garbage stands as it was.** Every one of these
reads a `List<HistoryEntry>` already made, and checks a plain string
against a plain string — no new list, no new string, on any one of
these calls. Adding the one true field changes nothing about this.

**How to check it — write these Red first:**

1. two given entries, different `actor` strings, the same `kind` and
   `target_id`: `history.count(kind=..., target_id=...)`, given no
   `for_actor` at all, still reads `2` — a true "world" count never
   breaks
2. the same two entries, `for_actor` given as one of the two: reads
   `1` — only that one body's own true entry counts
3. a rule holding `actor_kind` (`TASK-071`), fired true once by one
   given body: a second given body, the same `actor_kind`, different
   `agent_id`, still finds the `once`-guard open — the real proof
   this closes the found hole
4. a rule holding neither `actor` nor `actor_kind` (a true "world"
   rule), fired once: fires no more, for anyone at all — unchanged
   from today, checked again so this task never breaks it
5. a `command` holding `record_event`, given through
   `Executor.Execute` with a real, given `actor`: the entry it makes
   holds that same `actor` — the proof `Execute`'s own new parameter
   truly reaches all the way through
6. checked across 10,000 given calls to `evaluateHistoryTimeSince`,
   against a fixed, given history of 100 entries, `GC.GetTotalAllocatedBytes`
   shows **0** — matching `TASK-009`'s own bar; reading a given list
   and comparing given strings makes nothing new, ever

**Held as an idea alone, not a true task — a third true way to
split memory, beside "world" and "one body's own": a whole kind's
own shared memory (every `wanderer`-kind body knows what any one of
them found). Not designed, not given a task number. Held here so it
is not lost.**

**Read on 2026-11-14.** It cannot start yet. Test 3 needs `actor_kind` of `TASK-071`, and the `actor` of `DeedRequested` needs `RequestDeedStart` of `TASK-073`: neither is in the code. The task also does not say who gives `for_actor` to the history functions of `Evaluator`. The master decides that before the tests are written.

### TASK-075

**Found true, checked live 2026-09-22, while walking through given
plays for `TASK-039` — a rule's own top-level `condition` cannot
read `history.*` at all today, given no tie at all to `actor` or
`actor_kind`.** `Store.cs` line 207 calls
`Evaluator.Evaluate(condition: rule.condition, state: _scenario.initial_state)`
— the two-given-argument true form, which itself calls the
three-given-argument true form with `history: null` (`Evaluator.cs`
line 32). The history-aware branch never once runs for a rule's own
top-level `condition` — only `request_deed`'s own `condition`, once
evaluated per candidate (`TASK-038`'s own split-apart question),
ever truly sees a real history at all.

**What to build:** `Store.cs` line 207 hands its own true
`_snapshot?.history` through, the same true way `RecordHistoryEvent`
already reads it; and where `rule.actor` or `rule.actor_kind` is
given (this rule is one true NPC's own, or one true kind's own), the
call hands the firing `actor` through too (`TASK-074`'s own new
`for_actor`), so a rule's own `history.count`/`time_since` reads only
that one body's own true entries — the same true way
`request_deed`'s own `condition` will one day hold too.

**How to check it — write these Red first:**

1. a rule holding `history.count(...)` in its own top-level
   `condition`, given a real, matching history entry: reads true —
   unchanged from being unable to read it at all today
2. the same rule, given `rule.actor` set, and two given history
   entries — one this rule's own actor made, one another body's own
   — reads true only where the one true entry made by this rule's
   own actor is counted, the other left out
3. a rule holding neither `actor` nor `actor_kind` (a true "world"
   rule): its own `history.count(...)` reads every true entry, the
   same true way it would with no actor scope at all

### TASK-076

**Settled 2026-10-03: taken in by `TASK-011`, which held the same work (the mapping of `SfxClip` to the sound effect entries); its text now carries the checks written here. Held below as history.**

**Given 2026-10-03, on the master's word, in `signo`'s own main record
(`docs/appendix/appendix_system_spec.md`, Part 0.19):** a bank holds a game's
sound effects in a table of their own, each entry found by its name, and which
`SfxClip` plays which entry is this game's own choice. Today `SoundSystem` holds
seven `SfxClip` values (`Item`, `Jump`, `Climb`, `Walk`, `Run`, `Grounded`,
`Push`; `Scripts/Systems/SoundSystem.cs`), and `signo` holds eight `SEType`
sounds made ready; how they match is not yet settled. Do this after `signo`'s TASK-279
(the table and its entries).

**How to check it:**

1. Each `SfxClip` names one entry of the table, written down in one place in
   this repository
2. Each entry's form is written with it: a one-shot or a loop (walking and
   running may be loops), the pitch or note it plays at, and its priority
3. A `SfxClip` that names no entry is found at load time and named in the
   fault, never silent

### TASK-077

**Done on 2026-12-23.** The check lets each paper of this task through, with no word put in any word list.

Cut out of the old TASK-006 on 2026-11-14, so that each task is 8 hours or less. `docs/scene_code_sync_spec.md` (48) does not pass the Basic English check (the number is of words not allowed, counted 2026-11-14). The rule of the master: a word that has a simple word to take its place is replaced; only a word that no simple word can take the place of goes into `draft_words.md`, and no hard word goes there. The word lists in the `vocabulary` folder are not changed by these tasks. **Done, once**: `tools/basic_english_cli.js` gives no error on each of these files, and the commit hook takes them.

### TASK-078

**Done on 2026-12-23.** The check lets each paper of this task through, with no word put in any word list.

Cut out of the old TASK-006 on 2026-11-14, so that each task is 8 hours or less. `overview_EN.md` (37), `docs/security_spec.md` (36) do not pass the Basic English check (the number is of words not allowed, counted 2026-11-14). The rule of the master: a word that has a simple word to take its place is replaced; only a word that no simple word can take the place of goes into `draft_words.md`, and no hard word goes there. The word lists in the `vocabulary` folder are not changed by these tasks. **Done, once**: `tools/basic_english_cli.js` gives no error on each of these files, and the commit hook takes them.

### TASK-079

**Done on 2026-12-23.** The check lets each paper of this task through, with no word put in any word list.

Cut out of the old TASK-006 on 2026-11-14, so that each task is 8 hours or less. `docs/llm_design_spec.md` (30), `docs/llm_workflow_guide.md` (28) do not pass the Basic English check (the number is of words not allowed, counted 2026-11-14). The rule of the master: a word that has a simple word to take its place is replaced; only a word that no simple word can take the place of goes into `draft_words.md`, and no hard word goes there. The word lists in the `vocabulary` folder are not changed by these tasks. **Done, once**: `tools/basic_english_cli.js` gives no error on each of these files, and the commit hook takes them.

### TASK-080

**Done on 2026-12-23.** The check lets each paper of this task through, with no word put in any word list.

Cut out of the old TASK-006 on 2026-11-14, so that each task is 8 hours or less. `docs/save_data_spec.md` (19), `docs/mcp_spec.md` (14), `docs/naming_spec.md` (12) do not pass the Basic English check (the number is of words not allowed, counted 2026-11-14). The rule of the master: a word that has a simple word to take its place is replaced; only a word that no simple word can take the place of goes into `draft_words.md`, and no hard word goes there. The word lists in the `vocabulary` folder are not changed by these tasks. **Done, once**: `tools/basic_english_cli.js` gives no error on each of these files, and the commit hook takes them.

### TASK-081

Cut out of TASK-003 on 2026-11-14, so that each task is 8 hours or less. Everything in TASK-003 was checked by test code alone, never inside Unity. This is the master own next step, on the real Windows 11 build. **Done, once**: the master has run the `flugi` fix in a real Unity build on Windows 11, and the level-clear words show in it as TASK-003 describes.

### TASK-082

Cut out of TASK-003 on 2026-11-14. Nothing stops a `Rule` from using `request_notify` and `record_event` to say the same thing twice, in two spots. **Done, once**: either a `Validator` check refuses the second use (its own `V` number, with a Red test first), or the master decides to hold the risk as it is, and the answer is written here.

### TASK-083

Cut out of TASK-065 on 2026-11-14. Today `Dashboard.cs` runs the check only from a `[MenuItem]`, a manual step. Wire the same read, deserialize, and `Validator.Validate` call into an `AssetPostprocessor`, with `known_actors` and `known_needs` built from the `Persona` file beside `germio.json` (that file path and shape are not yet settled; no game ships one today, see `modio` TASK-021), and show every problem it finds in the Unity Console when the file is saved. A real Windows Unity open is the only way to check it. **Done, once**: saving `germio.json` in a real Unity open shows the problems it finds in the Console.

### TASK-084

**Cut into PLAN-05 on 2026-11-21, so that each task is 8 hours or less.** This task now holds the first look alone: which other `DSL` of the family has a validator to run on save. One task for each `DSL` found is put in after this. **Done, once**: the list of those `DSL` is written here.

Cut out of TASK-065 on 2026-11-14. It starts only after `TASK-083` is checked live and works. **Done, once**: each other `DSL` of the family runs its own validator on every save, by the same shape.

### TASK-085

Cut out of TASK-001 on 2026-11-21, so that each task is 8 hours or less. See TASK-001 for the whole design. Point 2 of the design: each Node with a scene name has a part built from `Scene` in that scene, and its `[GermioSceneHandler]` id is the same as the Node id. **Done, once**: the tool reports a scene Node with no such part, or with an id that is not the same.

### TASK-086

Cut out of TASK-001 on 2026-11-21, so that each task is 8 hours or less. See TASK-001 for the whole design. Point 3 of the design: each scene name in a `Scenario` is the name of a real `.unity` file, letter for letter, and is in the scene list of the Build Profile in use. **Done, once**: the tool reports a scene name with no file of that name, or not in the build list.

### TASK-087

Cut out of TASK-001 on 2026-11-21, so that each task is 8 hours or less. See TASK-001 for the whole design. The report: one clear list of every error that TASK-001, TASK-085, and TASK-086 find. **Done, once**: one run of the tool gives every error found, in one report.

### TASK-088

Cut out of TASK-001 on 2026-11-21, so that each task is 8 hours or less. See TASK-001 for the whole design. The fix, when wanted: put in the objects and parts that are not there, and put the scene in the build list; a name that does not match is pointed out, not changed. **Done, once**: after the fix, a second run of the tool reports no error for what it put right.

### TASK-089

Cut out of TASK-002 on 2026-11-21, so that each task is 8 hours or less. See TASK-002 for the whole design. Point 1 of the 15: `Executor.Execute` runs a `Command` all at one time today, with no way to hold a step waiting across many frames. It starts only after TASK-002 is settled. **Done, once**: a step waits its given time across frames, by the settled shape.

### TASK-090

Cut out of TASK-002 on 2026-11-21, so that each task is 8 hours or less. See TASK-002 for the whole design. A new `Store` event for each step of a line, by the shape TASK-002 settles. **Done, once**: each step of a line gives one `Store` event, at its time.

### TASK-091

Cut out of TASK-002 on 2026-11-21, so that each task is 8 hours or less. See TASK-002 for the whole design. New `Validator` rules for a line (a missing `event`, a broken `params`, and the rest that TASK-002 settles). **Done, once**: each rule has its own `V` number and a Red test first.

### TASK-092

Cut out of TASK-002 on 2026-11-21, so that each task is 8 hours or less. See TASK-002 for the whole design. The game side part that hears each named step and sends it on to real code (point 13 of the 15). **Done, once**: in a game, each named step of a line reaches the code that the game gives it.

### TASK-093

Cut out of TASK-007 on 2026-11-21, so that each task is 8 hours or less. See TASK-007 for the whole design. Section 5 (lines 430 to 933). **Done, once**: each part of section 5 is marked done, still open, or no longer wanted.

### TASK-094

Cut out of TASK-007 on 2026-11-21, so that each task is 8 hours or less. See TASK-007 for the whole design. Section 6 (lines 934 to 1367). **Done, once**: each part of section 6 is marked done, still open, or no longer wanted.

### TASK-095

Cut out of TASK-007 on 2026-11-21, so that each task is 8 hours or less. See TASK-007 for the whole design. Sections 7 and 8 (lines 1368 to 1778). **Done, once**: each part of sections 7 and 8 is marked done, still open, or no longer wanted.

### TASK-096

Cut out of TASK-007 on 2026-11-21, so that each task is 8 hours or less. See TASK-007 for the whole design. Sections 9 to 14 (lines 1779 to 2325). **Done, once**: each part of sections 9 to 14 is marked done, still open, or no longer wanted.

### TASK-097

Cut out of TASK-064 on 2026-11-21, so that each task is 8 hours or less. See TASK-064 for the whole design. The same fix as the one done for `stemic`, in `tropika`. **Done, once**: `tropika` opens in a real Windows Unity with no missing script and no pink shader.

### TASK-098

Cut out of TASK-064 on 2026-11-21, so that each task is 8 hours or less. See TASK-064 for the whole design. The question TASK-064 left open: was `ShaderSetUp` truly needed, or was the `UsePass` failure only one more sign of the guid drift? Check it with the guids right and `ShaderSetUp` taken out. **Done, once**: the answer is written here, and `ShaderSetUp` is kept or taken out by it.

### TASK-099

Put in on 2026-11-21, before TASK-059: the shape of the drawing is not yet fixed (TASK-059 says it may change). The master settles the shape first. **Done, once**: the shape TASK-059 builds to is settled and written in TASK-059.

### TASK-100

Put in on 2026-12-12, by the master's word (GO, test first). It is the next step after `TASK-070`, and the one way in for both a played back game and an NPC: `InputMapper` reads every button through `IButtonState`, so a button may come from a real device or from a set worked out in code. With no set given, the game plays the same as before, to the frame.

**What is made:**

| No. | Part | Where | What it is |
| --- | --- | --- | --- |
| 1 | `ButtonSet` | `Scripts/Core/ButtonSet.cs`, namespace `Germio.Core` | Holds one `ComputedButtonState` for each of the 19 buttons of `InputMapper`, made once. `NAMES` holds their names in the order of the fields: `a`, `b`, `x`, `y`, `up`, `down`, `left`, `right`, `left1`, `right1`, `left2`, `right2`, `right_stick_up`, `right_stick_down`, `right_stick_left`, `right_stick_right`, `right_stick`, `start`, `select`. The place of a name is its bit. `IndexOf(string name)` gives back that place, or `-1`. `Count` is `19`. `Of(int index)` gives back the same `IButtonState` every time. `Tick(int held)` gives bit `n` of `held` to the button at place `n`, for all 19, once a frame. Bits over `18` are not read. The names are plain strings, not an `enum`: the naming rule does not take the one-letter names `A` and `B` |
| 2 | `ControlButtonState` | `Scripts/ControlButtonState.cs`, namespace `Germio` | Holds one Unity `ButtonControl`. `Point(ButtonControl control)` changes which one. The three names of `IButtonState` read the held control at the time they are asked, and keep nothing |
| 3 | `InputMapper` | `Scripts/InputMapper.cs` | The 19 fields are of type `IButtonState`. It holds one `ControlButtonState` for each. `UseButtonSet(ButtonSet? set)` points every field at the set, or back at the devices when `set` is `null` |

**Decision table of `InputMapper`, each frame:**

| No. | Set given | `mapGamepad()` | The 19 fields read | `VController` | Phone shake |
| --- | --- | --- | --- | --- | --- |
| 1 | none | runs as before, but points each `ControlButtonState` in place of putting a device control into a field | the devices, at the time asked | shown or hidden as before | as before |
| 2 | a set | does nothing | the set | not touched | none |

Whoever gives the set calls its `Tick` once a frame, before anything reads it. `InputMapper` never calls `Tick`.

**Edge cases:**

| No. | Case | What happens |
| --- | --- | --- |
| 1 | A field is read before `Start` | It is `null`, the same as before |
| 2 | No device control is there (`Gamepad.current` is `null`) | The same error at the same line as before; `ControlButtonState` adds no guard (put right in `mapGamepad()` by `TASK-112`) |
| 3 | `UseButtonSet(null)` before any set was given | The fields point at the devices, the same as after `Start` |
| 4 | `Tick` given a bit over `18` | That bit is not read; the 19 buttons read their own bits |
| 5 | Three parts of one scene (`Scene`, `CameraSystem`, `Human`) are given the same set | All three read the same 19 buttons |

**How to check it — write these Red first, in `Tests~/CoreTests/ButtonSetTests.cs` and `Tests~/CoreTests/InputMapperSourceTests.cs` (namespace `Germio.Tests.Core`), no Unity needed at all:**

1. `Tick` given the bit of `up` on a new set: the button `up` reads `isPressed` and `wasPressedThisFrame` true; the button `down` reads all three false
2. the same `held` given twice: the button `up` reads `wasPressedThisFrame` false the second time, `isPressed` still true
3. `Tick` with the bit of `up`, then `Tick(held: 0)`: the button `up` reads `wasReleasedThisFrame` true
4. `Count` is `19`; the 19 names are all different; `IndexOf` gives `0` for `a`, `4` for `up`, `18` for `select`, and `-1` for `nothing`
5. `Tick` given bit `19` and the bit of `a`: no error; the button `a` reads `isPressed` true, and no other button is held
6. `Of` called twice for one name gives back the same object; 64 frames of `Tick` and reads make **0** bytes (the bytes of the test's own thread)
7. the text of `Scripts/InputMapper.cs` holds no field of type `ButtonControl`, and its 19 fields are declared as `IButtonState`
8. the text of `Scripts/InputMapper.cs` holds no line that puts a value into one of the 19 fields inside `mapGamepad()`, and holds `public void UseButtonSet(ButtonSet? set)`

**Then, on the PC, through the editor tools:** `stemic` builds with no error in the console, and the same keys as the test of 2026-12-12 (`V` twice, the keys `Up`, `Right` and `Z`) give the same lines in the console as before.

**Made on 2026-12-12.** The 8 tests failed first (the 6 of `ButtonSet` with an empty body, the 2 of the text with the old `InputMapper`), then all 669 of `CoreTests` passed, 5 runs out of 5, and the 106 of `ConventionTests` passed. A check by a program put the 46 lines of `mapGamepad()` side by side, before and after: each button gets the same device control as before, in the same order. `InputMapper.cs` and `ControlButtonState.cs` were built with C# 9 against small parts made to take the place of the Unity types, as was the old `InputMapper.cs`. The check in a real Unity on the PC is still to be done.

**Taken back, then put back, on 2026-12-12.** In a real run of `stemic`, no key reached the game, so the change was taken back. The old code did the same, so the change was not the cause. The console of the editor had the cause: `Joystick connected ("Controller (8BitDo Ultimate 2C Wireless Controller)")`. While a game pad is joined, `InputMapper` reads the pad and not the keys (the same before and after this task). With the pad off, the keys `V` and `Right` worked again, and the change was put back. A test must read the whole console first, and must not clear it before that.

### TASK-101

Put in on 2026-12-12, by the master's word ("go on with the work that can be done while out"). The master plays a level once; the game keeps which of the 19 buttons were held, frame by frame; later the same play is given back to the game through `ButtonSet` (`TASK-100`), so it goes the same way every time. This task makes only the parts that need no Unity: the shape of the file, the check of it, the giving back frame by frame, and the writing. The part in Unity (the time of one frame fixed at the step of `FixedUpdate`, and the part in the scene that runs it) is a task of its own, later.

**The file** (a plain JSON text, kept by the game at `Assets/StreamingAssets/plays/<name>.json`):

    {
      "schema_version": 1,
      "scene": "Level_1",
      "frame_seconds": 0.02,
      "runs": [
        { "frames": 50,  "held": [] },
        { "frames": 120, "held": ["up", "y"] }
      ]
    }

A run is a number of frames, one after the other, with the same buttons held. The names are those of `ButtonSet.NAMES`.

**What is made, in `Scripts/Core/` (namespace `Germio.Core`):**

| No. | Part | What it is |
| --- | --- | --- |
| 1 | `PlayRecord`, `PlayRun` | The data of the file. `PlayRecord`: `schema_version` (a whole number), `scene` (a string), `frame_seconds` (a number), `runs` (a list of `PlayRun`). `PlayRun`: `frames` (a whole number), `held` (a list of strings) |
| 2 | `PlayRecordReader.Read(string json)` | Gives back a `PlayRecordCheck`: `Record` (`PlayRecord?`, given only when there is no error) and `Errors` (a list of strings, each one starting with its mark below, and then what is wrong) |
| 3 | `PlayRecordPlayer` | Made from a good `PlayRecord`. `Next(out int held)` gives the held value of the next frame (bit `n` is the button at place `n` of `ButtonSet.NAMES`) and gives back `true`; after the last frame it gives `held = 0` and gives back `false`. `Frame` is the number of frames given so far. `FrameCount` is the number of all frames. The held value of each run is worked out once, when it is made |
| 4 | `PlayRecordWriter` | `Add(int held)` takes one frame. Frames with the same value, one after the other, go into one run. `ToJSON(string scene, double frame_seconds)` gives the text of the file, with the names in the order of `ButtonSet.NAMES` |

**Marks of the check (the first error found in the order below; every one is a `const string` of `PlayRecordReader`, named by words, as the naming rule does not take a name like `P001`):**

| No. | Mark | When |
| --- | --- | --- |
| 1 | `P001` (`NOT_JSON`) | The text is not JSON, or not a JSON object |
| 2 | `P002` (`WRONG_SHAPE`) | `schema_version` is not `1` |
| 3 | `P003` (`NO_SCENE`) | `scene` is not there, or is empty |
| 4 | `P004` (`NO_FRAME_TIME`) | `frame_seconds` is not there, or is `0` or less |
| 5 | `P005` (`NO_RUN`) | `runs` is not there, or has no run |
| 6 | `P006` (`RUN_TOO_SHORT`) | A run has `frames` under `1` (the error names the place of the run) |
| 7 | `P007` (`NO_SUCH_BUTTON`) | A run holds a name that `ButtonSet.IndexOf` does not know |
| 8 | `P008` (`BUTTON_TWO_TIMES`) | A run holds one name two times |

**How to check it — write these Red first, in `Tests~/CoreTests/PlayRecordTests.cs` (namespace `Germio.Tests.Core`):**

1. the file above: no error; `scene` is `Level_1`, `frame_seconds` is `0.02`, 2 runs, the second holds `up` and `y`
2. the text `not json`: one error, starting with `P001`
3. `schema_version` `2`: `P002`
4. `scene` `""`: `P003`
5. `frame_seconds` `0`: `P004`
6. `runs` `[]`: `P005`
7. the second run with `frames` `0`: `P006`, and the error holds `runs[1]`
8. a run holding `jump`: `P007`, and the error holds `jump`
9. a run holding `up` two times: `P008`
10. `PlayRecordPlayer` of runs (2 frames, nothing held) and (3 frames, `up` and `y`): `Next` gives `0`, `0`, then three times the bit of `up` with the bit of `y`, all `true`; then `false` with `0`; `FrameCount` is `5`, and `Frame` is `5` at the end
11. 64 frames of `Next` over one run of 100 frames make **0** bytes (the bytes of the test's own thread)
12. `PlayRecordWriter`: `Add` three times `0`, then two times the bit of `up`; `ToJSON("Level_1", 0.02)` read by `PlayRecordReader.Read` gives no error and two runs: (3 frames, nothing held) and (2 frames, `up`)
13. `PlayRecordWriter` with no frame: `ToJSON` read back gives `P005` (a play with no frame is not a play)

**Made on 2026-12-12.** The 13 tests failed first, with the bodies empty, then all 682 of `CoreTests` passed, and the 106 of `ConventionTests` passed. The part in Unity is still to be made.

### TASK-102

Put in on 2026-12-12, on the master's word ("go on with what I would say, and keep the true aim in mind"). The true aim: an LLM, from the chat, makes the levels of a game on `germio` by itself. For that, it needs to know, as numbers, how the master sees the ground in 3D and where the master jumps and turns. `TASK-101` and this task keep a play of the master and give it back the same way every time (step A), and take out the picture and the numbers at each moment of choice (step B). Step C (a new level checked by keys an LLM writes from what step B found) is laid out once step B has numbers.

**Settled on the same day, by the master's word (each one as the chat put it first):**

| No. | Point | Settled |
| --- | --- | --- |
| 1 | `InputMapper` while a game pad is joined | Stays as it is: it reads the pad, not the keys |
| 2 | The files of the records | Go into the repository of the game (`stemic`), at `Assets/StreamingAssets/plays/` |
| 3 | How many plays | `Level_1`, three times, first; more once the numbers are seen |
| 4 | When pictures are taken | 60 frames, 30 frames and 0 frames before each moment of choice |

**A fix of the first idea:** a frame is fixed at `1 / Env.FPS` seconds (`1/120`), not at the step of `FixedUpdate` (`0.02`). `GameSystem` sets `Application.targetFrameRate` to `Env.FPS`, and `Human` reads its height of 9 frames before (`isUpOrDown`, `isDown`), so a frame of another length would change the play. To give back a play the same way, only a frame of one fixed length is needed.

**What is made, in `Scripts/Core/` (namespace `Germio.Core`):**

| No. | Part | What it is |
| --- | --- | --- |
| 1 | `PlayRunLogic` | What the part in the scene does, with no Unity. `Mode` is `PlayMode.None`, `PlayMode.Record` or `PlayMode.Play`. `StartPlay(string json, string scene, double frame_seconds)` gives back `null` and starts, or gives back why it did not start: the first error of `PlayRecordReader`, or a text starting with `refused scene`, or with `refused frame_seconds` (when the two differ by more than `1e-9`). `StartRecord()` starts a record. `Step(bool ready, int device_held, out int held)` is called once a frame (see the table below). `Stop(string scene, double frame_seconds, string reason)` ends it: for a record it gives back the text of the file (`PlayRecordWriter.ToJSON`), or `null` when no frame was taken. `Frame` is the number of frames taken or given. `EndReason` is empty while it runs, and then holds the reason |
| 2 | `PlayDecisions.Find(PlayRecord record)` | The moments of choice: a list of `PlayDecision` (`Frame`, `Button`, `Pressed`), one for each button that goes down or comes up at the first frame of a run. The buttons held in the first run go down at frame `0`. In the order of `Frame`, then of `ButtonSet.NAMES` |
| 3 | `PlayShotFrames.Of(IReadOnlyList<PlayDecision> decisions, int[] before)` | The frames at which pictures are taken: for each choice, its frame less each number of `before`, no less than `0`; each frame once, from the first to the last. `PlayShotFrames.BEFORE` is `{ 60, 30, 0 }` |
| 4 | `GroundProbe.Look(float x, float z, float dir_x, float dir_z, float foot_y, Func<float, float, float?> ground_y)` | The ground ahead, as numbers. It walks from the feet the way the body faces, `STEP` (`0.05`) at a time, as far as `REACH` (`6`), and asks `ground_y` how high the ground is there (`null` for no ground). Ground is "under the feet" when it is there and no lower than `foot_y - DROP` (`DROP` is `0.5`). It gives back a `GroundLook`: `EdgeDistance` (the first place with no ground under the feet, or `-1`), `GapLength` (from the edge to the next ground under the feet, or `-1`), `NextHeight` (that ground less `foot_y`, or `0`), `RiseDistance` (the first place where the ground is over `foot_y + RISE`, `RISE` being `0.25`, or `-1`), `RiseHeight` (that ground less `foot_y`, or `0`). A way of `0` gives `-1` and `0` for all |

**Decision table of `PlayRunLogic.Step`:**

| No. | `Mode` | `ready` | `held` given back | Returns | `Frame` |
| --- | --- | --- | --- | --- | --- |
| 1 | `None` | any | `0` | `false` | no change |
| 2 | `Record` or `Play` | `false` | `0` | `true` | no change |
| 3 | `Record` | `true` | `device_held`, and it is added to the record | `true` | one more |
| 4 | `Play` | `true`, a frame is left | the held value of that frame | `true` | one more |
| 5 | `Play` | `true`, no frame is left | `0`; `Mode` goes to `None`, `EndReason` to `file_end` | `false` | no change |

**How to check it — write these Red first, in `Tests~/CoreTests/PlayRunTests.cs` (namespace `Germio.Tests.Core`):**

1. `StartPlay` of a good file, the same scene and the same `frame_seconds`: `null`, `Mode` is `Play`
2. `StartPlay` of `not json`: starts with `P001`, `Mode` is `None`
3. `StartPlay` with another scene: starts with `refused scene`
4. `StartPlay` with another `frame_seconds`: starts with `refused frame_seconds`
5. play of runs (2 frames, nothing) and (1 frame, `up`): two steps not `ready` give `0`, `true`, `Frame` `0`; then three `ready` steps give `0`, `0`, the bit of `up`; the next gives `0` and `false`, `EndReason` is `file_end`, `Mode` is `None`
6. record: one step not `ready`, then `ready` steps with `0`, `0`, the bit of `up`; `Stop("Level_1", 1.0 / 120, "stopped")` read back gives runs (2 frames, nothing) and (1 frame, `up`); `EndReason` is `stopped`
7. record with no `ready` step: `Stop` gives `null`
8. `Mode` `None`: `Step` gives `0` and `false`
9. 64 `ready` steps of play over a run of 100 frames make **0** bytes (the test's own thread)
10. `PlayDecisions` of runs (2 frames, nothing), (3 frames, `up` and `y`), (1 frame, `up`): `(2, y, down)`, `(2, up, down)`, `(5, y, up)`
11. `PlayDecisions` of a first run holding `b`: `(0, b, down)` first
12. `PlayDecisions` of one run: only the buttons of that run, at frame `0`
13. `PlayShotFrames.Of` of choices at frames `100` and `200`, `BEFORE`: `40, 70, 100, 140, 170, 200`
14. `PlayShotFrames.Of` of a choice at frame `10`: `0, 10`
15. `GroundProbe.Look` on flat ground up to `x = 2`, no ground to `x = 3`, flat ground after: `EdgeDistance` `2`, `GapLength` `1`, `NextHeight` `0` (each within `0.051`)
16. the same, with the ground after the gap `0.25` lower: `NextHeight` `-0.25` (within `0.001`)
17. flat ground all the way: `EdgeDistance` `-1`, `GapLength` `-1`
18. a step up of `1` at `x = 1.5`: `RiseDistance` `1.5` (within `0.051`), `RiseHeight` `1`, `EdgeDistance` `-1`
19. a way of `0`: all distances `-1`
20. 64 calls of `Look`, with a `ground_y` made once, make **0** bytes

**Made on 2026-12-12.** The 20 tests failed first, with the bodies empty, then all 702 of `CoreTests` passed, and the 106 of `ConventionTests` passed (two names were put right for the naming rule: `PlayDecisions`, and `GapLength`). The parts build with C# 9, the language of Unity.

### TASK-103

Put in on 2026-12-12, on the same word as `TASK-102`. It is made on the PC, as it needs a real Unity to check it.

**What is made:**

| No. | Part | Where | What it is |
| --- | --- | --- | --- |
| 1 | `PlayRunner` | `Scripts/PlayRunner.cs` | A part put in the scene. Two fields: what to do (`none`, `record`, `play`, `look`), and the name of the record. It runs `PlayRunLogic`, gives the held value to a `ButtonSet` and gives that set to every `InputMapper` of the scene. It runs before every `InputMapper` (`[DefaultExecutionOrder(-1000)]`), and stays when the scene is loaded again (`DontDestroyOnLoad`) |
| 2 | The time of a frame | the same | `Time.captureDeltaTime` is `1 / Env.FPS` from the start to the end; then it is put back |
| 3 | Ready | the same | `ready` is `GameSystem.IsReady`; frame `0` is the first frame it reads true |
| 4 | `look` | the same | Plays back. At each frame of `PlayShotFrames`, it takes a picture of the game view (a PNG, kept as base64 text in a `.txt` file, so the tool that reads text can take it), and the numbers: the body (place, way faced, speed, ground under the feet), the camera (place and way), and `GroundProbe.Look` with lines cast down |
| 5 | `InputMapper` | `Scripts/InputMapper.cs` | `UseButtonSet(ButtonSet? set, bool read_devices)`: with `read_devices`, `mapGamepad()` still points the device controls, so a record can read them. `HeldOfDevices()` gives the held value of the 19 device controls |
| 6 | The log | the same | One line for each of start, end, saved and refused, starting with `[Germio Play]`. The end line of a record and of a play has `PlaySpeedMeter.ToLine()` (`TASK-105`), with the real time of each frame from `Time.unscaledDeltaTime` |

**Edge cases:** a record of another scene does not start (`refused scene`); a file with an error does not start (`refused P00x`); a scene left or a stop ends it, and a record keeps what was taken; the game stopped by `V`, or stopped at the clear, goes on counting frames; a record of a name that is there takes a new name with a number after it.

**Checked on the PC:** a short record written by hand plays back (`pause toggle` in the log, and the body turns); the master records `Level_1` to the clear, at the speed of a normal play; that record played back two times ends the same way both times (`HomeReturned fired`, the same last place); `look` gives a picture and the numbers for each frame of `PlayShotFrames`.

### TASK-104

Put in on 2026-12-12, by the master's word ("TDD, go"), while the master is out. It is a part of row 4 of `TASK-103` (`look`), made first with no Unity: the shape of the file that keeps the numbers of each picture, the check of it, and the writing. With it, the work on the PC is only to fill the numbers from Unity. An LLM reads this file later, so its shape is the shape of what step B gives.

**The file:** `Assets/StreamingAssets/plays/<name of the record>.look.json`. The pictures are at `Assets/StreamingAssets/plays/<picture>`, each a PNG kept as base64 text.

    {
      "schema_version": 1,
      "scene": "Level_1",
      "frame_seconds": 0.008333333333333333,
      "shots": [
        {
          "frame": 40,
          "picture": "level_1_a_000040.txt",
          "place": [1.0, 0.5, 2.0],
          "face": [0.0, 0.0, 1.0],
          "speed": [0.0, 0.0, 3.0],
          "on_ground": true,
          "camera_place": [1.0, 3.0, -4.0],
          "camera_face": [0.0, -0.5, 0.86],
          "edge_distance": 2.0,
          "gap_length": 1.0,
          "next_height": 0.0,
          "rise_distance": -1.0,
          "rise_height": 0.0,
          "ahead": [
            { "frames_after": 60, "button": "y", "pressed": true }
          ]
        }
      ]
    }

`face` and `camera_face` are the way the body and the camera face, as length `1`. The five ground numbers are those of `GroundLook` (`TASK-102`). `ahead` is the choices from this frame to `PlayLookShots.REACH` (`60`) frames after it, so a reader sees what the master did after seeing the picture.

**What is made, in `Scripts/Core/` (namespace `Germio.Core`):**

| No. | Part | File | What it is |
| --- | --- | --- | --- |
| 1 | `PlayLook`, `PlayLookShot`, `PlayLookChoice` | `PlayLook.cs` | The data of the file, with the names of the file (`[UnityEngine.Scripting.Preserve]`, as `PlayRecord`). The three numbers of `place` and the others are `List<float>`. `PlayLookShot.SetGround(GroundLook ground)` copies the five ground numbers |
| 2 | `PlayLookShots` | `PlayLookShots.cs` | `REACH` is `60`. `Ahead(IReadOnlyList<PlayDecision> decisions, int frame)` gives a `PlayLookChoice` for each choice from `frame` to `frame + REACH`, both ends in, in the order of `decisions`. `PictureName(string record, int frame)` gives `record + "_" + frame` in six figures `+ ".txt"` |
| 3 | `PlayLookReader` | `PlayLookReader.cs` | `Read(string json)` gives a `PlayLookCheck` (`Look`, and `Errors`: none, or the first error, starting with its mark) |
| 4 | `PlayLookWriter` | `PlayLookWriter.cs` | `ToJSON(PlayLook look)` gives the text, one value to a line |

**The marks of `PlayLookReader`:**

| No. | Mark | Name | When |
| --- | --- | --- | --- |
| 1 | `L001` | `NOT_JSON` | the text is not a JSON object |
| 2 | `L002` | `WRONG_SHAPE` | `schema_version` is not `1` |
| 3 | `L003` | `NO_SCENE` | `scene` is not a name |
| 4 | `L004` | `NO_FRAME_TIME` | `frame_seconds` is not over `0` |
| 5 | `L005` | `NO_SHOT` | `shots` is not there, or holds no shot |
| 6 | `L006` | `FRAME_OUT_OF_ORDER` | a `frame` is less than `0`, or not more than the one before |
| 7 | `L007` | `NOT_THREE_NUMBERS` | `place`, `face`, `speed`, `camera_place` or `camera_face` is not three numbers |
| 8 | `L008` | `NO_PICTURE` | `picture` is not a name |
| 9 | `L009` | `NO_SUCH_BUTTON` | a `button` of `ahead` is not in `ButtonSet.NAMES` |
| 10 | `L010` | `NO_GROUND` | `on_ground`, or `pressed` of `ahead`, is not true or false; or one of the five ground numbers is not a number; or `frames_after` of `ahead` is not a whole number of `0` or more |

The text of an error is the mark, a space, where (`shots[1]`, or `shots[0] place`), and what is wrong.

**How to check it — write these Red first, in `Tests~/CoreTests/PlayLookTests.cs` (namespace `Germio.Tests.Core`):**

1. a look of one shot (all the numbers of the example), written by `ToJSON` and read back: no error, and every value the same (numbers within `0.0001`)
2. `ToJSON` holds `"on_ground"` and `"edge_distance"`
3. `not json`: the error starts with `L001`
4. `schema_version` `2`: `L002`
5. `scene` `""`: `L003`
6. `frame_seconds` `0`: `L004`
7. `shots` `[]`: `L005`
8. two shots, both at frame `40`: starts with `L006 shots[1]`
9. a shot at frame `-1`: starts with `L006 shots[0]`
10. `place` of two numbers: starts with `L007 shots[0] place`
11. `picture` `""`: `L008`
12. a `button` `jump` in `ahead`: `L009`
13. no `edge_distance`: `L010`
14. `Ahead` of choices `(100, y, down)`, `(130, up, down)`, `(170, y, up)`: at frame `70`, `(30, y, down)` and `(60, up, down)`; at frame `100`, `(0, y, down)` and `(30, up, down)`; at frame `171`, none
15. `PictureName("level_1_a", 40)`: `level_1_a_000040.txt`
16. `SetGround` of a `GroundLook` (`2`, `1`, `-0.25`, `1.5`, `1`): the five numbers of the shot are the same

**Made on 2026-12-12.** The 16 tests failed first, with the bodies empty, then all 718 of `CoreTests` passed, and the 106 of `ConventionTests` passed. The parts build with C# 9, the language of Unity.

### TASK-105

Put in on 2026-12-12, by the master's word ("go on with both"), while the master is out. A frame of a record is fixed at `1 / Env.FPS` seconds of game time (`TASK-102`). When the PC takes longer than that to make a frame, the game goes slower than the real time; when it takes less, faster. The master's play is only a good model at the normal speed, so the end line of a record says how fast it ran.

**What is made, in `Scripts/Core/PlaySpeedMeter.cs` (namespace `Germio.Core`):**

| No. | Member | What it is |
| --- | --- | --- |
| 1 | `PlaySpeedMeter(double frame_seconds)` | Makes a meter for frames of `frame_seconds` of game time |
| 2 | `SLOW` | `1.5`. A frame is slow when its real time is over `SLOW` times `frame_seconds` |
| 3 | `Add(double real_seconds)` | Takes the real time of one frame. It makes no bytes |
| 4 | `Frames`, `RealSeconds`, `SlowFrames` | How many frames, all their real time, and how many were slow |
| 5 | `Speed` | `Frames` times `frame_seconds`, over `RealSeconds`: `1` is the normal speed, `0.5` half of it. `0` while `RealSeconds` is `0` |
| 6 | `ToLine()` | `frames=<Frames> real_seconds=<RealSeconds, three figures after the point> speed=<Speed, two figures after the point> slow_frames=<SlowFrames>`, with a point, not a comma, on every PC |

**How to check it — write these Red first, in `Tests~/CoreTests/PlaySpeedTests.cs` (namespace `Germio.Tests.Core`):**

1. a new meter of `1/120`: `Frames` `0`, `RealSeconds` `0`, `SlowFrames` `0`, `Speed` `0`
2. 120 frames of `1/120` real seconds: `Speed` `1` (within `1e-9`), `SlowFrames` `0`
3. 120 frames of `1/60`: `Speed` `0.5` (within `1e-9`), `SlowFrames` `120`
4. 120 frames of `1/240`: `Speed` `2` (within `1e-9`), `SlowFrames` `0`
5. frames of `1/120`, of `1/120` times `SLOW`, and of `1/120` times `1.6`: `SlowFrames` `1`
6. frames of `0.01` and `0.04`: `ToLine()` is `frames=2 real_seconds=0.050 speed=0.33 slow_frames=1`
7. 64 calls of `Add` make **0** bytes (the test's own thread)

**Made on 2026-12-12.** The 7 tests failed first, with the bodies empty, then all 725 of `CoreTests` passed, and the 106 of `ConventionTests` passed. The part builds with C# 9, the language of Unity.

### TASK-106

Put in on 2026-12-12, by the master's word ("go on, TDD"), for `modio`'s spec, §5.7 (Crossing). A body at an edge must know if it can go down off it: `Level_2` of `stemic` goes down `2.25` at one edge. `GroundLook` gives one more number for that.

**What is made, in `Scripts/Core/GroundProbe.cs` (namespace `Germio.Core`):**

| No. | Member | What it is |
| --- | --- | --- |
| 1 | `GroundLook.DropHeight` | At the edge (`EdgeDistance`), how far down the ground is: the height of the feet less `ground_y` there. `-1` when there is no edge, or no ground under the edge |
| 2 | The `GroundLook` maker | takes `drop_height` as one more value, `-1` when it is not given, so the makers of today stay as they are |
| 3 | `GroundProbe.Look` | fills `DropHeight` at the first place it finds the edge |

**How to check it — write these Red first, in `Tests~/CoreTests/PlayRunTests.cs`:**

1. flat ground up to `x = 2`, ground `2.25` lower after it: `EdgeDistance` `2` (within `0.051`), `DropHeight` `2.25` (within `0.001`), `GapLength` `-1`
2. flat ground up to `x = 2`, no ground after it: `DropHeight` `-1`
3. flat ground all the way: `DropHeight` `-1`
4. a `GroundLook` made with five values: `DropHeight` `-1`

**Made on 2026-12-12.** Test 1 failed first (tests 2 to 4 hold with the empty body, as they should), then all 736 of `CoreTests` passed.

### TASK-107

Put in on 2026-12-12, by the master's word ("go on, TDD"), for `modio`'s spec, §5.7. `modio` names a `motion`, one of the seven doing-states of `germio`, and never moves a body itself (its spec, §8). This part turns the `motion` of each frame into the buttons held, for a `ButtonSet` (`TASK-100`), so `Human` moves as if a person held them.

**What is made, in `Scripts/Core/MotionButtons.cs` (namespace `Germio.Core`), a `sealed class`:**

| No. | Member | What it is |
| --- | --- | --- |
| 1 | `JUMP_HOLD` | `60`: the frames `b` is held after a jump starts, for a full jump |
| 2 | `TURN_NEAR` | `5`: a turn of no more than this many degrees is not made |
| 3 | `Next(string motion, float turn)` | the held value of one frame, bit `n` for the button at place `n` of `ButtonSet.NAMES`. `turn` is the turn still to make, in degrees; more than `0` is to the right |

**Decision table of `Next`:**

| No. | `motion` | Held | After |
| --- | --- | --- | --- |
| 1 | `idle`, `stop`, or a name not known | nothing | the frames of a jump left are set to `0` |
| 2 | `walk` | `up` | — |
| 3 | `run` | `up`, `y` | — |
| 4 | `backward` | `down` | — |
| 5 | `jump`, no frames of a jump left | `up`, `y`, `b` | the frames of a jump left are set to `JUMP_HOLD - 1` |
| 6 | `jump`, frames of a jump left | `up`, `y`, `b` | one frame less |
| 7 | `walk`, `run` or `backward`, frames of a jump left | as rows 2 to 4, and `b` | one frame less |
| 8 | `abort_jump` | `up`, `y` | the frames of a jump left are set to `0` |

Then, for every row: `right` is held as well when `turn` is more than `TURN_NEAR`, and `left` when `turn` is less than `-TURN_NEAR`.

**How to check it — write these Red first, in `Tests~/CoreTests/MotionButtonsTests.cs` (namespace `Germio.Tests.Core`):**

1. `run` with a turn of `0`: `up` and `y`, and nothing more
2. `walk`: `up`; `backward`: `down`; `idle`: `0`; `fly`: `0`
3. `run` with a turn of `20`: `up`, `y`, `right`; with `-20`: `up`, `y`, `left`; with `4`: `up`, `y`
4. `jump`, then `run` for 59 frames: `b` in all 60 held values; the next `run`: no `b`
5. `jump`, then `stop`: the second has no `b`, and is `0`
6. `jump`, then `abort_jump`: the second is `up` and `y`
7. 64 calls of `Next` make **0** bytes (the test's own thread)

**Made on 2026-12-12.** The 7 tests failed first, with the body empty, then all 736 of `CoreTests` passed, and the 106 of `ConventionTests` passed (the bit of `b` is named `JUMP_BUTTON`, as a name of one letter is turned down). The part builds with C# 9.

### TASK-108

Put in on 2026-12-12, by the master's word ("go on"), for `modio`'s spec, §5.7 ("The length of a jump"). On the desk, the NPC jumped past small ground, as every jump was the longest one (`modio` TASK-043). Two changes make jumps of other lengths:

**1. `GroundLook.NextLength`, in `Scripts/Core/GroundProbe.cs`:** how long the ground landed on goes on, from where it starts, as far as it stays from `DROP` under to `RISE` over its first height; `-1` when there is none; no longer than what is left of `REACH`. The ground landed on is:

| No. | When | It starts at | Its first height |
| --- | --- | --- | --- |
| 1 | a rise comes first | `RiseDistance` | the feet and `RiseHeight` |
| 2 | an edge comes first, with a gap | `EdgeDistance + GapLength` | the feet and `NextHeight` |
| 3 | an edge comes first, with no gap and a drop | `EdgeDistance` | the feet less `DropHeight` |
| 4 | none of these | — (`-1`) | — |

The maker of `GroundLook` takes `next_length` after `drop_height`, `-1` when it is not given.

**2. `MotionButtons`:** a jump takes the speed it had on the ground, as a person's jump does:

| No. | `motion` | Held | After |
| --- | --- | --- | --- |
| 1 | `walk`, `run` | as before (`TASK-107`) | it is kept as the motion on the ground |
| 2 | `idle`, `stop`, `backward` | as before | kept as the motion on the ground |
| 3 | `jump` | the buttons of the motion on the ground (`walk`: `up`; `run`: `up`, `y`; any other: none), and `b` | as before |
| 4 | `idle`, frames of a jump left | `b` | one frame less (a still jump goes on) |
| 5 | `abort_jump` | the buttons of the motion on the ground | the frames of a jump left are set to `0` |

With nothing on the ground before it, a jump is a still jump (`b` alone), which `Human` makes at `1.25` times its power.

**How to check it — write these Red first:**

In `Tests~/CoreTests/PlayRunTests.cs`, each `ground_y` made in the test, the body at `x = 0` facing `+x`, the feet at `0`:

1. ground `0` up to `x = 2`, none to `x = 3`, ground `0` from `3` to `4.5`, none after: `NextLength` `1.5` (within `0.051`)
2. ground `0` up to `x = 2`, ground `-2.25` from `2` to `4.5`, none after: `NextLength` `2.5` (within `0.051`)
3. ground `0` up to `x = 2`, none to `x = 3`, ground `0` after: `NextLength` `3` (within `0.051`)
4. ground `0` up to `x = 1.5`, ground `1` from `1.5` to `2.5`, ground `0` after: `NextLength` `1` (within `0.051`)
5. ground `0` all the way: `NextLength` `-1`

In `Tests~/CoreTests/MotionButtonsTests.cs`:

1. `walk`, then `jump`: `up` and `b`
2. `jump`, then `idle`: `b`
3. `run`, `jump`, then `abort_jump`: `up` and `y` (the test of `TASK-107` for `abort_jump` is put right to this, as a jump with nothing before it is a still jump)

**Made on 2026-12-12.** The 6 new tests failed first (the 4 of a length, and 6 and 7), then all 743 of `CoreTests` passed.

### TASK-109

Put in on 2026-12-12, by the master's word ("go on"), for `modio`'s spec, §5.7. On the desk, in `Level_3` of `stemic`, the NPC jumped from a box at a height of 3.75 under ground that lies over it (its base at 6, 2.25 over the feet); its head met that ground, and it fell (`modio` TASK-044). A jump must know the room over the head.

**What is made, in `Scripts/Core/GroundProbe.cs`:**

| No. | Member | What it is |
| --- | --- | --- |
| 1 | `GroundProbe.Look(..., Func<float, float, float?> ground_y, Func<float, float, float?>? over_y = null)` | `over_y` gives the base of the lowest thing over a place that is not ground the body may land on, or `null`. With no `over_y`, nothing is over the head |
| 2 | `GroundLook.HeadRoom` | the least of `over_y` less the feet, at each step from the feet to the end of the ground landed on (`NextLength` past where it starts), or to `REACH` when there is no ground landed on; `-1` when nothing is over the head there. The maker takes `head_room` after `next_length`, `-1` when not given |

**How to check it — write these Red first, in `Tests~/CoreTests/PlayRunTests.cs`** (the body at `x = 0` facing `+x`, the feet at `0`):

1. flat ground, something over the head at `2.25` from `x = 1` to `x = 3`: `HeadRoom` `2.25` (within `0.001`)
2. flat ground, no `over_y`: `HeadRoom` `-1`
3. ground `0` up to `x = 2`, none to `x = 3`, ground `0` from `3` to `4`, none after, something over the head at `1` from `x = 5` to `x = 6`: `HeadRoom` `-1` (it is past the ground landed on)

**Made on 2026-12-12.** Test 1 failed first (tests 2 and 3 hold with the empty body, as they should), then all 746 of `CoreTests` passed, and the 106 of `ConventionTests` passed. It builds with C# 9.

### TASK-110

**Done.** The three traces of the master (`Level_1` to `Level_3`, 2026-12-12) came out of it, and `modio` took the 10 jumps in them for its own numbers.

Put in on 2026-12-12, by the master's word ("I will clear Level 1 to 3; put out what is done, all of it, in a trace log"). It is the first step of `PLAN-06`: the NPC is made from the play of the master, not from rules on the form of the pieces.

**What is made:**

| No. | Part | Where | What it is |
| --- | --- | --- | --- |
| 1 | `ButtonSet.NamesOf(int held)` | `Scripts/Core/ButtonSet.cs` | the names of the held buttons, in the order of `NAMES`, with `+` between them; `""` when none is held |
| 2 | `PlayTraceLine` | `Scripts/Core/PlayTraceLine.cs` | `HEAD`, the first line of the file, and `Of(...)`, one line of a frame: the frame, the time, the held names, the place (x, y, z), the way faced, the speed (x, y, z), the states of the body (grounded, climbing, pushing, facing, as `1` or `0`), the name of what is under the feet, and the way the camera faces; the parts are kept apart by a tab, and the numbers have 3 places after the point |
| 3 | `InputMapper.Held()` | `Scripts/InputMapper.cs` | the held value of the 19 buttons as the body reads them now (bit n is the button at place n of `NAMES`) |
| 4 | `Human.TraceState` | `Scripts/Players/Human.cs` | the four states of the body, for the trace, read only |
| 5 | `ControlButtonState` | `Scripts/ControlButtonState.cs` | until `Point` is called, each of its three states is `false`, and it does not throw. On the PC (2026-12-12), the trace read the buttons in the first frame, before the first mapping, and got an error each frame |
| 6 | `PlayTrace` | `Scripts/PlayTrace.cs` | a part put in the scene (`DontDestroyOnLoad`). In each scene, it finds the `Human`, and makes a file `Logs/germio_trace_<scene>_<date>-<time>.tsv` in the folder of the project. Each frame (`Update`), it puts in one line. It puts one line in the console, starting with `[Germio Trace]`, at the start (with the file), at each change of the held buttons, of grounded, of climbing, and of what is under the feet, and at the end of the scene. It makes no choice, and changes nothing in the play |

**How to check it — write these Red first, in `Tests~/CoreTests/ButtonSetTests.cs` and `Tests~/CoreTests/PlayTraceTests.cs`:**

1. `NamesOf` of `0` is `""`; of the bits of `up`, `y` and `b` is `b+y+up`
2. `PlayTraceLine.Of` of frame `12`, time `0.2`, the held value of `up`, place `(1, 0.5, -2)`, way `90`, speed `(0, 0, 3.25)`, grounded, not climbing, not pushing, not facing, under `Ground_1`, camera way `45`: the parts, kept apart by a tab, are `12`, `0.200`, `up`, `1.000`, `0.500`, `-2.000`, `90.000`, `0.000`, `0.000`, `3.250`, `1`, `0`, `0`, `0`, `Ground_1`, `45.000`
3. `HEAD` has as many parts as a line, and starts with `frame`

**Checked on the PC:** the master plays `Level_1`, `Level_2` and `Level_3` to the clear, with `PlayTrace` put in by the MCP tools; each scene gives its file, and the console has the `[Germio Trace]` lines with no error.

### TASK-111

**Where it stands, 2026-12-23.** The code is made, with its tests. No record says how the last run from the title to the ending went, so the check on the PC is open.

Put in on 2026-12-12, by the master's word ("clear Level 1, 2 and 3 by itself, with no stop"; "go on from the title through Level 1, 2 and 3 to the ending; the next screen comes with the A or the start button"). It is the play back half of `TASK-103`, with the trace of `TASK-110` as the record. The game plays by itself, from the title to the ending; the MCP tools only start it and read the end.

On the PC (2026-12-12), a play back by the time only came to an end in a different place each time (Level 1 was cleared once, and once it came to a stop just short of the end of the level). So the play back goes by the place of the body, and the clear is taken from the game (`GameSystem.HomeReturned`).

**What is made:**

| No. | Part | Where | What it is |
| --- | --- | --- | --- |
| 1 | `PlayTracePlayer` | `Scripts/Core/PlayTracePlayer.cs` | made from the text of a trace file (`PlayTraceLine.HEAD` and its lines; the time, the held names and the place x, y, z are read). The lines from the first line whose time is the same as the time of the line before it, when that time is more than `0` (the time stopped at the clear), are not taken. `Step(double time, float x, float y, float z)` gives the held value of the 19 buttons: from the line it is at, it looks at the lines whose time is not more than 1 second after the time of that line; it takes the nearest of them to the place `(x, y, z)`; of the lines not more than 0.05 further than the nearest, it takes the one nearest by place in the list to the last line whose time is not more than `time`. It never goes back. `Done` is true when the last line is taken; the step on which it comes to be true gives that line; after that, `Step` gives the held value of the last line that holds `up`, `down`, `left` or `right` |
| 2 | `ButtonBeat` | `Scripts/Core/ButtonBeat.cs` | `new ButtonBeat(every: 0.5)`. `Step(double time)` is true on the first step, and then on the first step whose time is `every` or more after the last true step; false on the others. It is for one press of a button at a time, by the real time |
| 3 | `PlayTraceDriver` | `Scripts/PlayTraceDriver.cs` | a part put in the scene (`DontDestroyOnLoad`, run before other parts). In each scene, it reads `Logs/germio_master_<scene>.tsv` in the folder of the project, and listens to `HomeReturned` of the `GameSystem`. It gives one `ButtonSet` to every `InputMapper` of the scene (`UseButtonSet`), and each frame gives it a held value (`Tick`), by the first of these that is true: (1) the scene has a file and a `Human`, and `HomeReturned` has not come in this scene: `Step(Time.timeSinceLevelLoad, place of the Human)`; (2) `HomeReturned` has come in this scene (the clear), or it is the first scene of the run (the title): the `a` button, one frame at a time, every 0.5 seconds of `Time.unscaledTime` (`ButtonBeat`); the time of the level is stopped at the clear, so the real time is used. (3) In any other scene (the ending), it gives nothing to the input parts and does nothing: the run ends there. It puts lines in the console starting with `[Germio Driver]`: at the start of each scene (the way it takes, the file and the number of lines), when the trace is done, at the clear, and at the end of the run |

The `a` button takes the game on to the next screen (`Scene.cs`: the start or the `a` button); the start button is not used, because in a level it does more.

**How to check it — write these Red first, in `Tests~/CoreTests/PlayTracePlayerTests.cs`:**

1. A trace with lines (time, z, held) `(0, 0, "")`, `(0.5, 1, up)`, `(1, 2, b+up)`, with x and y `0`: `Step(0, at z 0)` is `0`; `Step(0.1, at z 1)` is the bit of `up` (the place is ahead of the time); `Step(2, at z 1)` is the bit of `up` (the place is behind the time), and `Done` is false
2. A trace with lines `(0, 0, "")`, `(0.5, 0, left)`, `(1, 0, "")`, `(1.5, 1, up)`: at z `0`, `Step(0.6)` is the bit of `left` and `Step(1.1)` is `0` (the same place: by the time); `Step(1.6, at z 1)` is the bit of `up`, and `Done` is true
3. A trace with lines `(0, 0, "")`, `(1, 1, y+up)`, `(1, 1, "")`, `(1, 1, a)`: `Count` is `2`; `Step(1, at z 1)` is the bits of `y` and `up`, and `Done` is true
4. A trace with lines `(0, 0, "")`, `(1, 1, y+up)`, `(2, 2, y)`: `Step(1, at z 1)` is the bits of `y` and `up`; `Step(2, at z 2)` is the bit of `y`, and `Done` is true; then `Step(3, at z 2)` is the bits of `y` and `up`
5. `new ButtonBeat(every: 0.5)`: `Step(0)` is true; `Step(0.1)` and `Step(0.49)` are false; `Step(0.5)` is true; `Step(0.6)` is false; `Step(1.0)` is true

**Checked on the PC:** the three traces of the master are put in as `germio_master_Level_1.tsv`, `germio_master_Level_2.tsv` and `germio_master_Level_3.tsv`; the title scene is opened, an object named `PlayTraceDriver` with `PlayTraceDriver` (and `PlayTrace`) is put in by the MCP tools, and the play is started; the game goes from the title through Level 1, 2 and 3 to the ending with no hand on the keys.

### TASK-112

**Where it stands, 2026-12-23.** The code is made (`c414d1a`), with its tests. No record says that the title scene was played after it, so the check on the PC is open.

Put in on 2026-12-13, by the master's word ("put right the error of the run"; "final answer, zero GC, test first"). On the PC, the play of the title scene gave `NullReferenceException` at `Scripts/InputMapper.cs` line 287 (`_controls[4].Point(control: Gamepad.current.dpad.up)`). The tool `webio read-answer` (opinio `TASK-070`) found it by itself in the log of the editor, at 07:25:03 on 2026-12-13. `mapGamepad()` runs in every frame (`UpdateAsObservable` in `Start`), so the first error ends that stream, and the buttons are not read again in that play.

Cause: `mapGamepad()` takes the way of the pad whenever the first name of `Input.GetJoystickNames()` is not empty, and then reads `Gamepad.current` with no check. The old input list can hold a name while the new input system has no `Gamepad` device, so `Gamepad.current` is `null`. The same fall comes on a phone with no name of a pad: the way of the virtual controller goes on to the same reads. `TASK-100` (edge case 2) knew it and left it, because that task was for something else.

**The rule (pure, in `Germio.Core`, no Unity needed):** `PadPick.Of(bool pad_named, bool pad_present, bool on_windows)` gives a `PadSource`. `on_windows` is true when `Application.platform` is `WindowsPlayer` or `WindowsEditor`. The values of `PadSource` are, in this order: `Keys`, `VirtualOnly`, `VirtualAndPad`, `PadOnly`. Both go in the one new file `Scripts/Core/PadPick.cs` (namespace `Germio.Core`).

**Decision table:**

| No. | `pad_named` | `pad_present` | `on_windows` | `PadSource` | What `mapGamepad()` does |
| --- | --- | --- | --- | --- | --- |
| 1 | false | false | false | `VirtualOnly` | The virtual controller is on, no pad is read, and it stops. Put right: it fell before |
| 2 | false | false | true | `Keys` | The virtual controller is off, the keys are read, and it stops. The same as before |
| 3 | false | true | false | `VirtualAndPad` | The virtual controller is on, and the pad is read. The same as before |
| 4 | false | true | true | `PadOnly` | The same as row 7. Changed by `TASK-117`: it was `Keys` |
| 5 | true | false | false | `VirtualOnly` | The same as row 1. Put right: it fell before |
| 6 | true | false | true | `Keys` | The same as row 2. Put right: it fell before (this is the error of the PC) |
| 7 | true | true | false | `PadOnly` | The virtual controller is off, and the pad is read. The same as before |
| 8 | true | true | true | `PadOnly` | The same as row 7. The same as before |

**What changes in `Scripts/InputMapper.cs`, in `mapGamepad()` only:** after the check of the button set and the call of `Input.GetJoystickNames()`, `PadPick.Of(pad_named: controller_names.Length > 0 && controller_names[0] != "", pad_present: Gamepad.current != null, on_windows: ...)` is called once. `Keys` runs the block of the keys that is there now, and stops. `VirtualOnly` and `VirtualAndPad` put the virtual controller on (`VirtualControllerObject.SetActive(value: true)`, `_use_virtual_controller = true`), and `PadOnly` puts it off. `VirtualOnly` stops (`return;`) before the first read of `Gamepad.current.`. The reads of the pad stay as they are. Zero GC: `PadPick.Of` takes three `bool` values and gives an enum, so it makes nothing.

**Not in this task:** the array that `Input.GetJoystickNames()` makes in every frame (it goes against the zero GC rule, so it is a task of its own); the mapping on Android (the `FIXME` in the code); `Keyboard.current` being `null`.

**Edge cases:**

| No. | Case | What happens |
| --- | --- | --- |
| 1 | A set is given (`TASK-100`) | `mapGamepad()` still stops at the first line, before `PadPick.Of` |
| 2 | The first name is `""` | `pad_named` is false, the same as no name |
| 3 | The pad comes in while the game runs | The next frame gives a new `PadSource`; the buttons point at the pad then |
| 4 | The pad goes out while the game runs | The next frame gives `Keys` on Windows (the keys), or `VirtualOnly` (no read of the pad) |

**How to check it — write these Red first, in `Tests~/CoreTests/PadPickTests.cs` (new, namespace `Germio.Tests.Core`) and in `Tests~/CoreTests/InputMapperSourceTests.cs` (the new tests go at the end), no Unity needed at all:**

1. `PadPick.Of(pad_named: false, pad_present: false, on_windows: false)` is `PadSource.VirtualOnly`
2. `PadPick.Of(false, false, true)` is `PadSource.Keys`
3. `PadPick.Of(false, true, false)` is `PadSource.VirtualAndPad`
4. `PadPick.Of(false, true, true)` is `PadSource.PadOnly` (`TASK-117`)
5. `PadPick.Of(true, false, false)` is `PadSource.VirtualOnly`
6. `PadPick.Of(true, false, true)` is `PadSource.Keys`
7. `PadPick.Of(true, true, false)` is `PadSource.PadOnly`
8. `PadPick.Of(true, true, true)` is `PadSource.PadOnly`
9. the body of `mapGamepad()` holds the text `PadPick.Of(`
10. in the body of `mapGamepad()`, the first `PadPick.Of(` is before the first `Gamepad.current.`
11. the body of `mapGamepad()` matches the pattern `PadSource\.VirtualOnly[\s\S]*?return;[\s\S]*?Gamepad\.current\.`, so it stops before the first read of the pad

For the files: `Scripts/Core/PadPick.cs` is put in `Tests~/CoreTests/CoreTests.csproj` (`<Compile Include="..\..\Scripts\Core\PadPick.cs" />`). Tests 1 to 8 are one test each, named `Of_<Case>`, and each is under 0.1 second.

**Checked on the PC (after the build):** with opinio at `4a28e89` or later, the title scene is opened and the play is started; the answer of the group ask ends with the tail of the log of the editor, and `webio read-answer` says `CAUGHT none` (no `InputMapper.cs:287`). The key `V` then takes the game to Level 1.

First step, done on 2026-12-13. `PadPick` and `PadSource` are in `Scripts/Core/PadPick.cs`, and `mapGamepad()` asks `PadPick.Of(` once, before any read of `Gamepad.current.`. The names in the words of this paper were put into the words that the naming rule allows: `PadSource.Keys` (not `Keyboard`) and `pad_named` (not `joystick_named`). The tests of the core pass (765 in all, 11 of them new), and the convention tests pass (106). `InputMapper.cs` was checked for the form of its lines only (no errors); it is not built on this machine. The check on the PC was done (see the second step).

**Second step (2026-12-13, same day): the first step was not enough on the PC.** With `germio` at `c414d1a`, the play of the title scene gave the same `NullReferenceException` at 07:35:43, now at `InputMapper.cs:292` (the same line of code, moved by the change). `PadPick` gave neither `Keys` nor `VirtualOnly` there (on Windows, `Keys` is given for any missing pad, and it never reads the pad), so `Gamepad.current` was **not** `null` when the line ran. The first account of the cause (`Gamepad.current` is `null`) was therefore wrong or not the whole cause. The line goes through `Gamepad.current`, `.dpad` and `.up`, and `_controls[4]` is made at once in `makeControls()` and cannot be `null`, so what is `null` is `dpad` (or a member of it). The PC gave no more than this, so the check below does not guess which one: it guards each object that the lines go through, and it writes the facts once in the log.

**What changes in `mapGamepad()` (second step):**

| No. | What | Rule |
| --- | --- | --- |
| 1 | One read of the device | `Gamepad? pad = Gamepad.current;` is the only read of `Gamepad.current` in `mapGamepad()`. The reads of the pad below use `pad`, never `Gamepad.current.` |
| 2 | What a pad that works is | `pad_present` given to `PadPick.Of` is `pad is not null && pad.dpad is not null && pad.rightStick is not null` (the two controls that the lines go through; `PadPick` is not changed) |
| 3 | For the build | After the stop for `VirtualOnly`, `if (pad is null) { return; }` (it cannot come; it lets the build know that `pad` is not `null` below, and takes away the warning `CS8602` of that line) |
| 4 | The facts, once | When `pad_named` is true and `pad_present` is false, one `Debug.LogWarning` is written the first time only (a field `_pad_missing_noted` of type `bool`): the text names which of `Gamepad.current`, `dpad` and `rightStick` is `null`. It makes a text one time and none in the other frames |

**Tests of the second step (Red first, at the end of `Tests~/CoreTests/InputMapperSourceTests.cs`; the tests 10 and 11 above are changed to read `pad.dpad.up` in place of `Gamepad.current.`):**

1. (changed 10) in the body of `mapGamepad()`, the first `PadPick.Of(` is before the first `pad.dpad.up`
2. (changed 11) the body matches `PadSource\.VirtualOnly[\s\S]*?return;[\s\S]*?pad\.dpad\.up`
3. the text `Gamepad.current` is in the body of `mapGamepad()` one time only
4. the body holds no `Gamepad.current.` (a read of a member of the device)
5. the body holds `pad.dpad is not null` and `pad.rightStick is not null`
6. the body holds `Debug.LogWarning(` and `_pad_missing_noted`

**Checked on the PC (second step):** the same check as above. The answer ends with `CAUGHT none`, and the log of the editor holds the one warning of row 4 if the pad is not working, or none if it is.

**Third step (2026-12-13, same day): what the PC showed after the second step.** With `germio` at `35f3cc5`, the first error was gone, and a new error came from the game at 07:43:49: `InvalidOperationException: Cannot query value of control '/Gamepad/buttonEast' before 'Gamepad' has been added to system!`. So `Gamepad.current` is a device that is **not in the system** (an old device left in the static `current`, not added now), and it has controls that cannot be read. The one test that tells a device in the system from one that is not is `pad.added` (`InputDevice.added`).

**What changes in `mapGamepad()` (third step):**

| No. | What | Rule |
| --- | --- | --- |
| 1 | What a pad that works is | `pad_present` is `pad is not null && pad.added && pad.dpad is not null && pad.rightStick is not null` (`pad.added` is new, and comes after `pad is not null`) |
| 2 | The one warning | The text of the one warning also says whether the pad is not added: `(the device is null: ..., not added: {pad is not null && !pad.added}, dpad is null: ..., rightStick is null: ...)` |

**Test of the third step (Red first, in `Tests~/CoreTests/InputMapperSourceTests.cs`, changed: the test `MapGamepad_ChecksEveryObjectTheLinesGoThrough`):** the body of `mapGamepad()` holds `pad.added`, `pad.dpad is not null` and `pad.rightStick is not null`.

**Checked on the PC (third step):** the same check. The answer ends with `CAUGHT none` after the play of the title scene has run for more than 10 seconds.

**Fourth step (2026-12-13, same day): what the PC showed after the third step, and the cause.** With `germio` at `0c9b4e6`, the same `InvalidOperationException` (`Cannot query value of control '/Gamepad/buttonEast' before 'Gamepad' has been added to system!`) came at 16:49:02 in the play of the title scene. `buttonEast` is the `bButton` of the pad (`_controls[0]`, the `a` button in the map of the editor). The master said that no pad is joined and that this error did not come before the work of 2026-12-12.

Cause (read from the code; the run on the PC checks it): since TASK-110 (`d9fe87b`), `PlayTrace.Update()` calls `Human.Held()` every frame, and `Held()` reads `isPressed` of all 19 buttons. `ControlButtonState` holds the control of the last `Point` call. The trace runs before `InputMapper` points again (the first fix of TASK-110, `bb57a7a`, was made for the same order). When the device of a held control has gone from the input system, a read throws. The three steps above checked the device only at the time of `Point`, so they could not stop it. Before 2026-12-12 no code read all 19 buttons at such a time of the frame.

**Decision table of `ControlButtonState` (fourth step):**

| No. | The control | `device.added` | Each of the three names gives |
| --- | --- | --- | --- |
| 1 | not given yet (`null`) | not asked | `false` (no change) |
| 2 | given | `true` | the value of the control itself (no change) |
| 3 | given | `false` | `false`, and it does not throw |
| 4 | given again by `Point` | `true` | the value of the new control (no change) |

**What changes in `Scripts/ControlButtonState.cs`:** each of the three names is `_control is not null && _control.device.added && _control.<name>`. The check reads two properties and makes nothing (zero GC). The line of the text above the class that says "No guard is put in" is changed to say that a control of a device that is not added gives `false`.

**Tests of the fourth step (Red first, new file `Tests~/CoreTests/ControlButtonStateSourceTests.cs`, in `CoreTests.csproj`):**

1. each of the three names holds `_control is not null && _control.device.added && _control.<name>;`
2. the text `No guard is put in` is not in the file
3. no line of code in the file holds `new` (the check makes nothing)

**Not covered by this step:** the order of the `Update` calls (the trace before `InputMapper`) is not changed. The call of `Input.GetJoystickNames()` every frame makes an array every frame (a break of zero GC), and is a task of its own.

**Checked on the PC (fourth step):** the same check. The answer ends with `CAUGHT none` after the play of the title scene has run for more than 10 seconds.

### TASK-113

Put in on 2026-12-22, on the word of the master.

**Where it stands, 2026-12-25.** The master saw the spec of five places and gave his GO. Their code is made, with tests first. Nothing was measured in Unity, so it is not done. All games get the same change, and nothing in how a game plays or looks is to be another.

| No. | Place | What made memory | What it does now |
| --- | --- | --- | --- |
| 1 | `Scripts/InputMapper.cs`, `mapGamepad()` | The name of each pad was read in every frame | `PadNameWatch` says when to read: in the first frame, when a pad comes or goes or is another one, and each 30 frames while a pad is there with no name |
| 2 | `Scripts/Players/Human.cs`, a touch that goes on | The name of the piece was read in each step | `PieceBook` has the kind of each piece by its id |
| 3 | `Scripts/Players/Human.cs` and `Scripts/Systems/CameraSystem.cs`, a touch that begins or ends | The same | `PieceBook` reads all names one time, before play. A piece that is made in play is read at its first touch |
| 4 | `Scripts/Systems/CameraSystem.cs`, the fade of a wall | An array and a list of the materials, each time | `GetMaterials` puts them in a list that is made once |
| 5 | `Scripts/Players/Human.cs`, the stop of a jump | `Observable.Timer` for each step in which the stop waits | `DelayLine` keeps the times. The stop comes after the same 0.05 seconds, and as many times as before |

**One more, on 2026-12-25, on the GO of the master.** It is not memory, but work for nothing. `Scripts/Levels/Common.cs` began three streams for each block, and they do a thing only when `_CAN_HOLD` is on. The level of `sn2` has about 400 blocks, so there were about 1,200. Now a block that is not taken up begins none, and 14 blocks of that level still do. The test is `CommonSourceTests.cs`. The value is read one time, at the start: a block that gets it on in play is not able to be taken up. No game of the family does that. Unity has not run it.

**Measured on 2026-12-25.** The test bed of `modio` played `sn2` in Unity. In the list of the report there is nothing from the five places. More than half of all that was made came from the log: each press of up or down gave a text to the file and to the editor, near 17000 bytes. On the GO of the master:

| No. | Place | What it does now |
| --- | --- | --- |
| 1 | `Scripts/Systems/Bus.cs` and `DispatchTrigger` in `Scripts/Core/Store.cs` | A signal and a rule are written only when `GermioLog.Detailed` is on. It is off when nothing is set |
| 2 | `DispatchTrigger`: has a rule that fires once been fired | A loop, and no `Any` with a function. It made memory for each rule, also for those that were not asked for |
| 3 | `Scripts/GermioLog.cs` | `Enabled` is on in the editor and in a build for tests only. A game that is sold writes nothing |

**Two more, on 2026-12-25, on the GO of the master.** `tropika` was measured in Unity with the line of the code for each thing. One line of `germio` made 1,648,180 of 1,715,584 bytes in 35,830 frames: the text of the mode.

| No. | Place | What it does now |
| --- | --- | --- |
| 1 | `Scripts/Systems/NoticeSystem.cs`, the text of the mode | It is made only when the mode is another one |
| 2 | The same file, the text of the rate | It is made each second as before, but only when the text is on the screen |

The test is `NoticeSystemSourceTests.cs`.

What the start of a game and a change of level write is as before. **To look for a fault in the rules, set `GermioLog.Detailed` to true.**

What is not the same as before:

1. A pad whose name comes later than the pad itself is known up to 30 frames later.
2. An object that gets another name in play keeps its first kind. No game of the family does that.
3. The first fade of each piece still makes its own materials, as before. That is one time for a piece.

What is left:

1. **On the PC:** measure `sn2` with its `PlayMeter`, with `c8f4eb0` and then with this code, in a build for tests. The number after it has to be 0 in a frame with no press of a button.
2. **On the PC:** play `stemic` and `tropika` one time. The jump, the walk beside a block, and the fade of a wall have to be as before.
3. Places 2, 6 and 7 of the list under this one. A press of `A`, `start`, `select`, up or down gives a signal to the `Bus`, and that made memory. The log (7) is done; the condition of a rule (6) is left.
4. `Scripts/Players/Human.cs`: `Observable.TimerFrame` when `Y` is let go. It is only so on a phone.

**`UniRx` is kept.** A run of 25 streams of `Where` and `Subscribe` in .NET 8 made 0 bytes in a frame, so a move to R3 does not take away any waste memory. `UniRx` has had no new work since February 2024, and its maker points to R3. The move is looked at again only when a new Unity stops `UniRx`, or when `Scripts/Players` is written again.

The places that make waste memory (read from the code; the sizes are from .NET 8, not from Unity):

1. `Scripts/InputMapper.cs`, `mapGamepad()`: `Input.GetJoystickNames()` makes an array in every frame. This one comes first.
2. `FindState` of `SimpleAnimation`: 88 bytes for each call of `Play`. It is in the games, not here: see `stemic` TASK-034.
3. `Scripts/Systems/NoticeSystem.cs`: `string.Format` for the mode text, 48 bytes each time. Done on 2026-12-25.
4. `Scripts/Extensions.cs`, `Like`: each read of `name` makes a new string. The bodies and the camera do not use it any more; the triggers and the blocks in the hands do.
5. `Scripts/Players/Human.cs`: `Observable.Timer` in the stop of a jump, near 800 bytes each time.
6. `Scripts/Core/Evaluator.cs`: `Evaluate` reads the text of the condition again each time, near 1209 bytes. It is 0 when the tree is kept.
7. `GermioLog` is on when nothing is set. Done on 2026-12-25.

**Done, once**: each place has a measure in a true Unity before and after its change, and the one after is 0.

### TASK-114

**Done 2026-12-22.** The 177 tests of `Editor` are green, a save with no change gives the same rule in all 14 files tried, and a real Chrome opened, saved, and gave back a file with `request_deed` in it.

Put in on 2026-12-22, on the GO of the master. It is about the plain browser page in `Editor/` alone. No C# file changes, and nothing here runs in a game.

**What was wrong**, seen by a save of each rule through the true parts of the page:

1. A save took `request_deed` and `update_need` out of a rule.
2. A right rule with one of these two alone was shown as "(no command)", and got the error V010.
3. A rule with no `once` came out with `once: false`. In `Scripts/Model/Data.cs` a rule with no `once` is `true`.
4. A rule with no `command` stopped the form of the rule.
5. A file with no `flags`, `counters`, `inventory`, or `persistence` stopped the page before the save button came on.

**The rule**: the page keeps what it does not know, and reads what is left out in the same way as `Data.cs`.

| No. | What is in the file                                        | What the page does                                                                       |
|-----|------------------------------------------------------------|------------------------------------------------------------------------------------------|
| 1   | A command with a form (10 kinds)                           | As now                                                                                   |
| 2   | `request_deed` or `update_need`                            | Kept by a save. Shown on the card, and by name in the form of the rule. It has no form   |
| 3   | A name that `Command` does not have                        | Kept by a save. It does not count as a command, so V010 still comes when it stands alone |
| 4   | `once` left out                                            | Read as `true`                                                                           |
| 5   | `command` left out, or `null`                              | Read as an empty command, and V010 comes                                                 |
| 6   | `condition` left out, and the field not touched            | Still left out after a save                                                              |
| 7   | `initial_state`, or one of its four lists, left out        | Read as empty                                                                            |
| 8   | A rule that is saved with no change                        | The same as before the save, but for what rows 4 and 5 fill in                           |

**Where**:

1. A new file `Editor/src/lib/command_kinds.js` holds the 12 names of `Command` (`COMMAND_KINDS`) and `set_kinds(command)`, which gives the names that are set. The card, the one-line text of a rule, and V010 all use it, in place of a list of their own in each.
2. `Editor/src/lib/command_form.js`: the form state has one more part, `kept`, with every name that has no form.
3. `Editor/src/lib/rule_editor.js`: a save puts `kept` back, and the form names what is in it.
4. `Editor/src/lib/scenario_file.js`: `parse_scenario` fills in rows 4, 5, and 7, in the same place that fills in `children`.

**So that it does not come back**: one test reads `class Command` in `Data.cs` and sets its names against `COMMAND_KINDS`. When a command is put into the C# and not here, that test is red.

**Not in this task**: a form for `request_deed` and `update_need`, and the other rules of `Validator.cs` that the page does not have (V028 to V034, V036, V037).

**Done, once**: all the tests of `Editor` are green, and a save of every rule in the `germio.json` of `stemic`, `flugi`, and `tropika` with no change gives the same rule.

### TASK-115

Put in on 2026-12-22, by the master's word ("not a quick fix of one case: make the body right from the root"; "write the spec only, the code is for tomorrow"). **The code is made (2026-12-23), with its tests. It is not built in Unity yet, and the checks on the PC are still to be done.** It is a bug of `Scripts/Players/Human.cs`, and not of the NPC: a player who jumps at the same place gets the same (read from the code, not seen on the PC yet).

**What was seen.** In a run of the NPC in `Level_1` of `stemic` (`modio_move_20261222_133312.log`, at 24.74 and 25.36 seconds), the body jumped two times next to the line where two floors of one height meet (x `-0.25`). Each time the speed was `0` right after the first step of the jump, and the second time the body fell. In 9 runs the jump button was pressed 32 times, and these 2 are the only jumps that stopped.

| No. | Fact | Number |
| --- | --- | --- |
| 1 | The speed up after the first step of a good jump | `5.80` (`6.0` less one step of the pull down) |
| 2 | The same, in the 2 jumps that stopped | `0` |
| 3 | Where the body starts to touch the next floor, from the `0.15` between its middle and its side and the contact room `0.01` of each side | x `-0.170` |
| 4 | Where the 2 jumps started, and the step before | `-0.171` after `-0.165`, and `-0.174` after `-0.169` |

**The cause.** `DoUpdate.Grounded` is not the state of the body now. It is a mark that a first touch puts on, and only the jump button takes off. Four places in `Human.cs` put it on (the touch of a block, the touch of a ground, and two in Freeze). What comes from it:

| No. | What goes wrong | Seen in |
| --- | --- | --- |
| 1 | A touch of the next floor while the body goes up is taken as a landing, and the jump is stopped | the log and the code |
| 2 | The side or the under face of a ground puts the mark on | the code |
| 3 | A body that walks off an edge keeps the mark, so it can jump in the air | the code |
| 4 | Freeze puts the mark on in the air, at the side of a block | the code |
| 5 | `isUpOrDown()` looks at the height of 9 frames before, put to `0.1`: with the same speed down (`1.37`), one landing stopped the body and one did not | the log |

**The rule.** One part says if the body is on the ground, from its touches and the time without them.

| No. | The body | What it is |
| --- | --- | --- |
| 1 | Touched from under, and going up at `2.0` a second or less | On the ground |
| 2 | Touched from under, and going up at more than `2.0` a second | The touch is not taken |
| 3 | Touched at the side or from over only | The touch is not taken |
| 4 | No touch taken for `0.1` seconds or less | On the ground still |
| 5 | No touch taken for more than `0.1` seconds | In the air |
| 6 | The jump button is taken | In the air at once |
| 7 | In the air, and then row 1 | A landing: the body is stopped, on a ground and on a block in the same way |
| 8 | The body sleeps (Unity gives no touch call for it) | No change |
| 9 | Climbing, and on the ground | Rows 1 to 5 |
| 10 | Climbing, and in the air | No touch is taken, so the landing comes after the climb is ended |

**Why these numbers.**

1. `2.0`: the most seen on the ground is `0.93` (the end of a climb), and the least of a jump, by the code, is `4.60` (`4.8` less one step).
2. `0.1` seconds: the body leaves the floor for a short time when it only walks over a step or a line (`0.02` to `0.07` seconds, 5 times in 9 runs). A jump pressed then must not be lost.
3. In the 9 runs, a landing came 16 times with the up button held. The 14 that stop the body today were all in the air for `0.12` seconds or more, so all of them still stop. The other 2 (`0.14` and `0.18`) will stop too.
4. A first idea, to stop only a landing with a speed down of `1.0` or more, was wrong. At the end of a climb the body comes onto a block with a speed down of `0.64` or less, and it would have run on over the block (13 of the 16).

**The part, in `Scripts/Core/FootState.cs` (new, namespace `Germio.Core`, `public sealed class FootState`, no Unity, makes nothing after it is made):**

| No. | Name | What it does |
| --- | --- | --- |
| 1 | `const float UP_LEAST = 0.707f` | The least up part of a normal that is from under (45 degrees) |
| 2 | `const float RISE_MOST = 2.0f` | Rows 1 and 2 of the rule |
| 3 | `const float KEEP_SECONDS = 0.1f` | Rows 4 and 5 of the rule |
| 4 | `bool Grounded { get; }` | On the ground or not. `false` at the start |
| 5 | `bool Touch(float x, float y, float z, float rise, bool climbing)` | One touch of this step: the normal (from the piece to the body, its length `1`), and the speed up of the body. It gives `true` only for a landing |
| 6 | `void Step(float seconds, bool sleeping)` | Called at the start of each `FixedUpdate`. It ends the step before: a touch was taken, or `seconds` more have gone with none. When `sleeping` is `true`, no time goes |
| 7 | `void Leap()` | The jump button is taken: in the air at once |

A touch is from under when its own `y` is `UP_LEAST` or more, or when the normals of all the touches of this step, put together and made `1` long, have a `y` of `UP_LEAST` or more. The second half is for a body held between two edges with a small space between them (at a space of `0.25`, each normal has a `y` of `0.55` only). A sum shorter than `0.01` is from no way. No level of `stemic` has such a space today.

**What changes in `Scripts/Players/Human.cs`:**

| No. | Where | Change |
| --- | --- | --- |
| 1 | `OnCollisionEnter` of a ground or a block | The kind of the piece is read by name here, one time, and its id is kept in a `HashSet<int>`. Then the touch goes to `FootState.Touch` |
| 2 | `OnCollisionStay` | When the id is kept, the touch goes to `FootState.Touch`. No name is read, so nothing is made |
| 3 | The normal | `GetContacts` into one array of 8 made once; the normals put together and made `1` long. `rise` is `rb.linearVelocity.y` |
| 4 | A landing (`Touch` gives `true`) | The sound `Grounded`, `useGravity = true`, the speed made `0`, the angles x and z made `0`, and `OnGrounded`. In one method, for a ground and a block |
| 5 | The start of `FixedUpdate`, before every other stream | `FootState.Step(seconds: Time.fixedDeltaTime, sleeping: rb.IsSleeping())` |
| 6 | The jump button | `FootState.Leap()` in place of `DoUpdate.Grounded = false` |
| 7 | `DoUpdate.Grounded` | Given from `FootState.Grounded` after each of the three calls, in one method. The four places that put it to `true` go out |
| 8 | `isUpOrDown()` | Goes out |

`DoUpdate.Grounded` can still be set, as `tropika` sets it in two places of its own (`Human_Holdable.cs`), and its code must still build.

**What the player will feel:**

1. More than `0.1` seconds after walking off an edge, no jump can be made in the air.
2. To let go of the up button while falling does not stop the body in the air.
3. A walk from one block to the next one of the same height does not stop the body each time.

**Not in this task:**

1. `isDown()` in the stop of a jump still looks at the height of 9 frames before. The heights of the jumps of the NPC are made from it.
2. The two places in `tropika` that put the mark on.
3. `modio` has the same look at the normal (`Touch.SideOf`, `ContactEdge`). It is to be made one with this part after the check on the PC.
4. The `Observable.Timer` in the stop of a jump (`TASK-113`).

**How to check it — write these Red first, in `Tests~/CoreTests/FootStateTests.cs` (new, namespace `Germio.Tests.Core`), no Unity needed at all.** `Scripts/Core/FootState.cs` and the test file go in `Tests~/CoreTests/CoreTests.csproj`. "Air of n" is: `Step(0.02f, false)` one time to end the last touch, then n times more. "Floor" is `Touch(0f, 1f, 0f, rise: 0f, climbing: false)`.

| No. | Do | See |
| --- | --- | --- |
| 1 | Nothing | `Grounded` is `false` |
| 2 | Floor | It gives `true`, and `Grounded` is `true` |
| 3 | Floor two times in one step | The second gives `false` |
| 4 | Floor, `Leap()` | `Grounded` is `false` |
| 5 | Floor, `Leap()`, `Touch(0.47f, 0.88f, 0f, rise: 5.8f, climbing: false)` | It gives `false`, and `Grounded` is `false` (the bug that was seen) |
| 6 | The same with `rise: 4.6f` | The same (the least jump) |
| 7 | Floor, `Leap()`, `Touch(0f, 1f, 0f, rise: 0f, climbing: false)` | It gives `true` (the head was held, so the body did not go up) |
| 8 | `Touch(0f, 1f, 0f, rise: 0.93f, climbing: false)` | It gives `true` (the end of a climb) |
| 9 | `Touch(1f, 0f, 0f, rise: 0f, climbing: false)` | It gives `false`, and `Grounded` is `false` |
| 10 | `Touch(0f, -1f, 0f, rise: 0f, climbing: false)` | The same |
| 11 | `Touch(0.835f, 0.55f, 0f, ...)` alone | The same |
| 12 | Row 11, then `Touch(-0.835f, 0.55f, 0f, ...)` in the same step | The second gives `true` |
| 13 | Row 11, `Step`, then the second touch of row 12 | It gives `false` (not in the same step) |
| 14 | `Touch(1f, 0f, 0f, ...)`, then `Touch(-1f, 0f, 0f, ...)` in the same step | `Grounded` is `false` |
| 15 | Floor, air of 4 | `Grounded` is `true` (`0.08` seconds) |
| 16 | Floor, air of 7 | `Grounded` is `false` (`0.14` seconds) |
| 17 | Floor, air of 3, floor | The last gives `false` (a short time off the floor is no landing) |
| 18 | Floor, air of 7, floor | The last gives `true` |
| 19 | Floor, `Step(0.02f, sleeping: true)` 50 times | `Grounded` is `true` |
| 20 | In the air, `Touch(0f, 1f, 0f, rise: 0f, climbing: true)`, then floor | The first gives `false`, the second `true` |
| 21 | Floor, then 50 times `Step` and `Touch(0f, 1f, 0f, rise: 0f, climbing: true)` | `Grounded` is `true` all the time |
| 22 | 1000 times `Touch`, `Step` and `Leap` | `GC.GetAllocatedBytesForCurrentThread()` does not change |

And in `Tests~/CoreTests/HumanSourceTests.cs` (new), on the text of `Human.cs`:

1. The text `isUpOrDown` is not in it
2. The text `DoUpdate.Grounded = true` is not in it, and `DoUpdate.Grounded =` is in it one time only
3. `FootState` gets `Step(` before the first `AddForce(`
4. The stream of `OnCollisionStayAsObservable()` that calls `Touch(` holds no `Like(`

These tests hold the rule only. How it is tied to Unity is checked on the PC.

**Before row 1**, in the clone of the PC: `git checkout e57fe22 -- Scripts/Players/Human.cs` puts the old body back for the 10 jumps, and `git checkout HEAD -- Scripts/Players/Human.cs` puts the new one in after them.

**The check on the PC**, in this order:

| No. | What | Good when |
| --- | --- | --- |
| 1 | Before the change: 10 jumps over the line of `Level_1` (x `-0.25`, z `16.25`). The body is put at x `0.60`, `0.61`, up to `0.69`, facing `-x`; up and `y` are held, and `b` is pressed at the first place with x `-0.10` or less | 1 or more stops at once (near 3 are looked for: a step is near `0.1` long, so the 10 places go over all of one step). If none stops, the check itself is wrong, and is made right first |
| 2 | After the change: the same 10 jumps | None stops |
| 3 | After the change: the NPC, `Level_1` 3 runs, `Level_2` and `Level_3` 1 run each, after one run that is not counted | No jump stops at once, and no body runs on over a block at the end of a climb |
| 4 | The console of the editor | No error |

For rows 1 and 2, the buttons come from `PlayTraceDriver`. It reads `Logs/germio_check_<scene>.tsv` when that file is there, and the file of the master (`germio_master_<scene>.tsv`) when it is not, so the plays of the master are never written over. The file of the check is taken away after it.

**Done, once**: the tests are green, the four checks on the PC are good, and the words on Freeze in `docs/npc_input_compat_checklist.md` say the new state.

### TASK-116

Put in on 2026-12-25, on the GO of the master. He played `tropika`, and the body went through blocks and walls when it was run into them hard.

**The cause, read from the code.** When a body is stopped at the side of a block, "Freeze" in `Scripts/Players/Human.cs` puts it in another place by the transform: `0.12` meter down or `0.24` meter up in one step of the engine, and that for each block that it touches. Nothing looked if there was room. The body is `0.15` meter from its middle to its side, so its middle was in the floor after one or two steps, and the engine then sends it out on any side. The reach of a block is made for blocks 1 meter high, and `tropika` has blocks up to 9 meters high.

| No. | Part | What it does now |
| --- | --- | --- |
| 1 | `Scripts/Core/ShiftRoom.cs` | Says if a body may be shifted: it may touch a thing (`0.02` meter), and come out of one, but not go deeper. A long shift is cut into parts of `0.03` meter |
| 2 | `Scripts/Players/BodyShift.cs` | Shifts the body as far as there is room. A game may use it too |
| 3 | `Scripts/Players/Human_Extensions.cs` | `MoveUp`, `MoveDown` and `MoveLeftOrRight` go by it |

How far and when Freeze shifts a body is as before. Where there is room, a game plays as it did.

**Done, once**: `CrashWalk` of `tropika` runs the body into walls in all 24 levels. With the old code it has to go through some, and with this code through none. Then `stemic` is played one time.

### TASK-117

Put in on 2026-12-26, on the word of the master, while he played `tropika`: the controller does nothing at times, and after a look around the camera does not come back and the buttons do nothing.

**The causes, read from the code.** Neither was seen on the PC yet.

| No. | Where | What it did | What it does now |
| --- | --- | --- | --- |
| 1 | `mapGamepad()` | It looked only at the first name of `Input.GetJoystickNames()`. A pad that goes off leaves an empty name in its place, and when it comes back its name is after that. So the keys were read, and not the pad, till Unity was started again | It looks at all names |
| 2 | `PadPick.Of` | On Windows, a pad with no name gave the keys | On Windows, a pad that is there is read. The name says nothing |
| 3 | `mapGamepad()` | Only `Gamepad.current` was looked at | When that one has gone, the first pad that is there is read |
| 4 | `CameraSystem.cs` | The look ended only in the one frame of the release of the button. When the pad went, or another one was read, that frame did not come. `Look` was on for ever, and with it all walking, turning and jumping were off | The look ends when the button is not down |

Number 4 is the reason for the second word of the master, and it comes out of the same change of pad as the first one.

**Done, once**: `ClimbWalk` of `tropika` takes the buttons away in the middle of a look, and the camera comes back and the cat walks. Then the master plays with a pad that was off and on again. `stemic` has the same code, and is played one time.

### TASK-118

Put in on 2026-12-27, on the GO of the master. `tropika` goes to a phone for the first time.

**The cause, read from the code and not seen on a phone.** On Android `Application.streamingAssetsPath` is an address inside the package of the game (`jar:file://...`). `File.Exists` gives `false` for it, so `Storage.LoadAsync` gave `null`, and `Store` went on with an empty Scenario. No button of a title did a thing, and nothing was told. `SaveSnapshot` wrote to the same address, which stops with an error.

| No. | Part | What it does now |
| --- | --- | --- |
| 1 | `Scripts/Core/ShippedFile.cs` | Reads a file that ships with a game, with the request of Unity when it is inside a package, and with `File` when it is in a folder |
| 2 | `Storage` | Reads the Scenario by it. The Snapshots go to `persistentDataPath` when the folder of before is inside a package. On a PC nothing changes |
| 3 | `Store.IsLoaded`, `GameSystem` | An error is told when no Scenario is found or it cannot be read |

Open: `Vault` reads `germio_key.bin` in the old way, so `germio.dat` does not work on Android. No game uses it there.

**Done, once**: on a phone, `tropika` goes from its title to `Level_1_1` and on. Then `stemic` is played one time on the PC.

### TASK-119

Put in on 2026-12-27, on the word of the master, who played `tropika` on a phone: one press of select goes on by two or three levels.

**The cause, read from the code.** The next scene opens while the finger is still on the glass. The buttons of a phone and what looks for touches are made new in each scene, and Unity takes a finger that it has not seen yet as a new touch. So the same press goes on in each scene till the finger goes. A controller has no such thing, so it was not seen on the PC.

| No. | Part | What it does now |
| --- | --- | --- |
| 1 | `Scripts/Core/OldFingers.cs` | Knows the fingers that were there before the scene, till they go. Says which buttons have to wait: all but the cross and the one to run |
| 2 | `Scripts/ButtonWait.cs` | For such a finger the button is not there. For a new one it is |
| 3 | `InputMapper.Start()` | Puts it on the buttons of each scene, so a game has nothing to do |

**Done, once**: on a phone, select is held down for 1.5 seconds in `Parts_1_1` of `tropika`, and the game goes to 1-2 and stays there. Then `stemic` is played one time on a phone.

### TASK-120

Put in on 2026-12-28, on the word of the master, who played `tropika`: the sound of a piece is cut, or is not there at times.

**The cause, read from the code.** `SoundSystem` had one source for all sound effects, and stopped it before most of the sounds. A landing, a jump or a climb while the short sound of a piece was there ended it.

| No. | Part | What it does now |
| --- | --- | --- |
| 1 | `Scripts/Core/SoundPlaces.cs` | Says which source plays the next sound: a free one, and if there is none, the first one that came and is not kept. One sound is there two times at most. It takes no new memory in a play, and a test measures that |
| 2 | `Scripts/Systems/SoundPlayer.cs` | Has 8 sources for short sounds and 8 for sounds that go on, all made at the start. A sound of the two sorts can be louder and higher. One that goes on may have no end. A pause holds the ones that go on |
| 3 | `SoundSystem` | Plays by it, with the same calls as before, so a game has nothing to do. `Player` gives it to a game for its own sounds. With `Instead` a game takes over the sounds that are played here. When it is empty, all is as before |

A short sound is not cut by another one any more, so in `stemic` two sounds can be there at once where one was cut before.

**Done, once**: in Unity, a piece is taken in the air right before a landing, on a landing, in a climb, and with a thing in the hands before a jump, and its sound is there to its end each time. Then `stemic` is played one time.

### TASK-121

Put in on 2026-12-28, on the word of the master. In `tropika` the cat is sent to the side, and fast, when it goes at a wall that no hand holds. He said: first a trial at home, in Unity, and then the code.

**The cause, read from the code and not measured.** `Human.cs` pushes the body to the front with 90 all the time, a wall or not. With `friction` on the wall the body stays up on it. `tropika` took the `friction` away, and then all of the push that is not straight at the wall goes to the side. On paper, 5 degrees off is enough.

**The rule to try.** The body is not pushed the way it cannot go.

| No. | Where the body is | The push |
| --- | --- | --- |
| 1 | It touches no wall, on the floor or in the air | As now, with no change at all. The master: this is how a landing is put right in the air |
| 2 | At a wall, 31 degrees off or less | 0 |
| 3 | At a wall, more than that | Only the part that goes along the wall |
| 4 | Its feet are over the edge, or on the corner of it | As now, from the next step (0.02 seconds) on, so that it gets onto the floor there |

What the body touches is read again in each step, and nothing is kept from the step before. Only a side that is near to straight up is a wall.

What goes with it:

1. `Freeze` takes a body up at a block when its speed is 0, and that comes from the push. It has to be told by the block in front.
2. `tropika` takes out `wall.physicMaterial` and `setSides()`, if a jump is still high enough. A plate at 3.5 meters has only 0.16 meters to spare on paper. If it is not, they stay.

The trial, at home:

| No. | Game | What is looked at |
| --- | --- | --- |
| 1 | `tropika` | Run and jump at rock and at the blue wall, straight on and from the side. The cat is not sent to the side |
| 2 | `tropika` | A jump before a wall and onto the edge over it. A landing put right in the air. The plate at 3.5 meters |
| 3 | `tropika` | Up onto a block in the air. From rock to a block in the air beside it |
| 4 | `stemic` and `sn2` | A leap at a block and up onto it, beside how it is now |
| 5 | All three | If the body shakes at a wall |

Nothing is pushed before the master has said that it is good.

**The word of the master, on 2026-12-30:** he played `tropika` with it from 2026-12-28 on, on the PC and on the phone, and there is nothing wrong with it. So it is in now: `Scripts/Core/WallPush.cs`, and `Human.cs` with it. Row 4 of the trial, `stemic` and `sn2`, is not done yet.

**Ideas that were put aside on the same day:** a push of 8 and 6.5 as in `super-nekokun` (the body stops when it runs along a wall), and to take away only the way to the side (it would be one more change over the two that are there).

### TASK-122

Put in on 2026-12-28, on the word of the master: the turn of the cat in `tropika` does not look right. A turn was at its most in the moment that a button went down, and over in the moment that it was up. He wants three things in it, none of them too much, and values that he is able to change.

| No. | Part | What it does now |
| --- | --- | --- |
| 1 | `Scripts/Core/TurnStep.cs` | Gives how fast a body turns in each frame. It takes no new memory, and a test measures that |
| 2 | `Human.cs` | Has `TurnStart` and `TurnEnd`. They are 0, so a game that asks for nothing turns as before. In the air it is at once for all games, so that a landing can be put right |

The lean of the cat and the camera that comes a little later are in `tropika`.

**Done, once**: the master has seen it in `tropika`, and `stemic` turns as before.

### TASK-123

Put in on 2026-12-28, on the word of the master, for later. Code comes into this repository only after it has shown in games that it is good. Till then it has a place of its own, so that no game has a copy of it.

**What is settled:** code goes up to Germio when it has shown itself, and not before. The name of the repository is for the master to give.

An idea, not settled:

| No. | Place | What is in it |
| --- | --- | --- |
| 1 | A game | Its levels, its data, and what only it does |
| 2 | The draft | What a second game takes from the first one: the climb, the push, the hold, the swim, enemies, the camera. A game names the version that it uses |
| 3 | Germio | What two games have used, what the master has said yes to, and what has tests |

The way there: put the code of `sn2` and `tropika` side by side, use the draft in `tropika2` first, then in `sn2`. `tropika` stays as it is till it is sold, and `stemic` stays the one that others are looked at beside. Begin after `TASK-121`.

### TASK-124

Put in on 2026-12-31, on the GO of the master. `germio` is to be a frame for any game, with the play of it in JSON. This is the first of five steps. It puts in no new word for the JSON: it makes the code do what the papers say. The four games go on with their JSON as it is.

| No. | Part | Before | Now |
| --- | --- | --- | --- |
| 1 | `Store.DispatchTrigger` | A condition with `history.*` was always false | The history of the Snapshot is given to it |
| 2 | `Evaluator` | `history.count` with no number beside it was true for 0 entries, inside `&&`, `\|\|` or `!` | It is true for one entry or more, in any place |
| 3 | `Store.BeginSnapshot` | At the very first start the values of `initial_state` were gone | The Snapshot begins with a copy of them |
| 4 | `Storage.LoadSnapshotAsync` | A file that was cut off gave a fault, and the game did not begin | The file is put aside, and the game begins |
| 5 | `SafeFile` | A file was written over in its place | The new one is whole on the disk before the old one goes |
| 6 | `Despawn` | The code read the scene again, and then asked the rules | The rules are asked first. The scene is read again only when no rule goes to a scene |

The next four steps: values that are kept from scene to scene (`keep`), rules of a node that work in its children, `next` that moves, and more triggers. Each one waits for its own GO.

Open: the actor of an entry (`TASK-074` and the rest of `TASK-075`).

**Done, once**: `tropika` is played on a phone from its title to the end of 1-1, and `stemic` one time on the PC, with a fall in each. The master wants one play for all five steps, at the end (2026-12-31).

### TASK-125

Put in on 2026-12-31, on the GO of the master for steps 2 to 5. A new list in `germio.json`, `keep`, names the values that go from scene to scene. What it does in each case is in `docs/save_data_spec.md`, 4.1.1.

| No. | Case | Answer |
| --- | --- | --- |
| 1 | All values stay without being named | No. `stemic` has a flag that would then leave a level out at once |
| 2 | A rule of the way in changes a value that is not kept | It is there in that scene. Before, it was gone |
| 3 | A value is written at each change | No. The disk would stop the play for a moment. It is written when a scene is left |
| 4 | The file of a player is older than the game | A new name has its first value |
| 5 | The four games, with no `keep` | They go as before: 6,000 scenes with signals by chance are the same before and after |

**Done, once**: a game with a value in `keep` is played in Unity: over two scenes, over a fall, and over a new start.

### TASK-126

Put in on 2026-12-31, on the GO of the master for steps 2 to 5. `tropika` has 278 rules that go to a scene, and many are the same in each level. Now one rule at the node above is enough for those. The points are in `docs/dsl_spec.md`, 1.1.

| No. | Case | Before | Now |
| --- | --- | --- | --- |
| 1 | A rule of a node above | No one asked it, and nothing said so | It works |
| 2 | Two rules of one signal go to a scene | The two scenes were read, one after the other | Only the first |
| 3 | A rule after the one that goes away | It worked on the values of the next scene | It works on those of its own scene |
| 4 | Two ways in that send to each other | The game stopped with a fault | It stops after 16 nodes |

The four games have no rule at a node above, and go as before: 6,000 scenes with signals by chance are the same. A signal with no `condition` makes no memory, as before.

**Done, once**: a game with a rule at the node above its levels is played in Unity.

### TASK-127

Put in on 2026-12-31, on the GO of the master for steps 2 to 5. `next` was in the file and in the book of patterns, and did nothing in a game. When it goes is in `docs/dsl_spec.md`, 1.2.

| No. | Part | Before | Now |
| --- | --- | --- | --- |
| 1 | `Store` | `next` was not looked at | After the rules of a signal, the first entry that is true is taken |
| 2 | `Evaluator` | A condition was read again at each signal, with new memory each time | Its tree is made one time. 0 bytes for each signal after that |
| 3 | `history.last(...).timestamp > 100` | Always false, though the paper said it works | It works |
| 4 | `Validator` | V012 called a round from the title to a level and back an error | Only a round with no condition is one. V040 tells of an entry that never goes |
| 5 | The book of patterns | It said "do not follow these patterns" | A test goes through all of them. 5 patterns had to be put right |

The four games have no entry in `next`, and go as before: 6,000 scenes with signals by chance are the same.

**Done, once**: a game goes on by an entry of `next` in Unity.

### TASK-128

Put in on 2026-12-31, on the GO of the master for steps 2 to 5. This is the last of the five steps. Where each signal comes from is in `docs/dsl_spec.md`, 1.3. The pattern 8.3 of the book is a level with a time, coins and a fight, with no code.

| No. | Part | What it does |
| --- | --- | --- |
| 1 | `EverySecond` | Adds up the time of the frames. `GameSystem` sends `_on_every_second` with it, with no memory made |
| 2 | `TouchSignal`, `GoneSignal` | Two parts for a scene, with the name of the signal in them |
| 3 | `GameSystem.SceneReader` | The door for a game that reads its scenes ahead, as `tropika` has to |
| 4 | `GameSystem.KeepNow` | Writes the values in `keep` at once. `tropika` needs it when a door opens, as a player may leave the game at that moment |
| 5 | The first signal of a scene, and the text for the log at a notify | Found by going through all of it again: 296 bytes, and a text in each frame at a door that stays shut. Both are 0 now |
| 6 | `OldWords` | `level_clear`, `is_beat`, `player_at_home` and `vol_home` in one file. `Home` and `NoticeSystem` take other words from a scene |

Open: V007 and V008 tell of 167 things in the rules of `tropika` that are all right. So a true warning is not seen among them.

Open: `GameSystem.Home`, `GameSystem.Beat` and `OldWords` are still there, because the code of `stemic`, `sn2`, `flugi` and `tropika` uses them. Each game gives them up when it is moved, and the last one takes them away. That was done with `TASK-131`.

**Done, once**: `tropika` is built with these parts and played, and a scene in Unity shows that `GoneSignal` is quiet when a scene ends.

### TASK-129

Put in on 2026-12-31, on the GO of the master. With `TASK-125` the values begin again in each scene, and the assistant had not seen that a rule with `once` did not. So a door that was shut again after a fall stayed shut for ever. How long `once` holds now is in `docs/dsl_spec.md`, 1.4.

| No. | Part | Before | Now |
| --- | --- | --- | --- |
| 1 | A level is played again, or read again after a fall | A rule with `once` never fired again | It fires one time in each play |
| 2 | Two rules with the same `id` in two nodes | Only the first of them fired | Each of them fires |
| 3 | The command of a rule sends the same signal | The rule fired again inside of itself | It fires one time |
| 4 | More than 1000 things in the history | The rule fired again in the middle of a play | It does not |
| 5 | A game that keeps nothing reads a scene again | What was new in the history was gone, so "help after 5 falls" never came | It is written |
| 6 | A new game | No way to clear the history | `reset_history`, in the browser editor too |

All six were seen as faults in the tests first. The four games have no rule with `once`, and go as before: 6,000 scenes with signals by chance are the same. A rule that has fired makes no memory at the next signal.

Open: `history.time_since` gives the time at which a thing was, and not the time since then. That time begins again from 0 with each start of the game. No game uses it.

**Done, once**: a game with a rule with `once` is played in Unity.

### TASK-130

Put in on 2026-12-31, on the GO of the master, who said: all rules of play go into the JSON of Germio. The rules of `sn2` were written as JSON first, and three things could not be said. How they work is in `docs/dsl_spec.md`, 1.5 to 1.7.

| No. | What a game needs | Before | Now |
| --- | --- | --- | --- |
| 1 | One level needs five keys, and the others three | A rule for each level, and nothing when the game began right there | `initial_state` in the node |
| 2 | Points for the time that is left | Only C# could do it | `from` in `update_counter` |
| 3 | Safe for one second after a blow | Only C# could do it, since `_on_every_second` is not one second after the blow | `request_signal` with `after` |
| 4 | Three things that hit, and one answer to them | The same rules three times | `request_signal` with no time |
| 5 | A fault in the file | It was seen only by one who opened the Dashboard | The Console tells of each error when a scene begins in the editor |

A fault of the browser editor was seen on the way. It wrote `Subtract`, and the game knows `Sub`. A rule with `Sub` that was opened and saved there came out as `Add`. Both are right now.

The three things make no memory in the middle of a play. The four games go as before: 6,000 scenes with signals by chance are the same.

**Done, once**: `sn2` goes by them and is played in Unity.

### TASK-131

Put in on 2026-12-31, on the GO of the master. All four games say in their JSON when a level ends. So the home of one game, and the "beat" of another, have no place in a frame for all.

| No. | Part | Before | Now |
| --- | --- | --- | --- |
| 1 | `GameSystem.Home` and `HomeReturned` | The home part set them, and two games set them from their code | `FireLevelEnded`, `LevelEnded` and `HasEnded`. The game calls the first when its rules say that the level has ended |
| 2 | `GameSystem.Beat` | `flugi` had to set it, or its home did nothing for a machine | It is gone |
| 3 | `Home` | It looked at `Beat` for a machine | It sends its signal for each touch, and the condition of the rule says when it counts |
| 4 | The signal `vol_home` | A name that says nothing | `home_touched` |
| 5 | The flags `player_at_home` and `is_beat` | Germio set them in each game | Germio sets no flag by itself |
| 6 | `OldWords.cs` | Four words of single games | The file is gone. The home part and the text part have one word each for a scene that gives no other |

A game that is not moved does not build with this. `stemic`, `sn2`, `flugi`, `tropika` and `modio` were changed on the same day.

**Done, once**: the four games build in Unity, and `stemic`, `sn2` and `flugi` are played there from the title to the ending.
