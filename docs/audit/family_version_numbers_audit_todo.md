# The version numbers do not agree, and the badge does not move

> A point to make better, found on 2026-12-10 at commit `ca1ef87`.
> It is about the whole family, and is kept here as `germio` is its
> base. Nothing in the repository was changed. The master decides.
>
> **Looked at again on 2026-12-23.** `README.md` now shows the number of `package.json` in rows 1 to 4 (0.1.0, 0.1.0, 0.1.5, 0.0.1), so the two agree. Two points are left: `docs/standard/badge_convention.md` still says the number moves at every commit, and the head of `CHANGELOG.md` of `animo` is v0.3.0.

## What stands

`docs/standard/badge_convention.md`, part 3, gives the rule of the
version `vX.Y.Z`: "Z moves on every commit. Commit, and Z goes up by
one, no questions asked."

| No. | Repository | Badge in `README.md` | `README.md` last changed | Commits after that | `package.json` | Head of `CHANGELOG.md` |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | `germio` | v0.5.49 | 2026-09-30 | 21 | 0.1.0 | Next |
| 2 | `briko` | v0.1.9 | 2026-11-15 | 7 | 0.1.0 | no file |
| 3 | `animo` | v0.3.9 | 2026-08-13 | 46 | 0.1.5 | v0.3.0 |
| 4 | `modio` | no badge | not looked at | not looked at | 0.0.1 | v0.0.3 |

Two more facts:

+ `README.md` of `animo` has a picture with "Germio v0.5.19" and
  "Animo v0.3.0".
+ `package.json` of `modio` asks for `animo` 0.1.5 and `germio` 0.1.0.

## Why it is a problem

+ The rule says the badge goes up at every commit. It does not, as no
  step does it: the hook does not look at the badge.
+ One repository has up to three numbers (`animo`: 0.1.5, 0.3.0,
  0.3.9). A reader cannot say which version a file is.
+ `package.json` of `modio` asks for a number of `animo` that says
  nothing of the code it gets.

## A way to put it right

The master says which number is the one true version. Then:

1. If it is the badge: a step sets Z from the count of commits, so no
   agent has to do it by hand, and `package.json` takes the same
   number.
2. If it is `package.json`: the rule of part 3 is changed to say so,
   and the badge shows that number.

`CHANGELOG.md` then gets a head for the number in use.

## Near tasks

`docs/germio_problems.md`, part 3, row 9 says that the version of
`germio` is still 0.1.0. It does not name the badge, and no task is
open. In opinio, `TASK-006` is about reading the phase from the badge.

## How it was measured

The badge line of each `README.md`, `git log` for the last change of
`README.md` and the commits after it, `package.json`, and the first
head of `CHANGELOG.md`.
