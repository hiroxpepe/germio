# Germio

> **The LLM-Native Game Progress Framework for Unity.**
> Say what your game is like, in plain words. Let an LLM write the
> rules. Ship it.

[![Unity](https://img.shields.io/badge/Unity-6%20LTS-black?logo=unity)](https://unity.com/)
![Package](https://img.shields.io/badge/package-0.1.0-orange)
[![License](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)

---

## In thirty seconds

1. **What it is.** A Unity package in which every rule for how a game
   moves forward is put in **one JSON file**, `germio.json`.
2. **Who writes it.** An LLM (Claude, GPT or Gemini). A machine check
   reads the file first, and says in plain words why it is wrong.
3. **What runs it.** A light runtime, with no visual scripting, no node
   graphs and no hand-made state machines.
4. **What is true today.** The numbers are in the table below, and each
   one was measured by running the test builds in this repository.

---

## What is Germio?

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
flowchart TB
    classDef claude fill:#FFE0C2,stroke:#F7893B,color:#343A4A
    classDef master fill:#FBD0D5,stroke:#DD4656,color:#343A4A
    classDef normal fill:#EEF0F4,stroke:#343A4A,color:#343A4A

    HUMAN["Human: plain words for what is needed"]:::master
    LLM["LLM: Claude · GPT · Gemini"]:::claude
    JSON["germio.json, checked by machine"]:::normal
    RUNTIME["Germio Runtime on Unity"]:::normal
    GAME["A game you can play"]:::normal

    HUMAN --> LLM --> JSON --> RUNTIME --> GAME
```

---

## What has been measured

Measured on 2026-12-23, on the master branch. Rows 1 and 2 were run
with `dotnet test`. Rows 3 to 5 were counted, and row 6 was run with `npm test`.

| No. | What | Result |
| --- | --- | --- |
| 1 | `Tests~/CoreTests` | 805 tests, all passed |
| 2 | `Tests~/ConventionTests` (how every line of C# in `Scripts/` is written) | 106 tests, all passed |
| 3 | C# files in `Scripts/` | 73 |
| 4 | Different Validator codes (`V…`) that appear in `Scripts/` | 29 |
| 5 | Ready-made patterns in the [pattern list](docs/dsl_cookbook.md) | 34 |
| 6 | The browser editor (`Editor/`) | 177 tests, all passed |

Not measured here: speed, and memory use while a game runs.

---

## Four ideas: that is the whole model

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
mindmap
  root((Germio))
    State
      flags
      counters
      inventory
      persistence
      current_node
    Rule
      trigger
      condition
      command
      once
      actor
    Command
      set_flag
      update_counter
      update_inventory
      update_need
      request_deed
      request_transition
      request_notify
      set_persistence
      record_event
      request_signal
    Next
      target_id
      condition
```

Any way a Unity game can move forward, put into words as
**State · Rule · Command · Next**. No more ideas will ever be
added to the core model.

---

## Why LLM-Native?

Most data-driven frameworks were made for a human designer. Germio
was made so an LLM can write the data **with no help at all**.

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
quadrantChart
    title LLM fit vs how tied to one game genre
    x-axis "Tied to one genre" --> "Open to any genre"
    y-axis "GUI, click-based" --> "Text, written out plain"
    quadrant-1 "LLM-fit and open"
    quadrant-2 "LLM-fit and tied"
    quadrant-3 "GUI and tied"
    quadrant-4 "GUI and open"
    "PlayMaker": [0.75, 0.15]
    "Unity Visual Scripting": [0.80, 0.15]
    "Yarn Spinner": [0.15, 0.85]
    "Ink": [0.18, 0.82]
    "Twine": [0.20, 0.70]
    "RPG Maker": [0.05, 0.20]
    "Germio": [0.78, 0.97]
```

The places in this chart are the author's own judgment. They are not
measured.

Six traits make Germio LLM-Native:

| No. | Trait | How it is built |
| --- | --- | --- |
| 1 | `snake_case` right through every layer | the G17 naming theorem |
| 2 | An open JSON Schema (Draft 2020-12) | `SchemaExporter`, in `Scripts/Schema/SchemaExporter.cs` |
| 3 | Errors that check themselves and say why | `Validator` → `ToLlmReadable()`, in G12 form |
| 4 | A small, closed DSL for conditions | `ExprLexer` + `ExprParser` + `Evaluator` |
| 5 | Change both ways, between code and Mermaid | `Grapher.Export()` + `MermaidParser.Parse()` |
| 6 | A design that plays no favorites among LLMs | prompt packs for Claude, GPT-4, and Gemini (a game keeps them, for example `stemic/prompts/system/`) |

---

## A thirty-second example

You write:

> A plain chain of three stages. Each stage is cleared when the
> player reaches its goal zone. The last one is the ending.

The LLM makes this `germio.json`. It is Pattern 1.1 of the
[pattern list](docs/dsl_cookbook.md). The data is the same, with a few short
lists set on one line.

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
        "next": [{ "id": "lv_02", "condition": "flags.stage1_clear == true" }],
        "rules": [
          {
            "id": "rule_clear_s1",
            "trigger": "zone_goal",
            "condition": "",
            "command": { "set_flag": { "key": "stage1_clear", "value": true } },
            "once": true
          }
        ],
        "name": "",
        "kind": "",
        "scene": "Lv_01"
      },
      {
        "id": "lv_02",
        "next": [{ "id": "lv_ending", "condition": "flags.stage2_clear == true" }],
        "rules": [
          {
            "id": "rule_clear_s2",
            "trigger": "zone_goal",
            "condition": "",
            "command": { "set_flag": { "key": "stage2_clear", "value": true } },
            "once": true
          }
        ],
        "name": "",
        "kind": "",
        "scene": "Lv_02"
      },
      {
        "id": "lv_ending",
        "next": [],
        "rules": [],
        "name": "",
        "kind": "",
        "scene": "Lv_ending"
      }
    ],
    "next": [],
    "rules": []
  }
}
```

The Germio runtime plays it. This is the path from your words to a
running game:

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
sequenceDiagram
    participant Dev as Developer
    participant LLM as Claude · GPT · Gemini
    participant Val as Validator
    participant Unity as Unity Runtime

    Dev->>LLM: system prompt + JSON Schema + what is needed
    LLM-->>Dev: germio.json
    Dev->>Val: Validator.Validate(scenario)
    Val-->>Dev: ValidationResult list (G12 form)
    alt errors found
        Dev->>LLM: ToLlmReadable() error feedback
        LLM-->>Dev: a fixed germio.json
    else clean
        Note over Dev,Val: ready to play
    end
    Dev->>Unity: put it in StreamingAssets - press Play
    Unity-->>Dev: the game is running
```

---

## How the runtime moves through the game

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
flowchart TB
    classDef normal fill:#EEF0F4,stroke:#343A4A,color:#343A4A
    classDef yes fill:#CFF0D6,stroke:#343A4A,color:#343A4A
    classDef no fill:#FBD0D5,stroke:#DD4656,color:#343A4A

    SA["StreamingAssets/germio.json"]:::normal
    STORAGE["Storage.LoadAsync"]:::normal
    STORE["Store"]:::normal
    ZONE["Zone / Bus.Publish: a trigger"]:::normal
    DISPATCH["Store.DispatchTrigger"]:::normal
    EVAL{"Evaluator: is rule.condition true?"}:::normal
    EXEC["yes: Executor runs rule.command"]:::yes
    SKIP["no: the rule does nothing"]:::no
    RT["request_transition"]:::normal
    SCENE["SceneLoader: load the Unity Scene"]:::normal
    SNAP["Snapshot: snapshot_N.json"]:::normal

    SA --> STORAGE --> STORE
    ZONE --> DISPATCH --> EVAL
    EVAL -->|yes| EXEC
    EVAL -->|no| SKIP
    EXEC --> STORE
    EXEC --> RT --> SCENE
    STORE --> SNAP
```

---

## The data model

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
classDiagram
    class Scenario {
        +int schema_version
        +State initial_state
        +Node root
    }
    class Node {
        +string id
        +string name
        +string kind
        +string scene
        +State initial_state
        +List~Node~ children
        +List~Next~ next
        +List~Rule~ rules
    }
    class State {
        +Map flags
        +Map counters
        +Map inventory
        +Map persistence
        +string current_node
        +string current_team
    }
    class Rule {
        +string id
        +string trigger
        +string condition
        +Command command
        +bool once
        +string actor
    }
    class Command {
        +SetFlag set_flag
        +UpdateCounter update_counter
        +UpdateInventory update_inventory
        +List~UpdateNeed~ update_need
        +RequestDeed request_deed
        +string request_transition
        +string request_notify
        +SetPersistence set_persistence
        +RecordEvent record_event
        +RequestSignal request_signal
    }
    class UpdateNeed {
        +string key
        +float delta
    }
    class RequestDeed {
        +Target target
        +string condition
        +string motion
        +string act
        +Until until
        +Command command
    }
    class Target {
        +string kind
        +float reach
        +float spread
        +string not_in_memory
        +string not_given_to
        +string keep_from
        +float new_again_after
    }
    class Until {
        +float near
        +string meets
        +float elapsed
        +string while
    }
    class Next {
        +string id
        +string condition
    }
    class Snapshot {
        +int schema_version
        +State state
        +History history
    }

    Scenario --> State
    Scenario --> Node
    Node --> Node : children
    Node --> Next
    Node --> Rule
    Rule --> Command
    Command --> UpdateNeed
    Command --> RequestDeed
    RequestDeed --> Target
    RequestDeed --> Until
    RequestDeed --> Command : held command
    Snapshot --> State
    Snapshot --> History
```

---

## How the namespaces are built

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
flowchart TB
    classDef normal fill:#EEF0F4,stroke:#343A4A,color:#343A4A

    MODEL["Germio.Model<br/>Scenario · Node · Rule · Command<br/>Target · Until · State · Snapshot · History"]:::normal
    CORE["Germio.Core<br/>Storage · Vault · Store<br/>Validator · Evaluator · Executor<br/>Grapher · MermaidParser<br/>ExprLexer · ExprParser · ExprAST<br/>ScenarioNavigator · TargetMark · WorldNames<br/>ButtonSet · FootState"]:::normal
    SCHEMA["Germio.Schema<br/>SchemaExporter"]:::normal
    EDITOR["Germio.Editor<br/>Dashboard · MCPServerMenu<br/>SceneCodeSyncer · SceneCodeSyncMenu<br/>SchemaExportMenu · ShaderSetUp"]:::normal
    SYSTEMS["Germio.Systems<br/>GameSystem · SceneLoader · Bus<br/>Zone · SoundSystem · CameraSystem · NoticeSystem"]:::normal
    GAMEDEV["GameDev<br/>scripts made for one game alone"]:::normal

    MODEL --> CORE
    CORE --> SCHEMA
    CORE --> EDITOR
    CORE --> SYSTEMS
    SYSTEMS --> GAMEDEV
```

---

## Where Germio sits in the family

Germio has no package that it depends on. Other packages are built on
it, and a game stands on top.

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
flowchart TB
    classDef normal fill:#EEF0F4,stroke:#343A4A,color:#343A4A

    GERMIO["germio<br/>the rules for how a game moves forward"]:::normal
    ANIMO["animo<br/>depends on germio"]:::normal
    MODIO["modio<br/>depends on germio and animo"]:::normal
    STEMIC["stemic<br/>a full Unity 3D game built on Germio"]:::normal

    GERMIO --> ANIMO --> MODIO
    GERMIO --> STEMIC
```

The family holds 10 projects in all. Only the four above are
drawn here, because only their links are checked.

---

## Files

| File | What it holds | Can an LLM change it |
| --- | --- | --- |
| `StreamingAssets/germio.json` | the scenario itself (fixed, plain text) | Yes |
| `StreamingAssets/germio.dat` | the scenario, coded with AES-CBC (for release) | No |
| `StreamingAssets/snapshot_{slot}.json` | a runtime snapshot, per save slot (plain text) | No |
| `StreamingAssets/snapshot_{slot}.dat` | a runtime snapshot, per save slot (coded) | No |
| `StreamingAssets/germio_key.bin` | the AES-256 key (48 bytes) | No |
| `schemas/germio.schema.json`, in a game repo (for example `stemic`) | the JSON Schema, Draft 2020-12, made by `SchemaExporter` | as a guide only |

---

## The Editor's own menus

| Menu | What it does |
| --- | --- |
| `Germio > Dashboard` | loads `germio.json`, runs the Validator, shows the scenario as a tree |
| `Tools > Germio > Export Schema to Clipboard` | copies `germio.schema.json`, for use in an LLM prompt |
| `Tools > Germio > Sync Scene Code` | keeps the C# Scene classes in step with `germio.json` |
| `Tools > Germio > MCP Server > Start MCP Server` | *(a stand-in only — for Phase 7)* |
| `Tools > Germio > MCP Server > Stop MCP Server` | *(a stand-in only — for Phase 7)* |

---

## The browser editor

`Editor/` holds a plain browser page for `germio.json`. It needs no
Unity at all. It opens a `germio.json`, shows the nodes as a tree,
lets you edit the rules, the nodes, and the state, checks the
scenario as you go, and saves it back. Every change can be taken back.

```sh
cd Editor
npm install
npm run dev
```

---

## Getting started

Germio is a Unity Package (`com.meowtoon.germio`). Add it to
`Packages/manifest.json` of your own Unity project, with a local path
to your clone:

```json
"com.meowtoon.germio": "file:<path to your germio clone>"
```

The older way, a git submodule, is being put away (see `TASKLIST.md`,
TASK-005):

```sh
git submodule add https://github.com/hiroxpepe/germio.git \
    game/Assets/Plugins/Germio
```

### What it needs

Unity 6 LTS (6000.0 or later). An older Unity does not build it: the code
uses `linearVelocity`, a name that came in with Unity 6.

| No. | Part | Used for | How it gets into your project |
| --- | --- | --- | --- |
| 1 | `Unity.InputSystem` (`com.unity.inputsystem`) | the buttons and the pad | by itself, with `package.json` |
| 2 | Unity UI (`com.unity.ugui`) | the text on the screen | by itself, with `package.json` |
| 3 | `UniRx` ([`neuecc/UniRx`](https://github.com/neuecc/UniRx)) | the streams in `Human` and the systems | **by hand**, for example into `Assets/Plugins/UniRx` |
| 4 | `SimpleAnimationComponent` (`SimpleAnimation`, by Unity Technologies) | playing the motions of `Human` | **by hand**, for example into `Assets/Vendors/SimpleAnimationComponent` |
| 5 | `Newtonsoft.Json` | reading `germio.json` | **by hand**: the package `com.unity.nuget.newtonsoft-json`, or `Newtonsoft.Json.dll` in `Assets/Plugins`. One of the two is enough |

Rows 3 to 5 are not in `package.json`. Unity cannot get rows 3 and 4 by
name, and a game may hold the file of row 5 already.
For rows 3 and 4, the `.asmdef` file must have the name in the table.

### First steps

1. Put your own scenario at `Assets/StreamingAssets/germio.json`
2. Open `Germio > Dashboard`, in the Unity Editor, to check it
3. Press Play

---

## Papers

| Paper | What it is for |
| --- | --- |
| [How to Start a New Game](docs/game_startup.md) | the whole way from a plan to the store, with the numbers and the faults of the games before |
| [LLM Workflow Guide](docs/llm_workflow_guide.md) | a start-to-end guide for writing with an LLM |
| [Pattern Library Cookbook](docs/dsl_cookbook.md) | 34 ready-to-use patterns |
| [DSL Specification](docs/dsl_spec.md) | the EBNF grammar for conditions |
| [LLM-First Design](docs/llm_design_spec.md) | design rules G9-G21 |
| [Naming Convention](docs/naming_spec.md) | the G16-G18 naming theorem |
| [Security Model](docs/security_spec.md) | AES key handling |
| [Save Data Format](docs/save_data_spec.md) | the snapshot's own form and schema |
| [Scene Code Sync](docs/scene_code_sync_spec.md) | how the C# Scene classes are kept in step with `germio.json` |
| [MCP Design](docs/mcp_spec.md) | a future MCP server design (Phase 7) |
| [NPC Input Checklist](docs/npc_input_compat_checklist.md) | how an NPC runs through the same `Human` code as a player, and the odd ways of that body |
| [Detailed Plan](docs/germio_roadmap.md) | the older, detailed plan, kept as a record; `ROADMAP.md`, PLAN-03, says where each part of it stands |

**A game built to show this working**:
[Stemic](https://github.com/hiroxpepe/stemic) — a full Unity 3D
action game, built on Germio.

---

## License

MIT — see [LICENSE](LICENSE).
