# Germio Condition DSL Specification

> **Version**: 3.0 (after Phase 5.8 v2)
> **Last updated**: 2026-12-23

---

## 1. Overview

The Germio Condition DSL is a small expression language, used in two
places:

+ `Next.condition` (a guard on a transition)
+ `Rule.condition` (a guard on whether a rule fires)

It is parsed by `ExprLexer` plus `ExprParser` (no regular expressions are
used), checked by `Validator` (V009), and run by `Evaluator`.

**Added in Phase 5.8**:

+ the `history.*` family of functions (reading from the history log)

### 1.1 Which rules a signal asks (TASK-126)

A rule of a node works in all nodes under it. So what is the same in all
levels is written one time, at the node above them.

| No. | Point | What happens |
| --- | --- | --- |
| 1 | The order | The rules of the node itself, then those of the node above it, and so on up to `root` |
| 2 | A level needs another answer | It gets a rule with the same `id`. That one stands for the rule above, also when its `condition` says no |
| 3 | More than one rule asks for a scene | All rules do their part first. Then the game goes to the scene that was asked for first, and to no other |
| 4 | A rule asks for a node that has no scene | It is no way, and the next one is taken |
| 5 | `once` in a rule of a node above | It may fire one time in each scene, as any rule with `once` (1.4). Most rules there need `"once": false` |
| 6 | `_on_enter_node` in a rule of a node above | It is asked on the way into each node under it |
| 7 | `_on_enter_node` sends on to one more node | Only the scene at the end is read. After 16 nodes it stops |

### 1.2 When `next` goes (TASK-127)

| No. | Point | What happens |
| --- | --- | --- |
| 1 | When it is looked at | After the rules of each signal, when none of them went to a scene. The signal may be any, also one that no rule asks for |
| 2 | Which one | The first entry whose `condition` is true. Only the `next` of the node itself, and not of the nodes above it |
| 3 | An empty `condition`, or one that is not right | It never goes. V040 tells of an empty one, when no rule goes there either |
| 4 | On the way in | The signal `_on_enter_node` is a signal too, so an entry that is true then goes on at once. All values but those in `keep` are those of `initial_state` there |
| 5 | A value that is changed by the code of the game, with no signal | It is seen at the next signal |
| 6 | A round, from the title to a level and back | It is right when the entries have a condition. V012 tells of a round with none |

The tree of a condition is made when the file is read, and kept. So a condition makes no
memory in the middle of a play.

### 1.3 Where a signal comes from (TASK-128)

The `trigger` of a Rule is the name of a signal. A game needs code of its
own only for what is not in this table.

| No. | Signal | Who sends it, and when |
| --- | --- | --- |
| 1 | `_on_enter_node` | Germio, on the way into a node by a rule or by `next` |
| 2 | `_on_every_second` | Germio, for each second of the play. In a pause it stops |
| 3 | A name of the game | `Zone`: the player comes into a place |
| 4 | A name of the game | `TouchSignal`: it is touched. `Who` in its scene says which things count, and two of them on one thing tell two sorts apart |
| 5 | A name of the game | `GoneSignal`: the thing goes away in the middle of a play. The end of a scene is no signal |
| 6 | `signal_btn_start_pressed`, and the same with `select`, `up` and `down` | The buttons |
| 7 | `sig_despawn` | `Despawn`: the player has a fall. When no rule goes to a scene, the same scene is read again |
| 8 | `home_touched`, or a name of the game | `Home`: the player or a machine touches it. It is sent for each touch, so the rules say when it counts |
| 9 | Any name | The code of a game, by `Bus.Publish` |

For a value that only code sees, a game calls `GameSystem.SetFlag`. A game
that reads its scenes ahead puts its reader into `GameSystem.SceneReader`.

Germio sets no flag by itself. When a level ends is in the rules too: a rule
gives a `request_notify`, and the code of the game hears it and calls
`GameSystem.FireLevelEnded`. From then on `GameSystem.HasEnded` is true, the
player stands still, and `GameSystem.LevelEnded` has told all others. The text
of a clear comes with the notify `level_clear`, or with the name that
`NoticeSystem` has in its scene.

### 1.4 How long `once` holds (TASK-129)

A rule with `"once": true` fires one time from the start of a scene to
its end. It goes the same way as the values: when they begin again, it
may fire again.

| No. | When | The values that are not in `keep` | A rule with `once` |
| --- | --- | --- | --- |
| 1 | A rule goes to a scene | Begin again | May fire again |
| 2 | A fall, and the scene is read again | Begin again | May fire again |
| 3 | The game is ended and started | Begin again | May fire again |
| 4 | The command of the rule sends the same signal | Stay | Does not fire again |
| 5 | Two rules in two nodes have the same `id` | Stay | Each of the two fires |

For a thing that is there one time in the whole game, such as a box with
a coin in it, put a flag in `keep` and ask for it in the `condition`. See
pattern 3.5 of `docs/dsl_cookbook.md`. `reset_flags` gives the box back
in a new game.

### 1.5 The first values of one level (TASK-130)

A node may have an `initial_state` of its own, with `flags`, `counters`,
`inventory` and `persistence`. It holds only what is not the same as above.

| No. | Point | What happens |
| --- | --- | --- |
| 1 | The same name stands at two places | The nearer one is taken: the node, then the nodes above it, then the `initial_state` of the file |
| 2 | When it is used | On the way in, and when the game begins right in that scene in Unity. A scene that is read again gets the values that it began with |
| 3 | The value is in `keep` | What was kept stands over it. V045 tells of it |
| 4 | A `condition` asks for a name that only this node has | It is right in this node and in those under it. In any other one V001 to V003 tell of it |

### 1.6 A number that comes from another one (TASK-130)

`update_counter` may have `from`, the name of a number such as
`counters.time` or `inventory.key`. The change is that number times
`delta`. So `"key": "score", "from": "counters.time", "delta": 10` gives
10 points for each second that is left. With `"op": "Set"` and a `delta` of
1 it is a copy. A `condition` only sets two values side by side.

| No. | Point | What happens |
| --- | --- | --- |
| 1 | `from` with no `delta` | An error (V041), since the change is always 0 |
| 2 | `from` is not the name of a number | An error (V042), and it counts as 0 |
| 3 | `initial_state` does not have that number | A warning (V043), and it counts as 0 |

### 1.7 A signal that a rule sends (TASK-130)

`request_signal` sends a signal of its own. `id` is its name, and `after`
is how many seconds go by before it.

| No. | Point | What happens |
| --- | --- | --- |
| 1 | `after` is more than 0 | The signal comes when that time is over. In a pause the time stops |
| 2 | `after` is 0, or is not there | It comes after all rules of the signal of now, before anything else of the game. So two signals can share one group of rules |
| 3 | A rule goes to a scene | It is not sent. The same is true for all that wait when a scene ends, or is read again |
| 4 | More than one waits | The one whose time is first. With the same time, the one that was asked for first |
| 5 | Signals with `after` 0 send one another for ever | It stops after 16, and the log says so |
| 6 | It has no `id`, or an `after` below 0 | An error (V044) |
| 7 | A rule with `_on_enter_node` asks for one with a time | It is lost, since the scene begins after that. Ask for it by a signal of the scene |

In the Unity editor, each error of the file is put into the Console when a
scene begins. The warnings stand in the Dashboard only.

---

## 2. EBNF Grammar

```ebnf
expr =
    or_expr

or_expr =
    and_expr ("||" and_expr)*

and_expr =
    not_expr ("&&" not_expr)*

not_expr =
    "!" not_expr
  | comparison_expr

comparison_expr =
    primary_expr (comparison_op primary_expr)?

comparison_op =
    "==" | "!=" | "<" | "<=" | ">" | ">="

primary_expr =
    "(" expr ")"
  | accessor_expr
  | history_expr
  | now_expr
  | literal

accessor_expr =
    identifier "." identifier

history_expr =
    "history" "." history_func "(" history_args? ")" ("." identifier)?

history_func =
    "count" | "last" | "has" | "time_since"
  | "session_count" | "total_play_time"

history_args =
    history_arg ("," history_arg)*

history_arg =
    ("kind" | "target_id") "=" identifier  (* a string in quotes is not accepted by parseNamedParam *)

now_expr =
    "now" "(" ")"  (* not yet built *)

literal =
    number | "true" | "false"  (* a string in quotes is not supported: ExprLexer has no token for one *)

identifier =
    [a-zA-Z_] [a-zA-Z0-9_-]*  (* the ExprLexer's own rule for an identifier — a hyphen is allowed; the first letter must be a letter or an underscore *)

number =
    [0-9]+ ("." [0-9]+)?  (* the ExprLexer's own rule for a number — a whole number or one with a decimal point *)
```

---

## 3. What Each Operator Does

### 3.1 Logical operators

+ `&&` (AND): stops checking early once the answer is already known
+ `||` (OR): stops checking early once the answer is already known
+ `!` (NOT): takes one value

### 3.2 Comparison operators

+ `==` / `!=`: checks if two things are equal
  + for a floating-point number: checked with a small margin of error
    (`eps = 1e-6`) — see §9
  + for a whole number, a bool, or a string: checked for an exact match
+ `<` / `<=` / `>` / `>=`: only work on numbers (whole or floating-point)

### 3.3 Accessors

+ `flags.X` → gives a bool (false, if it was never set)
+ `counters.X` → gives a floating-point number (0.0, if it was never set)
+ `inventory.X` → gives a whole number (0, if it was never set)
+ `persistence.X` → **cannot currently be read in a condition** (an
  accessor for it always gives false; `persistence` can be WRITTEN through
  `Command.set_persistence`, but `AccessorNode` does not know how to READ
  this prefix)

---

## 4. Type Rules (checked by V009)

Each operator only accepts certain types:

| Operator | Left side | Right side |
| --- | --- | --- |
| `&&`, `\|\|` | bool | bool |
| `!` | (none) | bool |
| `==`, `!=` | same type as the other side | same type as the other side |
| `<`, `<=`, `>`, `>=` | a number | a number |

V009 (part of the Validator) reports an error for any condition string
that breaks one of these type rules, once it has been parsed.

---

## 5. What Happens on an Error

`Evaluator.Evaluate()` gives back `false` whenever something throws an
error while a condition is being checked (this is the safe path to fall
back on).

Reading an accessor can go wrong in two distinct ways:

+ **A prefix that is not supported** (such as `persistence.X`, which
  `AccessorNode` does not know how to read): this always gives `false`
+ **A key that was never set** (such as `flags.unknown_key`, where the key
  is not in `state.flags`): this is treated as that type's own default
  value — `false` for `flags`, `0.0` for `counters`, `0` for `inventory`

Other ways it can go wrong:

+ a parse error → normally, the Validator's V009 catches this ahead of
  time; if it slips through, the game gives back `false` at runtime
+ a `history.*` node is checked with no `History` object given → gives
  back `false` (an `InvalidOperationException` is thrown, then caught)

---

## 6. History Functions (added in Phase 5.8)

The `history.*` family of functions reads from `Snapshot.history.entries`.
To turn this on, pass a `History` object as the third argument to
`Evaluator.Evaluate(condition, state, history)`.

> **The running game turns it on (TASK-124).** `Store.DispatchTrigger`
> gives the `History` of the Snapshot when it reads the `condition` of a
> Rule. It takes the entries of all, and does not ask whose they are:
> `TASK-074` is for that.
>
> **Entries recorded on their own, against entries recorded by hand.** The
> running game only records **one** kind of entry on its own:
> `kind="rule_fire"` (added by `Store.DispatchTrigger` each time a rule
> with `once=true` fires; its `target_id` is the rule's own id). Every
> other kind — `node_enter`, `node_exit`, `node_fail`, or any name you
> make up — must be recorded **by hand**, through a `record_event` command
> in a Rule. If a scenario calls `history.count(kind=node_enter, ...)` with
> no matching `record_event` rule that writes a `kind=node_enter` entry,
> the count stays at `0` forever.
>
> **Works anywhere, since 2026-08-22.** A `history.*` call works
> wherever it stands: alone, inside a comparison, or nested inside `&&`,
> `||` or `!`, however deep.
>
> **It did not before.** Measured that day: `true && true` gave back
> `false`, and so did `false || true` and `!false` — no history call
> worked inside any of the three at all. The cause was plain once
> looked for: `AndNode` held its two sides private, so the evaluator
> could not reach them and fell back to reading plain state alone,
> where a history node throws. The throw was caught, and turned into
> `false`.
>
> The two sides are now held open (`AndNode.Left`, `AndNode.Right`,
> `NotNode.Operand`), and history is carried down through every one of
> the three. 13 tests hold it there.
>
> **The older way round is no longer needed.** A rule asking two things
> of history at once may now be written as one, rather than split in
> two with distinct triggers or worked out ahead into a flag.

### 6.1 history.count

**Shape**: `history.count(kind=..., target_id=...) → a whole number`

**What it does**: gives back how many entries in `History.entries` match
the given `kind` (and, if given, `target_id`). With no number beside it,
it is true when there is one or more, in any place of a condition.

**Examples**:

```text
history.count(kind=node_fail, target_id=stage_01) >= 5
history.count(kind=rule_fire) > 100
```

### 6.2 history.has

**Shape**: `history.has(kind=..., target_id=...) → a bool`

**What it does**: gives back true if even one matching entry exists.

**Examples**:

```text
history.has(kind=rule_fire, target_id=secret_rule)
history.has(kind=node_enter, target_id=optional_dungeon)
```

### 6.3 history.last

**Shape**:

+ `history.last(kind=...).target_id → a string`
+ `history.last(kind=...).timestamp → a floating-point number`

**What it does**: gives back the `target_id` or the `timestamp` of the
most recent matching entry.

**Examples**:

```text
history.last(kind=rule_fire).timestamp > 100.0
```

> Comparing this against a string in quotes (such as
> `.target_id == "shop"`) is **not supported**: `ExprLexer` has no token
> for a quoted string.

### 6.4 history.time_since

**Shape**: `history.time_since(kind=..., target_id=...) → a
floating-point number`

**What it does**: gives back the timestamp of the most recent matching
entry (in seconds, counted from when the session began).

**Examples**:

```text
history.time_since(kind=node_enter, target_id=shop) >= 100
```

> A pattern such as `now() - history.time_since(...)` needs `now()`, which
> is **not yet built**. See §6.7.

### 6.5 history.session_count

**Shape**: `history.session_count() → a whole number`

**What it does**: gives back the number of sessions (times the game has
been started). By custom, this reads `state.counters["_session_count"]`.
**The running game does not raise this counter on its own** — the game's
own code must raise it by hand, and it has to be in `keep` (the Evaluator gives back `0` if this
counter was never set).

**Examples**:

```text
history.session_count() >= 2
```

### 6.6 history.total_play_time

**Shape**: `history.total_play_time() → a floating-point number`

**What it does**: gives back the total time played, added up in seconds.
By custom, this reads `state.counters["_total_play_time"]`. **The running
game does not track this counter on its own** — the game's own code must
update it by hand (the Evaluator gives back `0.0` if this counter was
never set).

**Examples**:

```text
history.total_play_time() > 3600
```

### 6.7 The now() function

> **Not yet built.** `now()` is set out in this spec, but no matching AST
> node or Evaluator support for it exists in the code as it stands now.

**Shape**: `now() → a floating-point number`

**What it does**: would give the time passed, in seconds, since the
Snapshot's own session began.

Would be used together with `history.time_since` for checks based on
elapsed time (this is planned, not built).

**Examples** *(these cannot be run yet, since `now()` is not built)*:

```text
now() - history.time_since(kind=node_enter, target_id=shop) > 1800
```

### 6.8 Common patterns using history.*

| Pattern | Condition string | Cookbook reference |
| --- | --- | --- |
| a rescue, based on how many times something failed | `history.count(kind=node_fail, target_id=stage_01) >= 5` | Pattern 7.1 |
| an NPC reacts based on time passed | `history.time_since(kind=node_enter, target_id=shop) >= 100` *(see §6.7 — `now()` is not yet built)* | Pattern 7.2 |
| finding a "New Game+" | `history.session_count() >= 2` | Pattern 7.3 |
| branching based on the path taken so far | `history.has(kind=node_enter, target_id=optional_dungeon)` | Pattern 7.4 |
| a hidden unlock, tied to a condition | `history.has(kind=rule_fire, target_id=hint_rule)` | Pattern 7.5 |

---

## 7. AST Node Types

The AST nodes are set out in `ExprAST.cs`:

### 7.1 Nodes already there (from Phase 4)

+ `AndNode` (`&&`)
+ `OrNode` (`||`)
+ `NotNode` (`!`)
+ `ComparisonNode` (`==`, `!=`, `<`, `<=`, `>`, `>=`) — its left side must
  be an `AccessorNode`
+ `GenericComparisonNode` — used when the left side of a comparison is a
  `history.*` node (such as `history.count(...) >= 3`)
+ `AccessorNode` (`flags.x`, `counters.y`, `inventory.z`) — the
  `persistence` prefix is not handled when this is checked
+ `LiteralNode` (a number, or a bool) — a string in quotes is not
  supported

### 7.2 History nodes (added in Phase 5.8)

+ `HistoryCountNode`
+ `HistoryHasNode`
+ `HistoryLastNode` (supports reading a property off it)
+ `HistoryTimeSinceNode`
+ `HistorySessionCountNode`
+ `HistoryTotalPlayTimeNode`

### 7.3 A "now" node (planned, not yet built)

> **Not present in the code.** Even though `now_expr` has a place set
> aside for it in the EBNF in §2, and §6.7 writes up `now()`, no
> `NowNode` class exists in `ExprAST.cs`. Trying to use `now()` in a
> condition gives an `ExprParseException` ("Unknown history function")
> — the parser simply does not know this word yet.

+ `NowNode` *(the name is set aside for it; the class is not built)*

---

## 8. Files

| File | Namespace | Role |
| --- | --- | --- |
| `Scripts/Core/ExprLexer.cs` | `Germio.Core` | breaks text into tokens |
| `Scripts/Core/ExprParser.cs` | `Germio.Core` | builds a parse tree, following the EBNF, top-down |
| `Scripts/Core/ExprAST.cs` | `Germio.Core` | the tree of AST node types |
| `Scripts/Core/Evaluator.cs` | `Germio.Core` | checks the AST (given the state, and the history) |
| `Scripts/Core/Validator.cs` | `Germio.Core` | checks the structure and the meaning (V000-V045, with some gaps) |

---

## 9. The G4 Rule: a Margin of Error for Numbers

Comparing two floating-point numbers uses a margin of error:

```text
equal(a, b) := abs(a - b) <= eps x max(abs(a), abs(b), 1.0)
where eps = 1e-6
```

**Special cases**:

+ `NaN == NaN` → `false` (this follows the IEEE 754 standard's own rule)
+ `+Infinity == +Infinity` → `true`
+ `0.0 == 0.0` → `true` (the smallest allowed size is clipped to 1.0)

---

## See Also

+ `docs/dsl_cookbook.md` — 34 patterns, tried and checked with an LLM,
  covering nearly every common way a game's flow is built (Section 7 uses
  `history.*`)
+ `docs/save_data_spec.md` — the JSON shape of Snapshot and History
+ `docs/llm_design_spec.md` — G21 (History as a First-Class Idea)
