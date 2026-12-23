# The rule for a commit message is not the same in every repository

> A point to make better, found on 2026-12-10 at commit `ca1ef87`.
> It is about the whole family, and is kept here as `germio` is its
> base. Nothing in the repository was changed. The master decides.
>
> **Looked at again on 2026-12-23.** Still so: rows 3 and 4 hold the same words.

## What stands

`.githooks/commit-msg` is the same file in all seven `repositories`. It
lets through two first words, `Add` and `Update`, and seven types. The
papers that tell the agent the rule are not the same.

| No. | Repository | Where the agent reads the rule | What it says |
| --- | --- | --- | --- |
| 1 | `germio` | `CLAUDE.md` | Right: Add or Update, "the hook turns down Delete", seven types, the mark `-`, the name of the repository, the padding words |
| 2 | `quyno` | `CLAUDE.md` | Right: it sends the reader to `docs/standard/developing_standard.md` |
| 3 | `briko`, `animo`, `modio`, `signo` | `CLAUDE.md` | Wrong: "Add, Update, or Delete", and six types (no `style`) |
| 4 | opinio | `HANDOFF.md`, 60 lines under "TOP RULE" | Wrong: "ONE OF EXACTLY THREE WORDS: Add / Update / Delete". `CLAUDE.md` has no part on commits |

One more point holds in all seven: `docs/standard/developing_standard.md`
names 17 padding words, and the hook stops 40. The 23 others are
words such as `ok`, `own`, `work`, `here`, `true`, `plan`, `one`, and
`its`.

## Why it is a problem

The agent gives the master one commit message and waits for an OK. In
five of the seven `repositories` the paper lets the agent write
`Delete`, and the hook then stops the commit. The message has to
change, and the OK has to be asked for again.

## A way to put it right

1. Take the commits part of `CLAUDE.md` of this repository as the one
   text, and put it in `CLAUDE.md` of rows 3 and 4.
2. In opinio, take the 60 lines out of `HANDOFF.md`; they say what
   `CLAUDE.md` will say.
3. Write the 40 words of the hook in
   `docs/standard/developing_standard.md`, in every repository.

All of this is a change of papers. The hook does not change.

## Near tasks

None is open in `TASKLIST.md`, and `docs/germio_problems.md` does not
name this point. `signo` and `quyno` have a note of their own on it.

## How it was measured

A reading of `CLAUDE.md`, `HANDOFF.md`,
`docs/standard/developing_standard.md`, and `.githooks/commit-msg` in
each repository, and `diff` on the hook.
