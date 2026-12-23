# Some phase marks do not agree with the tasks under them

> A point to make better, found on 2026-12-10 at commit `ca1ef87`.
> It is about the whole family, and is kept here as `germio` is its
> base. Nothing in the repository was changed. The master decides.
>
> **Looked at again on 2026-12-23.** Row 1 is still so: `PHASE-03` has 1 task settled and 4 open, and nothing of it has begun. Rows 2 to 4 were not looked at again.

## What stands

The mark of each phase in `ROADMAP.md` was set against the tasks that
name the phase in `TASKLIST.md`.

| No. | Repository | Phase | Mark | Tasks | What does not agree |
| --- | --- | --- | --- | --- | --- |
| 1 | `germio` | PHASE-03, the sound through `quyno` and `signo` | not started | 1 done, 4 open | A task of the phase is done |
| 2 | `briko` | PHASE-01, the round trip | in progress | none | `ROADMAP.md` says the files stand and the tests run. Nothing says what is left |
| 3 | `briko` | PHASE-02, the check by hand in a real Unity | in progress | none | The work of the phase is in `docs/briko_roadmap.md`, part 6, and in no task |
| 4 | `animo` | PHASE-05, a real game calls the engine | in progress | 3 over, 0 open | `HANDOFF.md` says the phase still owes "the persona tasks". Those tasks (`TASK-019` to `TASK-021`) name PHASE-XX |

In `germio`, 41 of the 45 open tasks name PHASE-XX, the phase for work
"outside the first plan".

## Why it is a problem

An agent takes the next work from the open tasks of the phase in
progress. In rows 2 to 4 that list is empty, so the phase cannot be
worked on, and cannot be closed.

## A way to put it right

1. Row 1: mark PHASE-03 as in progress.
2. Row 2: the master says if PHASE-01 is done. If it is, mark it done.
3. Row 3: write the steps of part 6 of `docs/briko_roadmap.md` as
   tasks of PHASE-02, each of 8 hours or less.
4. Row 4: give `TASK-019` to `TASK-021` of `animo` the phase PHASE-05.

Each row is a change of the records of one repository.

## Near tasks

`docs/germio_problems.md`, part 2, row 1 says that PHASE-02 of
`germio` has no task. No task is open for the four rows here.

## How it was measured

A small Node program read the phase lines of `ROADMAP.md` and the
check lines of `TASKLIST.md` in `germio`, `briko`, `animo`, `modio`,
and opinio, and counted the tasks of each phase.
