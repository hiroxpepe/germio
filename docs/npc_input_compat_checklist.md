# NPC input — making Human run true for a player and an NPC, either one

> Made 2026-09-22, after a hard look at whether an NPC (an enemy or a
> friend, run by animo's own Engine) could ever move, jump, and climb
> the very same way `Pete` (the player) does, through the very same
> `Human` code. No line of this is built yet. This is the family's
> first attempt at this — no other repository here has ever done it.

---

## The true finding, held first

`Human : InputMapper` reads its own five buttons
(`Up`/`Down`/`Left`/`Right`/`Y`/`B`) straight off a real device,
through `Keyboard.current` / `Gamepad.current` — Unity's own single,
shared pointer to *the one* real device in play. `mapGamepad()`
sets every field again to this shared pointer, new, every frame, for
every instance. Given more than one `Human`-based body at once (a
player and an NPC, or two NPCs), every one of them would fight over
this one shared pointer — not simply "fail to read AI input" but instead steal the player's own real input, or steal a UI object
(below).

## Two roads, held and dropped

**Road A — a real Unity Input System virtual device per NPC, driven
by `InputSystem.QueueStateEvent`.** Dropped outright. `.current`
itself moves to point at whichever device was touched last — so a
virtual device, once written to, would itself become `Gamepad.current`,
locking the player's own real pad out. Never checked for zero
garbage either; `QueueStateEvent` is Unity's own closed code, held
nowhere in this repository to check against.

**Road B — replace the button fields' own type outright, in one
sweeping change.** Dropped as too broad and too unclear on its own —
it never said what the new type should hold, nor how much of
`InputMapper` it would touch.

**What both missed:** the question was never "which trick changes the
device." It was always about `InputMapper` itself — its own grain
was too fine (a real, named Unity type, `ButtonControl`), tied to one
real, shared device. The fix is `InputMapper` made to work the same true way
with either a real device or a computed one, at its own root.

## The one true grain, checked against real use

Every one of the five buttons is asked only three true questions,
checked live across the whole of `Human`, `Human_Acceleration`, and
`InputMapper` itself:

```text
interface IButtonState {
    bool isPressed { get; }
    bool wasPressedThisFrame { get; }
    bool wasReleasedThisFrame { get; }
}
```

No other member of `ButtonControl` is ever read. `Human` itself
never needs to change at all — it already only ever reads these
three, off a field; only the field's own type, and what fills it,
must change.

## What still stands in the way, found live, not yet settled

+ [ ] `mapGamepad()` holds no `virtual` mark at all today (nor any
      access mark past its own default), so nothing may yet stand in
      for it. It must be opened up before an NPC's own fill-in can
      exist at all.
+ [ ] `VirtualControllerObject` is found once, by name
      (`Find(name: "VController")`), and is a single, shared UI
      object — the player's own on-screen touch pad. An NPC calling
      `mapGamepad()` unchanged would fight the player over showing
      and hiding this same object, every frame. An NPC's own fill-in
      must never touch it at all.
+ [ ] The vibration calls set up in `Start()` (phone vibration on a
      button press) read the very same button fields. Given to an
      NPC unchanged, they hold no true meaning, and must be held out
      of whatever an NPC's own `Start()` truly runs.
+ [ ] `protected static bool Look` is shared across every instance of
      `Human` at once — checked live, nothing anywhere sets it true,
      so it is dead, not yet a true bug. But it is a real, waiting
      one: the day anything sets it, one body's own "looking" would
      read true for every body at once, NPCs included. Held here so
      it is not found the hard way later.
+ [ ] `Human` is a `partial class`, split across several files
      (`Human_DoUpdate.cs`, `Human_DoFixedUpdate.cs`,
      `Human_Acceleration.cs`, `Human_Extensions.cs`). Whether an NPC
      stands as `Human` itself (given a computed fill-in for its own
      buttons) or as a true child class has not yet been checked against
      how a `partial class` truly splits.
+ [ ] The computed fill-in's own three true answers
      (`isPressed`/`wasPressedThisFrame`/`wasReleasedThisFrame`) must
      be worked out from one plain, given "is this held down right
      now" signal, held by the fill-in itself, checked once a frame
      against its own last-held value — not asked of Unity at all.
+ [ ] Where the "is this held down" signal itself comes from — how
      `germio`'s own `Deed` (a direction to move, a wish to jump)
      turns into five true button-shaped answers — is not yet
      worked out at all.
+ [ ] Zero-garbage, for whatever an NPC's own fill-in turns out to
      be, is not yet checked. `UniRx`'s own `Where`/`Subscribe`
      chain, checked live against its own held source
      (`Plugins/UniRx/Scripts/Operators/Where.cs`), holds true
      already — every true piece is made once, at `Subscribe` time,
      never again on a tick. Whatever new code an NPC's own fill-in
      adds must be checked the same true way, by a real run, not by
      eye.
+ [ ] Many bodies at once (a large NPC count named outright) has not
      been checked against `Start()`'s own per-instance cost (each
      one still calls `Find(name: "VController")` once, at its own
      start) — a one-time cost, not a tick cost, but not yet held
      true by a real number either.

## How a body gets onto a block, and its odd ways

Checked on 2026-12-12, in `stemic` `Level_2`, through the MCP tools. A
block 1 high stands between the body and `Home`. The NPC of `modio`
got stuck at this block, so these facts were read from the code and
then measured. An NPC must know them to get onto a block.

Two parts take a body onto a block: one is in `germio`, one in `stemic`.

| No. | Part | Where | What it does |
| --- | --- | --- | --- |
| 1 | Freeze | `germio`, `Scripts/Players/Human.cs` (the `OnCollisionStay` of a ground or a block) and `Human_Extensions.cs` | The body is on the side of a block, up or down is held, and its speed is under `0.02` for two frames in a row |
| 2 | Climb | `stemic`, `game/Assets/Scripts/Players/Abilities/Human_Climbable.cs` | The body goes up a block while `Y` and up are held. Not a part of `germio` |

What Freeze does, by the reach (the height of the body over the
block, as `GetReach` gives it):

| No. | When | What the body does |
| --- | --- | --- |
| 1 | On the ground, and the reach is under `0.5` or `0.99` or more | It moves to the side, at `0.3` a second |
| 2 | The reach is from `0.5` to under `0.99` | It is moved up, at `12` a second |
| 3 | Any other case | It is moved down, at `6` a second |

"On the ground" is what `Scripts/Core/FootState.cs` says (`TASK-115`):
touched from under, or so in the last `0.1` seconds. Freeze does not put
the body on the ground by itself.

The speed of Freeze has the up and down speed in it, so a body in the
middle of a jump is never frozen. Holding up also makes a jump lower:
`JumpPower` is `1.25` times more when neither up nor down is held.

What Climb does:

| No. | Step | The condition, from the code |
| --- | --- | --- |
| 1 | Start | The `RayBox` goes into a ground or a block, at that one frame, while `Y` is held (or `VirtualControllerMode` is on). `useGravity` is made false |
| 2 | Go up | While climbing, up is held: the body goes up `1.5` a second |
| 3 | Stop | `Y` is let go, or the `RayBox` comes out of the ground or the block. `useGravity` is made true |

**The odd way.** Climb starts only at the frame the `RayBox` goes into
the block. If the `RayBox` is in the block already, holding `Y` does
nothing. So the body must first go back, until the `RayBox` is out of
the block, and then come to the block with `Y` and up held.

The three ways measured (the floor at `-4.945`, the top of the block
at `-3.945`, the body put against the face of the block):

| No. | Keys | Highest point | What happened |
| --- | --- | --- | --- |
| 1 | Against the face: up held, then `B` | `-4.819` | Up alone made the body move to the side (Freeze, case 1). After `B` it stayed `0.12` up and went on moving to the side. Not on the block |
| 2 | `0.8` back, then up and `B` at once | `-4.311` | It came against the face at `0.63` up, fell to the floor, and moved to the side. Not on the block |
| 3 | `1.1` back, then `Y` held, then up held | `-3.945` | It went up the block, walked over it, came down the far side, and got to `Home` (`HomeReturned fired`) |

The `modio` NPC on 2026-12-12 jumped with `B` at this block, and did
the same as No. 1: it stayed `0.12` up, at `-4.83`. It did not know of
Climb.

+ [x] The size of the `RayBox`, and where it is from the body: read in
      the scenes on 2026-12-12. It is a trigger child of the body at
      `(0, 0.2, 0.225)`, `0.125` by `0.425` by `0.125`. It goes out
      `0.2875` in front of the middle, and from `0.0425` to `0.4675`
      over the feet. So going back `0.3` from a face is enough.

**A small step.** Measured on 2026-12-12, at the step of `0.25` in
`Level_1`: at a walk (up only) the body stops `0.17` from the side and
`Freeze` moves it to the side; at a run (up and `y`) the `RayBox` goes
in and Climb takes the body up at once. A body gets up any step higher
than `0.0425` only by Climb.

### Jumping, and taking hold in the air

Climb has no need of the ground: its start is only the `RayBox` going
into a ground or a block with `y` held (`Human_Climbable.cs`). So a body
that jumps with `y` held takes hold of a face it meets in the air, and
goes up it. This is how a body gets onto a ground with room under it,
which it cannot step or climb onto from below.

The numbers of a jump, from the code: `Human` gives one push up for one
step of `FixedUpdate` (`0.02`, `TimeManager.asset` of `stemic`) of
`JumpPower` times `12` times `2`. `JumpPower` is `10`, and `12.5` with
`y` held or with neither up nor down held. So the body goes up at
`6.0` a second with `y` (its feet up to `1.83`), and at `4.8` with up
only (`1.17`). Letting `b` go stops the going up `0.05` seconds after
(the abort jump).

Measured on 2026-12-12, in `Level_3`: the body on the top of the block
of `1` (x `-1` to `0`, z `2` to `3`), facing north west (`-42`),
with `y` and up held, and `b` pressed and let go at once:

| No. | Time | Feet | What happened |
| --- | --- | --- | --- |
| 1 | Before | `1.0` | on the block |
| 2 | Just after | `1.34` | the jump was cut short by letting `b` go (it went up only `0.34`) |
| 3 | Falling | `0.66` | it came to the south east corner of the ground with room under it (x `-7.25` to `-2.25`, z `4.5` to `9.5`, from `1.0` to `1.5`), under its top |
| 4 | Then | `0.76` to `1.46` | the `RayBox` went into the corner, and Climb took the body up |
| 5 | Last | `1.5` | on the top of that ground, running on |

**This was a chance, not a way (the master's word: `it was luck; it
was near`).** The jump was cut short, and the `RayBox` only just met the
corner. A jump that takes hold in the air must keep `b` held, so the
jump goes up all the way, and must be aimed at the middle of a face,
not at a corner.

+ [x] A jump with `b` held, from the same block toward that ground, is
      measured (below).

Measured on 2026-12-12, in `Level_3`: from the top of the same block, at
`-36`, with `y`, up and `b` held, not let go:

| No. | Time | Feet | What happened |
| --- | --- | --- | --- |
| 1 | Before | `1.0` | on the block |
| 2 | Top | `2.77` | the jump went up all the way, `1.77` (the code gives `1.83`) |
| 3 | Coming down | about `2.75` | the body went over the east face of that ground |
| 4 | Last | `1.5` | it came down on the top of that ground, with no climb |

From where it went up to where it came down was about `5.4` across, to
come down `0.5` higher. By the code, at `3.25` a second, it would be
`3.67`; so the body goes faster across in the air than on the ground.
Why is not yet known.
