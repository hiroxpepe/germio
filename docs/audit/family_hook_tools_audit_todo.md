# Nothing runs the tests of the hook tools, in any repository

> A point to make better, found on 2026-12-10 at commit `ca1ef87`.
> It is about the whole family, and is kept here as `germio` is its
> base. Nothing in the repository was changed. The master decides.
>
> **Looked at again on 2026-12-23.** Still so in `germio`: the 23 tests pass, and nothing runs them by itself.

## What stands

The folder `tools/` holds the Node programs that the hook uses to stop
a commit: the word check, the check of `TASKLIST.md`, and the check of
`ROADMAP.md`. The same was looked at in `germio`, `briko`, `animo`,
`modio`, and opinio.

| No. | Fact | Detail |
| --- | --- | --- |
| 1 | Test files in `tools/` | 2 in each of the five: `validate_phase_test.js` and `validate_plan_test.js`, 23 tests |
| 2 | Who runs them | No one. The hook does not. In opinio, `npm test` runs 46 other tests, and not these |
| 3 | The command in their first lines | `node --test tools/`. On Node 22 it fails in all five: "Cannot find module" |
| 4 | A command that works | `node --test tools/validate_phase_test.js tools/validate_plan_test.js`: 23 pass in all five |
| 5 | Tests of the word check (`basic_english_check.js`) | None |
| 6 | The seven files of the checks | The same, byte for byte, in the five and in `signo` |
| 7 | `.githooks/pre-commit` | The same in the five. `signo` and `quyno` each have one more step |

The word check has rules that are easy to get wrong: it does not read a
word in code marks, it does not read a word that starts with a big
letter in the middle of a line, and it takes `'s` off a word. No test
holds these rules in place.

## Why it is a problem

These tools decide if a commit goes through, in every repository. If
one of them breaks, it may let everything through, and no one sees it.
The files are copies, so a fault that is put right in one repository
stays in the others till it is copied.

## A way to put it right

1. Put right the command in the first lines of the two test files.
2. Run the 23 tests in the hook, before the checks of the files. They
   take about 0.2 seconds.
3. Write tests for the word check: one for each of its rules. These are
   new tests, so they come first, red, on a GO.
4. Make each change in one repository, and send the same files to the
   others in one group ask.

## Near tasks

None is open in `TASKLIST.md`, and `docs/germio_problems.md` does not
name this point. `signo` and `quyno` have a note of their own on it.

## How it was measured

The two commands of rows 3 and 4 were run in each of the five (Node
22), and `diff` was run on the files against the ones of `signo`.
