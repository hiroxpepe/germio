# Germio Framework: Overview, Design Philosophy, Features, and Samples

## 1. What is Germio?

Germio is an **LLM-Native framework for how a game moves forward**. Its data model and DSL are designed from the ground up so that an LLM such as Claude, GPT, and Gemini can make a correct `germio.json` from a natural-language description alone.

> Not JSON that is easy for a human to write — **JSON that is easy for an LLM to write**, to say how a Unity game moves forward.

### Four Concepts

| Concept | C# class | Role |
| --- | --- | --- |
| `State` | `Germio.Model.State` | All runtime values (flags / counters / inventory / persistence) |
| `Rule` | `Germio.Model.Rule` | A change of state, set off by an event, if its condition is true |
| `Command` | `Germio.Model.Command` | The action a Rule performs |
| `Next` | `Germio.Model.Next` | A transition to another Node, with a condition |

### LLM-Native Characteristics

+ The same `snake_case` everywhere — C# property names and JSON keys match 1:1
+ Public JSON Schema (`schemas/germio.schema.json`) — can be put in the prompt of an LLM
+ Static validation V000–V037 — `ToLlmReadable()` gives text that an LLM can take as it is, and put its own errors right
+ Closed DSL — 3 first words (`flags` / `counters` / `inventory`) + `history.*` function family (for condition evaluation)
+ Mermaid both ways — a Scenario as a chart, and a chart as a Scenario

### Design Principles

See [`docs/llm_design_spec.md`](docs/llm_design_spec.md) for principles G9–G21.

---

## 2. JSON Structure

Game structure is managed as a **single recursive tree** (`Scenario.root`).

```text
Scenario
├── schema_version  : 1
├── initial_state   : State (initial values for flags, counters, inventory, persistence)
└── root            : Node (root node)
    ├── children[]  : Node[] (recursive; nodes with children act as logical groups)
    ├── next[]      : Next[] (transitions with a condition)
    └── rules[]     : Rule[] (trigger-driven rules)
```

Leaf nodes (empty `children`) correspond 1:1 with Unity Scenes (non-empty `scene` field).

### File Layout

| File | Role | Can an LLM change it |
| --- | --- | --- |
| `StreamingAssets/germio.json` | Scenario definition (static, plain text) | ✅ Yes |
| `StreamingAssets/germio.dat` | Scenario, AES-CBC encrypted (release builds) | ❌ No |
| `StreamingAssets/snapshot_{slot}.json` | Runtime snapshot per save slot (plain text) | ❌ No |
| `StreamingAssets/snapshot_{slot}.dat` | Runtime snapshot per save slot (AES-CBC encrypted) | ❌ No |
| `StreamingAssets/germio_key.bin` | AES-256 key (48 bytes; used when `GERMIO_AES_KEY` is not set) | ❌ No |
| `schemas/germio.schema.json` (in the repository of the game) | Public JSON Schema (Draft 2020-12) for LLMs and IDEs | ✅ Reference |

---

## 3. Sample JSON

> **Note on `next[].condition` in the samples below.**
> The samples show `next[]` lists with `condition` strings, to say how the game is to move forward. **While the game runs, the engine does not read `next[].condition`** — `Store.DispatchTrigger` fires `rules[]` only, and a change of node comes only when the `command.request_transition` of a Rule is run. Take `next[]` here as words for the Validator and for the Mermaid `Grapher`. To make any of these samples truly go from one scene to the next, add a Rule whose `command.request_transition` names the next node (the `Assets/StreamingAssets/germio.json` of a game shows this form). See `docs/dsl_spec.md` §1 and the top of `docs/dsl_cookbook.md`.

### 3.1 A game of a long journey (in the way of Dragon Quest)

```json
{
  "schema_version": 1,
  "initial_state": {
    "flags": { "has_sword": false, "met_villager": false, "boss_defeated": false },
    "counters": { "gold": 100 },
    "inventory": { "potions": 2 },
    "persistence": {},
    "current_node": "town1"
  },
  "root": {
    "id": "world",
    "name": "World",
    "kind": "world",
    "scene": "",
    "children": [
      {
        "id": "town1",
        "name": "Beginner Town",
        "kind": "level",
        "scene": "Scene_Town1",
        "rules": [
          {
            "id": "rule_meet_villager",
            "trigger": "vol_villager",
            "condition": "!flags.met_villager",
            "command": { "set_flag": { "key": "met_villager", "value": true } },
            "once": true
          }
        ],
        "next": [ { "id": "field1", "condition": "flags.met_villager" } ]
      },
      {
        "id": "field1",
        "name": "Green Field",
        "kind": "level",
        "scene": "Scene_Field1",
        "rules": [
          {
            "id": "rule_find_sword",
            "trigger": "vol_treasure",
            "condition": "!flags.has_sword",
            "command": { "set_flag": { "key": "has_sword", "value": true } },
            "once": true
          }
        ],
        "next": [ { "id": "dungeon1", "condition": "flags.has_sword" } ]
      },
      {
        "id": "dungeon1",
        "name": "Ancient Cave",
        "kind": "level",
        "scene": "Scene_Dungeon1",
        "rules": [
          {
            "id": "rule_boss_battle",
            "trigger": "vol_boss",
            "condition": "!flags.boss_defeated",
            "command": { "set_flag": { "key": "boss_defeated", "value": true } },
            "once": true
          }
        ],
        "next": [ { "id": "town1", "condition": "flags.boss_defeated" } ]
      }
    ]
  }
}
```

### 3.2 A game of finding things out

```json
{
  "schema_version": 1,
  "initial_state": {
    "flags": { "found_key": false },
    "counters": {},
    "inventory": {},
    "persistence": {},
    "current_node": "room1"
  },
  "root": {
    "id": "mansion",
    "name": "Mansion",
    "kind": "world",
    "scene": "",
    "children": [
      {
        "id": "room1",
        "name": "First Room",
        "kind": "level",
        "scene": "Scene_Room1",
        "rules": [
          {
            "id": "rule_find_key",
            "trigger": "vol_search",
            "condition": "!flags.found_key",
            "command": { "set_flag": { "key": "found_key", "value": true } },
            "once": true
          }
        ],
        "next": [ { "id": "hallway", "condition": "flags.found_key" } ]
      },
      {
        "id": "hallway",
        "name": "Hallway",
        "kind": "level",
        "scene": "Scene_Hallway",
        "rules": [],
        "next": []
      }
    ]
  }
}
```

### 3.3 An action game (seen from the side, with jumps)

```json
{
  "schema_version": 1,
  "initial_state": {
    "flags": { "cleared_1_1": false },
    "counters": { "score": 0, "lives": 3 },
    "inventory": {},
    "persistence": {},
    "current_node": "level_1_1"
  },
  "root": {
    "id": "world_1",
    "name": "World 1",
    "kind": "world",
    "scene": "",
    "children": [
      {
        "id": "level_1_1",
        "name": "World 1-1",
        "kind": "level",
        "scene": "Scene_1_1",
        "rules": [
          {
            "id": "rule_goal",
            "trigger": "vol_goal",
            "condition": "!flags.cleared_1_1",
            "command": { "set_flag": { "key": "cleared_1_1", "value": true } },
            "once": true
          }
        ],
        "next": [ { "id": "level_1_2", "condition": "flags.cleared_1_1" } ]
      },
      {
        "id": "level_1_2",
        "name": "World 1-2",
        "kind": "level",
        "scene": "Scene_1_2",
        "rules": [],
        "next": []
      }
    ]
  }
}
```

---

## 4. Condition DSL Quick Reference

Condition expressions are used in `Next.condition` and `Rule.condition`.

### 4.1 First words that a condition can read

| First word | Type | Default | Example |
| --- | --- | --- | --- |
| `flags.KEY` | bool | false | `flags.boss_defeated` |
| `counters.KEY` | float | 0.0 | `counters.score >= 100` |
| `inventory.KEY` | whole number | 0 | `inventory.potions > 0` |

> `persistence` exists in the `State` model and can be written through `Command.set_persistence`, but a condition cannot read it today (`AccessorNode`).

### 4.2 history.* Function Family

`history.*` functions work when a `History` object is given to `Evaluator.Evaluate(condition, state, history)`, and they work anywhere in a condition. **The running game does not give one for the `condition` of a Rule today**, so there they always come out `false` (`TASK-075`).

```text
history.count(kind=node_fail, target_id=stage_01) >= 5
history.has(kind=rule_fire, target_id=secret_rule)
history.last(kind=node_enter).target_id
history.time_since(kind=node_enter, target_id=shop)
history.session_count() >= 2
history.total_play_time() > 3600
```

### 4.3 Operators

| Category | Operators |
| --- | --- |
| Comparison | `==`  `!=`  `>`  `<`  `>=`  `<=` |
| Logical | `&&`  `\|\|`  `!` |

See `docs/dsl_spec.md` for the full EBNF grammar.

---

## 5. File Operation Guide (Development to Production)

### Editor menus

| Menu path | Source | Role |
| --- | --- | --- |
| `Germio > Dashboard` | `Editor/Dashboard.cs` | Load `germio.json`, run validation, view scenario tree |
| `Tools > Germio > Export Schema to Clipboard` | `Editor/SchemaExportMenu.cs` | Copy current `germio.schema.json` , for the prompt of an LLM |
| `Tools > Germio > Sync Scene Code` | `Editor/SceneCodeSyncMenu.cs` | Keeps the C# Scene classes in step, under `Assets/Scripts/Scenes/` with `germio.json` (Phase 5.19) |
| `Tools > Germio > MCP Server > Start MCP Server` | `Editor/MCPServerMenu.cs` | *(does nothing yet — Phase 7)* |
| `Tools > Germio > MCP Server > Stop MCP Server` | `Editor/MCPServerMenu.cs` | *(does nothing yet — Phase 7)* |

### Development

1. Place plain JSON at `Assets/StreamingAssets/germio.json`
2. Open Unity Editor menu `Germio > Dashboard` to load and run validation
3. Run in Unity to check it, straight from the JSON

### Production (Release)

1. Export `germio.dat` (AES-CBC encrypted) from Dashboard
2. Include as `Assets/StreamingAssets/germio.dat` in the build
3. `Storage.LoadAsync()` looks for `.json` first, then for `.dat`, and turns that one back into plain text
4. Do not put the plain JSON in the build

---

## 6. Summary

+ Germio is an LLM-Native framework that says how a game moves forward in **JSON made for an LLM to write**
+ A Scenario is kept as a `root/children` tree in a single file (`germio.json`)
+ V000–V037 static validation lets an LLM put its own JSON right
+ Plain JSON in development; a file encrypted with AES in production
