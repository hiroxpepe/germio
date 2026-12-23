# The family takes its packages in five different ways

> A point to make better, found on 2026-12-10 at commit `ca1ef87`.
> It is about the whole family, and is kept here as `germio` is its
> base. Nothing in the repository was changed. The master decides.
>
> **Looked at again on 2026-12-23.** Still so in rows 1 to 3. The others were not looked at again.

## What stands

Each project file that needs packages was tried on the work place of
2026-12-10 with a plain `dotnet restore`. The public server is not let
through there.

| No. | Repository | Where the packages come from | Plain restore |
| --- | --- | --- | --- |
| 1 | `germio` | `Tests~/ConventionTests`: a `nuget.config` and `RestoreSources`, both the folder `/home/claude/localnuget/nupkg`. `Tests~/CoreTests`: `RestoreSources`, the folder `/root/.nuget/packages` | passes |
| 2 | `briko` | `RestoreSources` in both test projects, the folder `/home/claude/localnuget/nupkg` | passes |
| 3 | `modio` | `RestoreSources` in `Tests~/ConventionTests` only. `Tests~/CoreTests` names nothing | 1 of 2 stops |
| 4 | `animo` | Nothing named | 3 of 3 stop |
| 5 | `quyno` | Nothing named | all stop |
| 6 | opinio | `app/nuget.config` names the public server | all stop |
| 7 | `signo` | A `nuget.config` in the top folder, the folder `/tmp/nupkg` | passes when that folder is made |

Every folder in the table is a folder of the work place of the agent.
In this repository the two test projects name two different places,
and the second one is the store that `dotnet` keeps for itself.

## Why it is a problem

+ A new chat has to know five ways and fill two places before every
  repository builds. A step that is not done shows up as a fault of
  the network.
+ The paths are of one machine. The project files of a public
  repository hold them.

## A way to put it right

The way is decided: opinio, `docs/webio_bridge.md`, part 18.5
(2026-12-07). A repository named `nuget-mirror` holds the packages,
the work place takes them with a clone, and a `nuget.config` names the
folder. What is left is to do it the same way in each repository:

1. One `nuget.config` in the top folder of each repository, with the
   one folder of part 18.5.
2. Take the `RestoreSources` lines out of the project files of rows 1
   to 3.

Not checked: how much of part 18.5 is built today, and what the PC of
the master does with these paths.

## Near tasks

None is open in `TASKLIST.md`, and `docs/germio_problems.md` does not
name this point. The notes of `signo` and `quyno` on the same point
are under `docs/audit/` in each.

## How it was measured

`git grep RestoreSources`, a look at each `nuget.config`, and
`dotnet restore --force` on each project file with a package line.
