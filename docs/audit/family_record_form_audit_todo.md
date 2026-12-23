# Three of the family still keep their records in the old form

> A point to make better, found on 2026-12-10 at commit `ca1ef87`.
> It is about the whole family, and is kept here as `germio` is its
> base. Nothing in the repository was changed. The master decides.
>
> **Looked at again on 2026-12-23.** Still so: `briko`, `animo`, and `modio` are in the form v1.

## What stands

On 2026-11-21 the plan step came into the records: a phase holds
plans, a plan holds tasks, and every open task names its plan
(`PLAN-01`, or `PLAN-XX` for a task with no plan). The first lines of
`ROADMAP.md` and `TASKLIST.md` say which form a file is in.

| No. | Repository | Form | Open tasks with a plan mark |
| --- | --- | --- | --- |
| 1 | `germio` | v2 | 45 of 45 |
| 2 | `signo` | v2 | 109 of 109 |
| 3 | `quyno` | v2 | 12 of 12 |
| 4 | opinio | v2 | 7 of 7 |
| 5 | `briko` | v1 | 0 of 8 |
| 6 | `animo` | v1 | 0 of 16 |
| 7 | `modio` | v1 | 0 of 12 |

The check of the hook lets both forms through, so nothing stops rows 5
to 7.

## Why it is a problem

A tool or an agent that reads the records of the family has to know
two forms, and 36 open tasks name no plan.

## A way to put it right

For each of rows 5 to 7:

1. Change the form line of `TASKLIST.md` and `ROADMAP.md` to v2.
2. Put `[PLAN-XX]` on every open task. Tried on a copy of `TASKLIST.md`
   of `briko`: the check of the hook passes.
3. If some of the open tasks make one aim of more than 8 hours, the
   master names a plan for them.

## Near tasks

None is open for this in any of the three.

## How it was measured

The form line and the check lines of `TASKLIST.md` and `ROADMAP.md`
were read in all seven.
