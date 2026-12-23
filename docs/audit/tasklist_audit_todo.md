# Half of the task list is about work that is over

> A point to make better, found on 2026-12-10 at commit `ca1ef87`.
> Nothing in the repository was changed. The master decides.
>
> **Looked at again on 2026-12-23.** Still so, and more: 70 tasks are done, 5 dropped, 5 done in part, and 33 open, in over 3,000 lines. The head of the file is put right (two test builds).

## What stands

The first line of `TASKLIST.md` says: "Work still open for this
repository."

| No. | Kind of task | Tasks | Lines under them |
| --- | --- | --- | --- |
| 1 | Done (`[x]`) | 48 | 965 |
| 2 | Dropped (`[xx]`) | 4 | 98 |
| 3 | Done in part (`[~]`) | 2 | 153 |
| 4 | Open | 43 | 877 |

The file has 2,235 lines (122,989 bytes). The 45 tasks that are open
or done in part name 11 of the 52 that are over.

## Why it is a problem

The rule for the records is the present state alone; the past is in
git. 1,063 lines of the file, 48 in every 100, are about tasks that
are over, and the open work is harder to see for it.

## A way to put it right

Take out the 41 done and dropped tasks that no open task names. Their
text is still in git: `git log -S"### TASK-044" -- TASKLIST.md` gives
the commits.

Before that, look at the notes in the code and in the papers that name
a task number. They are notes only, and the check of the hook does not
need the old tasks: a copy with no done task was tried in `signo`, and
it passed the same check.

The file is small enough to be read in one go today, so this is not
pressing.

## Near tasks

None is open for this. `docs/germio_problems.md`, part 3, row 10 is
about the head of the same file (it says three test builds; there are
two).

## How it was measured

A small Node program read `TASKLIST.md`, joined each check line to its
detail part, and counted the lines.
