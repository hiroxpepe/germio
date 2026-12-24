# The climb and the wall that no hand holds (a draft)

**This is a draft.** Nothing here is a task till the master says so, and no code is to be made from it. It was started on 2026-12-24. More thought is to be put in from 2026-12-25.

## 1. Why there is a draft

`tropika` has walls that the cat is not to climb. `stemic` has none. Four things came to light while the cat was tried at such a wall.

| No. | What came to light | How it is known |
| --- | --- | --- |
| 1 | The climb is not in Germio. `stemic` has the code, and `tropika` has a copy of it that was changed | Read in the code |
| 2 | In `stemic`, a wall of two blocks of 1 meter, one on the other, is not climbed. The body stops at the top of the first block and goes down | Measured on the PC on 2026-12-15 (`TASK-103` in the done list of `modio`) |
| 3 | A running body at a wall that is not climbed goes to the left or the right, or comes down very slowly | Seen by the master in play |
| 4 | "A hand holds on it" was a value of each block in `super-nekokun` (`canClimb` in `Common.cs`). Germio has `_CAN_HOLD` in its `Common.cs`, and nothing for the climb | Read in the code |

## 2. What the master has settled

1. `stemic` is the one that is right. When a thing goes wrong in a game, all its values are put beside those of `stemic` first.
2. There is one Germio. No game has a different way of its own. A game may change the values of its objects, and no more.
3. The way through the levels of `tropika` is not changed.
4. The climb is to go into Germio.
5. A wall of blocks of 1 meter, one on the other, is to be climbed, in `stemic` too.
6. The climb and the wall that no hand holds are designed at the same time.
7. A good idea puts all the troubles right at one time.

## 3. The design

There is one sort of wall. The only difference is one value of the block: a hand holds on it, or not. When nothing is said, a hand holds on it, so the blocks of `stemic` stay as they are.

| No. | What | `stemic` now | `tropika` now | After |
| --- | --- | --- | --- | --- |
| 1 | Where the climb is | Its own file | A changed copy | In Germio, one time |
| 2 | Blocks one on the other | The climb ends at the first one | Climbed, by the code. Not measured | Climbed to the top |
| 3 | A wall that is not climbed | There is none | The name `Wall_...` | A `Block_...` with the value off |
| 4 | How much a wall keeps a body back (`friction`) | 0.6 | 0.6, and 0 on a wall that is not climbed | 0.6 on all |
| 5 | In the air at a wall that is not climbed | There is none | The body goes to the left or the right | Germio takes the body down, at 6 meters a second |
| 6 | A wall that is not 1 meter high | The numbers are not right | The same | Right for any height |

The last part of rows 2, 5 and 6 is read from the code, and is not tried.

**How row 5 comes about.** `Human.cs` has a part named "Freeze". When a body is stopped at the side of a `Ground` or a `Block`, it moves the body down, up, or to the left or the right. Before `bfc026a`, the body was taken for one on the ground after the first move down, so from then on it went to the left or the right. Now the ground is taken from the touches under the body (`FootState`), so in the air the move down goes on.

**How row 6 comes about.** `GetReach` in `Human_Extensions.cs` takes how high the body is over the foot of the block, times the height of the block. This is right for 1 meter only. The code says so itself, with a `FIXME`.

## 4. The work, if it is taken up

| No. | Where | What |
| --- | --- | --- |
| 1 | `germio` | Do the checks on the PC that are open in `TASK-115` |
| 2 | `germio` | Move the climb of `stemic` in, with no change to what it does |
| 3 | `germio` | Keep all the blocks that the hands are on, and end the climb when the last one is let go. `Grip.cs` of `tropika` does this now, with tests |
| 4 | `germio` | Put the value for the climb in `Common.cs`. With it off, no climb starts, and the body is not moved up |
| 5 | `germio` | Make the numbers of a wall right for any height |
| 6 | `stemic` | Take its own climb out, and use the one of Germio |
| 7 | `stemic` | Check: walls of two and of three blocks are climbed. At a wall with the value off, the body does not go to the side, and comes down well |
| 8 | `tropika` | Take out its copy of the climb, `wall.physicMaterial` and `PartTouch.cs` |
| 9 | `tropika` | Give the walls the name `Block_...`, with the value off |
| 10 | `modio` | Make the NPC see a wall that is climbed in the new way |

`tropika` is not touched till row 7 is good.

## 5. What is still open

| No. | The question | The idea till now |
| --- | --- | --- |
| 1 | When does a climb start? In `stemic` it is only at the moment when the hands come to the wall with the run button down | It starts when the button is down and the hands are on the wall, as in `super-nekokun`, and as in `tropika` now. The master has not said yes or no |
| 2 | How is the body to come down at a wall that is not climbed? | At 6 meters a second, by the part of Germio that is there now. It has to be tried first |
| 3 | When is a body moved up at a wall? | Only in the last 0.5 meter under the top. For a block of 1 meter, this is the same as now |
| 4 | When do the hold and the push go into Germio? | After the climb. Only `tropika` has them now |
| 5 | A floor on a wall that is not climbed has an edge, and a hand would hold on it | The same value, off, on that floor. In `tropika` the code looks at the name `Ground_top` now |

## 6. Ideas that were turned down

Do not give these again.

| No. | The idea | Why not |
| --- | --- | --- |
| 1 | A `friction` of 0 on the walls | It takes away what is seen, and not the cause. The body then goes to the side |
| 2 | A top speed to the side | The same |
| 3 | Code for the push in `tropika` only | It makes a Germio that is different for one game |
| 4 | Small lines cut down the box of a wall, to stop the body from going to the side | It takes away what is seen, and not the cause |
| 5 | The `friction` of `stemic` on the walls, and nothing more | The slow way down comes back |
| 6 | A wall of blocks of 1 meter is one that is not climbed | That is an error of the climb, and not a rule |
| 7 | New ways through the levels, made for the climb of 1 meter | The ways are not changed |

## 7. State of the PC on 2026-12-24

1. The PC has the newest Germio (`0ee504f`). Unity made it with no error, in `tropika`. The master tried level 1-1: the climb and the jump are as before.
2. `stemic` was not opened with it.
3. Unity gave 65 notes that are not errors when it made the code. They were not read.
4. On the PC, 27 `.meta` files of `germio` are not in Git. Unity made them, so they are right. They are to go in when the master says so.
