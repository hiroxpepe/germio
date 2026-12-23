# Four scripts of the package have no `.meta` file of their own name

> A point to make better, found on 2026-12-10 at commit `ca1ef87`.
> Nothing in the repository was changed. The master decides.
>
> **Looked at again on 2026-12-23.** Still so, and more: 29 of the 73 scripts have no `.meta` file of their own name in git, as every script since 2026-12-12 came in without one. The papers now give the new names of rows 3 and 4.

## What stands

This repository is a Unity package. Unity keeps a `.meta` file beside
every file, and the `.meta` file holds the id by which a scene knows a
script. `Scripts/` was set against the `.meta` files that git holds.

| No. | Script | Its `.meta` file in git |
| --- | --- | --- |
| 1 | `Scripts/Sight.cs` (in since 2026-09-22) | none |
| 2 | `Scripts/Core/WorldNames.cs` (in since 2026-09-22) | none |
| 3 | `Scripts/Core/ExprAST.cs` | `ExprAst.cs.meta`: the same name, but with small letters in a different place |
| 4 | `Scripts/Editor/MCPServerMenu.cs` | `McpServerMenu.cs.meta`: the same |

Rows 3 and 4: the script got a new name with big letters, and its
`.meta` file kept the old name. On Windows the two names are taken as
one. On a machine that tells big letters from small ones, they are two
files, and the script has no `.meta` file.

Four lines of the papers still give the old names: `docs/dsl_spec.md`
(line 373), `docs/mcp_spec.md` (line 429), and `docs/germio_roadmap.md`
(lines 495, 594, and 1361).

Not checked: the PC of the master. Unity makes a `.meta` file when one
is not there, so rows 1 and 2 most likely have one on his PC, outside
git.

## Why it is a problem

+ For rows 1 and 2, each machine makes its own id. This is the same
  kind of fault as the id drift of `TASK-064` and `TASK-097`, which
  cost real work in the games.
+ If a game takes the package in a way that does not let Unity write
  into it, Unity does not read a script that has no `.meta` file.
  This was not checked on a real Unity.

## A way to put it right

1. The master puts the `.meta` files of rows 1 and 2 that Unity made
   on his PC into a commit. They are not to be made by hand in the
   work place.
2. For rows 3 and 4, the `.meta` file gets the name of its script, in
   a commit made on the PC, with the id kept as it is.
3. The four lines of the papers get the new names.

By the rule of the family the agent does not change or commit a
`.meta` file (opinio, `docs/webio_bridge.md`, part 18.6, row 4).

## Near tasks

`TASK-064`, `TASK-097`, and `TASK-098` are about the id drift in the
games. None is about the `.meta` files of this package, and
`docs/germio_problems.md` does not name this point.

## How it was measured

`git ls-files` for every file and folder under `Scripts/`, and for the
same name with `.meta`.
