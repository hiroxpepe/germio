# Germio Save Data Format

> **Version**: 3.0 (after Phase 5.8 v2)
> **Schema Version**: 1
> **Format**: JSON (through Newtonsoft.Json), or bytes encrypted with
> AES-CBC
> **Last updated**: 2026-12-23

Phase 5.8 v2 brought in separate files for the Scenario and the Snapshot.
The single-file form (`germio.json`, used in v2.x and earlier) is no
longer used.

---

## 1. File Layout

### 1.1 The files

| File | Mode | Holds | Can an LLM edit it |
| --- | --- | --- | --- |
| `StreamingAssets/germio.json` | while building / plain text | the Scenario (the fixed definition) | YES |
| `StreamingAssets/germio.dat` | a finished build / encrypted | the Scenario (AES-CBC) | NO |
| `StreamingAssets/snapshot_{slot}.json` | while building / plain text | the Snapshot for that `slot` (a whole number) | NO |
| `StreamingAssets/snapshot_{slot}.dat` | a finished build / encrypted | the Snapshot for that `slot` (AES-CBC) | NO |
| `StreamingAssets/germio_key.bin` | (either) | the AES key (a fallback) | NO |

### 1.2 Splitting the work: Scenario against Snapshot

**`germio.json` (the Scenario)**:

+ **the fixed definition**, built and edited by an LLM
+ the Node tree (the scenario's own shape), plus the starting State
+ **read only**, while the game runs
+ its Schema was made public in Phase 4
  (`https://germio.dev/schemas/germio.schema.json`)

**`snapshot_{slot}.json` (the Snapshot)**:

+ **the changing data**, written by the running game itself
+ the State right now, plus the History of what has happened
+ each save slot stands on its own (`slot` is a whole number; the code as
  it stands uses slot 0, but any number of 0 or more works)
+ its schema is for internal use only; it is not made public

### 1.3 The order it tries to load a file

`Storage.LoadAsync()` (for the Scenario):

1. try `germio.json`
2. if that is not found, try `germio.dat`
3. if neither is found, give back `null` (the state of a first launch)

`Storage.LoadSnapshotAsync(slot)`:

1. try `snapshot_{slot}.json`
2. if that is not found, try `snapshot_{slot}.dat`
3. if neither is found, give back `null` (a fresh, new slot)

**A file that cannot be read (TASK-124).** A file may be cut off in the
middle, when a phone goes off just then. `LoadSnapshotAsync` puts such a
file aside as `snapshot_{slot}_broken.json`, and goes on to the next
step, so a game always starts.

**How a Snapshot is written (TASK-124).** It goes into
`snapshot_{slot}_new.json` first. Only when all of it is on the disk is
the old file taken away, and the new one gets its name. When the game ends
between the two, the next start finds the new one, and uses it. So there
is a whole file at any time.

**A fresh slot (TASK-124)** begins with a copy of `initial_state`. A value
that is given there is there from the first scene on.

**On an Android phone (TASK-118)** the files that ship with a game are
inside the package of the game. `ShippedFile` reads the Scenario out of it.
Nothing may be written there, so the Snapshots are in
`Application.persistentDataPath` on such a phone. On a PC all files are
where the table in 1.1 says. When no Scenario is found, `GameSystem` tells
an error, in a finished build too.

### 1.4 Setting your own path, with base_path

`Storage.LoadAsync` and `Storage.SaveAsync` (the Scenario ones only) take
an optional `base_path` argument; if you leave it out, it falls back to
`Directory.GetCurrentDirectory()`. The Snapshot versions
(`LoadSnapshotAsync` / `SaveSnapshotAsync` / `SaveSnapshot` /
`SnapshotExistsAsync` / `DeleteSnapshotAsync`) do **not** take a
`base_path` at all — they always work out their own path (1.3):

```csharp
await Storage.LoadAsync(base_path: Application.persistentDataPath);
await Storage.SaveSnapshotAsync(snapshot: snap, slot: 1);  // the Snapshot APIs do not take base_path
```

### 1.5 Choosing between encrypted and plain text

| Case | Scenario | Snapshot |
| --- | --- | --- |
| while building it, or an LLM editing it | plain text (`germio.json`) | plain text (`snapshot_{slot}.json`) |
| a finished release | encrypted (`germio.dat`) | encrypted (`snapshot_{slot}.dat`) |
| editing it on a server | edit it as plain text, then ship it encrypted | not used (the running game builds this on its own) |

---

## 2. Keeping the Schema in Step, Across Versions

### 2.1 The schema_version field

`Scenario.schema_version` and `Snapshot.schema_version` are both a whole
number (`1`, by default):

| Value | Germio version | What it means |
| --- | --- | --- |
| `1` | v3.0 and later (after Phase 5.8 v2) | the form used now (a recursive Node, with the Snapshot split apart) |

Note: Phase 5.8 v2 brought a schema change that breaks older files. There
is no way to bring an earlier version (close to `0`) up to date on its
own. The `Migrator` class was taken out.

### 2.2 Bringing an old-form file up to date

If you hold a `germio.json` in the v2.x form or earlier (with
`worlds[]`/`levels[]`), it must be turned into the new form by hand, or
with help from an LLM. See §5 for the rules to convert by.

### 2.3 Staying open to future changes

If `schema_version: 2` or a later number is ever brought in, building a
`Migrator` again will be looked at. Once the schema is made public in
Phase 4, a change that breaks old files should be avoided from then on.

---

## 3. Examples of the JSON's Shape

### 3.1 germio.json (the smallest one that works)

```json
{
  "schema_version": 1,
  "initial_state": {
    "flags": {},
    "counters": {},
    "inventory": {},
    "current_node": "title",
    "current_team": "",
    "persistence": {}
  },
  "root": {
    "id": "game",
    "name": "Game Root",
    "kind": "world",
    "scene": "",
    "children": [
      {
        "id": "title",
        "name": "Title Screen",
        "kind": "title",
        "scene": "Title",
        "children": [],
        "next": [
          { "id": "stage_01", "condition": "" }
        ],
        "rules": []
      },
      {
        "id": "stage_01",
        "name": "Stage 01",
        "kind": "level",
        "scene": "Stage_01",
        "children": [],
        "next": [],
        "rules": []
      }
    ],
    "next": [],
    "rules": []
  }
}
```

### 3.2 snapshot_1.json (an example, mid-game)

```json
{
  "schema_version": 1,
  "state": {
    "flags": {
      "tutorial_completed": true,
      "stage_01_cleared": true
    },
    "counters": {
      "score": 1500,
      "_session_count": 1,
      "_total_play_time": 245.7
    },
    "inventory": {
      "key_a": 1
    },
    "current_node": "stage_02",
    "current_team": "",
    "persistence": {
      "save_slot": "slot_1"
    }
  },
  "history": {
    "entries": [
      { "kind": "node_enter", "target_id": "title", "timestamp": 0.0 },
      { "kind": "node_enter", "target_id": "stage_01", "timestamp": 12.8 },
      { "kind": "rule_fire", "target_id": "rule_clear_s1", "timestamp": 145.3 },
      { "kind": "node_enter", "target_id": "stage_02", "timestamp": 148.1 }
    ],
    "max_entries": 1000
  }
}
```

---

## 4. Every Field, in Full

### 4.1 Scenario (the root)

| Field | Type | Needed | Default | What it is |
| --- | --- | --- | --- | --- |
| schema_version | a whole number | yes | 1 | the schema's own version |
| initial_state | State | yes | (empty) | the State the game starts with |
| keep | a list of strings | no | [] | the names of the values that go from scene to scene (4.1.1) |
| root | Node | yes | (empty) | the top of the scenario's own tree |

#### 4.1.1 keep: the values that go from scene to scene (TASK-125)

```json
"initial_state": { "counters": { "coin": 0, "time": 60 } },
"keep": ["counters.coin"]
```

A name is a group and a key: `flags.x`, `counters.x`, `inventory.x` or
`persistence.x`. Here the coins stay, and the time is 60 again in each
scene. A file with no `keep` keeps nothing.

| No. | When | A value in `keep` | All others |
| --- | --- | --- | --- |
| 1 | A rule goes to a scene | Goes with it, and is written to the disk | Have the values of `initial_state` again |
| 2 | The rules of the way in (`_on_enter_node`) | They see it, and what they change stays | They see `initial_state`. What they change is there in that scene |
| 3 | A fall, and the scene is read again | Stays, and is written to the disk | Are as they were when the scene began |
| 4 | The game ends in the middle of a scene | Has the value of the last row 1 or 3 | Are gone |
| 5 | The game starts | Has the value of the file | Have the values of `initial_state` |
| 6 | `reset_counters` and the others like it | Is 0, `false` or no text from then on | The same, till the next scene |
| 7 | A new name in a game that is out, and the file of a player does not have it | Has the value of `initial_state` | |

A scene counts when it is left. So a coin that was taken is not in the
file till then (row 4). At a great moment, such as a level that is done,
the code of a game calls `GameSystem.KeepNow`, and the values are written
at once. It is not for each coin: a write may take longer than a frame.

The history is written at the same time as the values, and it stays when
a scene is read again. A game that keeps nothing writes a file after a
fall only when something new is in the history. `reset_history` takes all
of it away.

A game that reads a scene by itself, and not by a rule, leaves this way:
its values are gone. It has to call `GameSystem.ReadSceneAgain`, or a rule.

### 4.2 Node (a tree that can hold more of itself)

| Field | Type | Needed | Default | What it is |
| --- | --- | --- | --- | --- |
| id | a string | yes | "" | unique across the whole Scenario |
| name | a string | no | "" | the name shown to a player |
| kind | a string | yes | "" | a type label ("world", "level", "title", "ending", "boss", "shop", or any word you choose) |
| scene | a string | needed for a leaf | "" | the Unity Scene's own name |
| initial_state | State? | no | (none) | the first values that hold only in this node and those under it (`docs/dsl_spec.md`, 1.5) |
| children | `List<Node>` | no | [] | the child nodes (empty means this is a leaf) |
| next | `List<Next>` | no | [] | where the game goes when a state is reached |
| rules | `List<Rule>` | no | [] | the rules that work in this node, and in all nodes under it |

**Limits on the node tree**:

+ a hard limit of 10 layers deep (`Env.MAX_NODE_DEPTH`)
+ a warning past 5 layers deep (`Env.warning_node_depth`, which can be
  set)
+ a loop back to an earlier node is not allowed (checked by Validator
  V026)

### 4.3 Next (a transition)

| Field | Type | Default | What it is |
| --- | --- | --- | --- |
| id | a string | "" | the target Node's own ID |
| condition | a string | "" | a DSL string. When it is true, the game goes there (`dsl_spec.md`, 1.2). An empty one never goes by itself |

### 4.4 Rule

| Field | Type | Default | What it is |
| --- | --- | --- | --- |
| id | a string | "" | the rule's own ID (unique within its Node) |
| trigger | a string | "" | the ID it fires on (a Zone's `zone_id`, or a signal from the Bus) |
| condition | a string | "" | a DSL string |
| command | Command | (empty) | the action taken once the rule fires |
| once | a bool | true | if true, this fires one time from the start of a scene to its end (`docs/dsl_spec.md`, 1.4). It is not written in the save file |

### 4.5 Command

Set exactly **one** state-changing field below to something other than
`null`; `request_notify` may be set on its own, or alongside one of them,
since it changes no saved state:

| Field | Type | What it is |
| --- | --- | --- |
| set_flag | SetFlag? | sets a flag to true or false |
| update_counter | UpdateCounter? | adds to, takes from, or sets a counter. With `from`, the number comes from another value (`docs/dsl_spec.md`, 1.6) |
| update_inventory | UpdateInventory? | puts an inventory count up or down |
| request_transition | string? | asks to move to the given Node ID |
| request_signal | RequestSignal? | sends a signal, right after the rules of now or some seconds later (`docs/dsl_spec.md`, 1.7) |
| request_notify | string? | asks for a one-time notify; a free-form id the game gives meaning to. Changes no saved state |
| set_persistence | SetPersistence? | sets one key and value in persistence |
| record_event | RecordEvent? | records any event you choose, into the History |
| reset_flags, reset_counters, reset_inventory | a bool | clears all of that group, also what is in `keep` |
| reset_history | a bool | clears the History. It comes before `record_event` of the same command |

### 4.6 State (what the changing state holds)

| Field | Type | Default | What it is |
| --- | --- | --- | --- |
| flags | Dict<string, bool> | {} | bool flags |
| counters | Dict<string, float> | {} | number counters |
| inventory | `Dict<string, int>` | {} | how many of each item |
| current_node | a string | "" | the current Node's ID (renamed from `current_scene` in Phase 5.8) |
| current_team | a string | "" | which side is deciding right now |
| persistence | Dict<string, string> | {} | any data that is to last, key by key |

**Counter keys set aside for a special use** (Phase 5.8 v2):

+ `_session_count`: how many times the game has been started, read by
  `history.session_count()`
+ `_total_play_time`: the total time played, added up in seconds, read
  by `history.total_play_time()`

### 4.7 Snapshot (the root of the changing data)

| Field | Type | Default | What it is |
| --- | --- | --- | --- |
| schema_version | a whole number | 1 | the schema's own version |
| state | State | (empty) | the values with which the scene of now began |
| history | History | (empty) | the log of what has happened |

### 4.8 History

| Field | Type | Default | What it is |
| --- | --- | --- | --- |
| entries | a list of `HistoryEntry` | [] | the event log, in the order things happened |
| max_entries | a whole number | 1000 | the most entries kept (past this, the first one in is dropped) |

### 4.9 `HistoryEntry`

| Field | Type | Default | What it is |
| --- | --- | --- | --- |
| kind | a string | "" | the kind of event ("node_enter", "node_exit", "rule_fire", or any word you choose) |
| target_id | a string | "" | what it happened to (a Node's ID, a Rule's ID, and so on) |
| timestamp | a float | 0.0 | seconds passed since the session began |

**Which `kind` values are recorded on their own, and which by hand** (see
`docs/dsl_spec.md` §6 for the same note):

+ `rule_fire`: **recorded on its own.** `Store.DispatchTrigger` writes one
  entry every time a `once=true` rule fires (`target_id` is that rule's
  own id).
+ `node_enter` / `node_exit` / `node_fail` / any word you choose: **only
  by hand.** The running game does NOT record these on its own. Use a
  Rule whose `command` is `record_event` to write them yourself. If a
  scenario leans on `history.count(kind=node_enter, ...)` with no
  matching `record_event` Rule, the count stays at `0` forever.

---

## 5. Rules for Converting from the Old Form (v2.x to v3.0)

Converting from a `germio_config.json` in the v2.x form or earlier (with
`worlds[]`/`levels[]`).

### 5.1 What maps to what

| v2.x (old) | v3.0 (now) |
| --- | --- |
| `germio_config.json` (the file name) | `germio.json` |
| `germio_config.dat` (the file name) | `germio.dat` |
| `germio_config.schema.json` | `germio.schema.json` |
| `worlds: [{id, levels: [...]}, ...]` | `root: {kind: "world", children: [{kind: "world", children: [...]}, ...]}` |
| `worlds[i].levels[j]` | `root.children[i].children[j]` (add `kind: "level"` to each level) |
| `state: {current_scene: "x", ...}` | `initial_state: {current_node: "x", ...}` (the changing data is now split off, into `snapshot_{slot}.json`) |
| `state.fired_rules: [...]` | (taken out) — its place is now taken by `Snapshot.history.entries[].kind="rule_fire"` |
| (none) | a new `Snapshot { schema_version, state, history }` is added |

### 5.2 An example, converted

**v2.x (old)**:

```json
{
  "schema_version": 1,
  "state": {
    "flags": {},
    "counters": {},
    "current_scene": "lv_01",
    "fired_rules": []
  },
  "worlds": [{
    "id": "w_main",
    "levels": [
      { "id": "lv_01", "next": [...], "rules": [...] }
    ]
  }]
}
```

**v3.0 (now)** — the Scenario part (`germio.json`):

```json
{
  "schema_version": 1,
  "initial_state": {
    "flags": {},
    "counters": {},
    "inventory": {},
    "current_node": "lv_01",
    "current_team": "",
    "persistence": {}
  },
  "root": {
    "id": "w_main",
    "name": "Main World",
    "kind": "world",
    "scene": "",
    "children": [
      {
        "id": "lv_01",
        "name": "Level 01",
        "kind": "level",
        "scene": "Lv_01",
        "children": [],
        "next": [...],
        "rules": [...]
      }
    ],
    "next": [],
    "rules": []
  }
}
```

**v3.0 (now)** — the Snapshot part (`snapshot_1.json`, built by the
running game itself):

```json
{
  "schema_version": 1,
  "state": {
    "flags": {},
    "counters": {},
    "inventory": {},
    "current_node": "lv_01",
    "current_team": "",
    "persistence": {}
  },
  "history": {
    "entries": [],
    "max_entries": 1000
  }
}
```

### 5.3 Nothing turns the old form into the new by itself

The `Migrator` class was **taken out** in Phase 5.8 v2. Why: the schema
was not yet public, so there was no promise to outside users to keep
their old files working.

For a file in the old form, change it by hand, or ask an LLM (Claude or
`GPT-4`) to do it for you.

---

## 6. Encryption

### 6.1 The method used

AES-CBC (a 256-bit key, a 128-bit IV). Built in `Vault.cs`.

### 6.2 Which files this covers

| File | Encrypted |
| --- | --- |
| `germio.dat` | YES (AES-CBC) |
| `snapshot_{slot}.dat` | YES (AES-CBC, sharing the same key as `germio.dat`) |
| `germio.json` (while building) | NO (plain text) |
| `snapshot_{slot}.json` (while building) | NO (plain text) |

### 6.3 The order the key is looked for

1. the `GERMIO_AES_KEY` setting
2. as a fallback: `StreamingAssets/germio_key.bin`

### 6.4 How the IV is handled

The IV is a part of the key data: `Vault.GetKey()` gives 48 bytes, of which
the first 32 are the key and the last 16 are the IV. So every file is
written with the same IV, and the IV is not kept in the file.

This is a known weak point: two files that start with the same text also
start with the same bytes. A new IV for each save, kept at the front of the
file, would put it right. It is not built. See `docs/security_spec.md` §6.2.

### 6.5 Why AES-CBC, and not AES-GCM

+ AES-CBC together with HMAC would find a change by another hand too, but CBC
  alone is used here, to keep the build simple
+ Phase 5.8 does not call for finding such a change in the save data (a
  player who changes the data on their own machine is let be)
+ adding HMAC will be looked at again once there is a true need to keep
  the record of a quick run safe from such a change

### 6.6 Why the Snapshot needs encryption too

+ stops the record of a quick run from being edited by hand (a false
  `HistoryEntry.timestamp`)
+ stops false play through the save data (editing `State.flags` and `State.counters` by
  hand)
+ stops the history from being edited, to skip past an achievement's
  real unlock condition

---

## 7. `PlayerPrefs`

Phase 5.8 v2 does not use `PlayerPrefs` at all. Every read and write goes
through Storage instead.

To check this:

```sh
grep -rn "PlayerPrefs.GetString\|PlayerPrefs.SetString" Scripts/
```

This should turn up 0 hits (this is what G6 calls for).

No part of the package uses it, `SceneLoader` with it (checked 2026-12-23).

---

## 8. Good Habits to Keep

### 8.1 For a game builder (using Germio in a real project)

+ use `germio.json` (plain text) while you build
+ add a CI step to turn it into `germio.dat` (encrypted), before you ship
+ do not edit `snapshot_{slot}.json` by hand; the running game builds it
  on its own
+ keep the key (`GERMIO_AES_KEY`) as a CI/CD secret

### 8.2 For an LLM writing `germio.json`

+ check your output against the JSON Schema
  (`schemas/germio.schema.json`) before you send it back
+ do **not** build the Snapshot part (state, history) at all — the
  Scenario alone
+ keep the node tree to 5 layers deep or less (past this, Validator
  V025 gives a warning)
+ for a node you make up yourself, lean on the common `kind` names
  (world/level/title/ending/boss/shop/...) where they fit

### 8.3 Working with a Snapshot in a test

```csharp
// set up a fresh Snapshot in a unit test
var snapshot = new Snapshot();
store.SetSnapshot(snapshot: snapshot);

// work on State through scenario.initial_state
store.scenario.initial_state.flags["test_flag"] = true;

// record a history entry
store.RecordHistoryEvent(kind: "test_event", target_id: "test_target");
```

`store.state` (a short way that stood before the Phase 5.8 v2 fix) has
been **taken out**. Always write `store.scenario.initial_state` or
`store.snapshot.state` out in full.

---

## See Also

+ `docs/dsl_spec.md` — the full DSL spec (this holds the `history.*`
  functions too)
+ `docs/dsl_cookbook.md` — 34 working patterns (Section 7 covers using
  History)
+ `docs/security_spec.md` — encryption and how keys are handled, in full
+ `docs/llm_design_spec.md` — G19/G20/G21 (a Node in a Node, keeping
  what is fixed and what changes apart, History as a first-class idea)
