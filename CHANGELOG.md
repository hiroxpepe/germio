# Change Log

## [Next]

### New

+ Three things for `germio.json`: first values that only one level has (`initial_state` in a node), a number that comes from another one (`from`), and a signal that a rule sends, right after or some seconds later (`request_signal`). The errors of the file come into the Console when a scene begins in the editor (`TASK-130`, not yet checked in Unity).
+ A rule with `once` fires one time in each play of a scene, and no more only one time in the whole game. What is there one time in a game has a flag in `keep`. `reset_history` clears the history for a new game (`TASK-129`, not yet checked in Unity).
+ A signal for each second (`_on_every_second`), for a touch (`TouchSignal`) and for a thing that is gone (`GoneSignal`). `GameSystem` has `SetFlag`, `KeepNow` and `SceneReader`, and the words of single games stand in one file (`TASK-128`, not yet checked in Unity).
+ An entry of `next` goes to its node when its `condition` is true, and a condition makes no memory in the middle of a play (`TASK-127`, not yet checked in Unity).
+ A rule of a node works in all nodes under it, and a signal goes to one scene at most (`TASK-126`, not yet checked in Unity).
+ `keep` in `germio.json`: the values that go from scene to scene, and stay when the game ends. The browser editor has a button for it, and `V038` and `V039` look at the names (`TASK-125`, not yet checked in Unity).
+ `WorldNames` (`Scripts/Core/WorldNames.cs`), a table of the kind and id of each thing in the world, with 5 tests. The part that fills it at scene load is not built.
+ `Sight` (`Scripts/Sight.cs`), a plain data holder for how far, and how wide, one character sees.
+ `V037`, a check on each Need name, that runs only where the names each persona holds are handed in from outside.
+ A function that reads a whole `germio.json` string, turns it into a `Scenario`, and runs `Validate` on it, with no Unity call at all.
+ `ShaderSetUp` (`Scripts/Editor/ShaderSetUp.cs`), which keeps every shader under `Shaders/` in the list of shaders always included.
+ `IButtonState`, `ComputedButtonState`, `ButtonSet`, and `UseButtonSet` on `InputMapper`: the buttons of a body can come from a set, and not from a device, so an NPC runs through the same `Human` as a player.
+ `GroundProbe` and `MotionButtons`: the ground ahead as numbers, and a motion turned into buttons.
+ The record of a play (`PlayRecord` and the classes beside it), the numbers of a look (`PlayLook`), the trace of a play (`PlayTrace`), and its play back (`PlayTraceDriver`).
+ `FootState` (`Scripts/Core/FootState.cs`), the one place that says if a body is on the ground.

### Changed

+ A game may have its own sounds in place of those of `SoundSystem` (`Instead`), and a sound that goes on may have its own `volume` and `pitch` (not yet checked in Unity).
+ A game may ask for no shake of the phone when a button goes down (`UsesVibration` of `InputMapper`). With nothing asked it is as before (not yet checked on a phone).
+ A game may ask for a turn that begins and ends bit by bit (`TurnStart` and `TurnEnd` of `Human`). With nothing asked it is as before (not yet checked in Unity).
+ `ShaderRegistrar` is now `ShaderSetUp`. The package type now includes runtime shader assets, and the `.meta` files of the whole package were made new at one time.
+ `package.json` asks for Unity 6 (6000.0), and names `com.unity.inputsystem` and `com.unity.ugui`.
+ A body is stopped at every landing in the same way, on a ground and on a block. More than 0.1 seconds after it leaves the ground, it cannot jump.

### Put right

+ A signal made memory the first time in each scene, and each notify made a text for a log that no one writes (`TASK-128`).
+ The rules read the history, a save file that was cut off does not stop a game, the first values of a game are there at its first start, and a fall goes the way that the rules say (`TASK-124`, not yet checked in Unity).
+ A body that went at a wall a little off straight was sent to the side, and fast. `WallPush` (`Scripts/Core/WallPush.cs`) takes away the part of the push that goes into the wall (played in `tropika`, not yet in `stemic` and `sn2`).
+ The look round had no end up or down, so the view went the wrong way up. Up was down, and two ways at one time did not go. It now stops at 80 degrees, and goes the way of the button (looked at in Unity on the PC).
+ The sound of a piece was cut by a landing, a jump or a climb. `SoundPlayer` gives each short sound a source of its own (not yet checked in Unity).
+ On a phone, one press of a button was a press in the next scenes too, till the finger was gone. `ButtonWait` keeps it from that (not yet checked on a phone).
+ On an Android phone, `germio.json` was not found, since it is inside the package of the game, and the game went on with no rules and no word. `ShippedFile` (`Scripts/Core/ShippedFile.cs`) reads it, the Snapshots go to a folder that the game may write to, and a game with no `germio.json` tells an error (not yet checked on a phone).
+ A jump that touched the next floor while going up was stopped as a landing (not yet checked in Unity).
+ `mapGamepad()` gave an error in every frame when a pad was named and none was there.
+ The browser editor dropped `request_deed` and `update_need` on a save.

## [0.1.0] - 2026-08-23

### Added

+ `package.json`, `Scripts/Germio.asmdef`, `Scripts/Editor/Germio.Editor.asmdef` — the files a Unity Package needs.
+ `actor` on `Rule`, `request_deed` and `update_need` on `Command`, and four questions a deed puts to its own past on `Target` (`not_in_memory`, `not_given_to`, `keep_from`, `new_again_after`).
+ `TargetMark`, for putting a found id in place of the `$target` mark.
+ `SpeechSize`, the sums behind a line spoken over a character's head.
+ `Tests~/ModelTests` and `Tests~/CoreTests` — this build now checks itself, with 744 tests, rather than leaning on a game to do it.

### Fixed

+ `AndNode`, `OrNode` and `NotNode` held their own sides private, so a `history.*` call inside `&&`, `||` or `!` always gave back `false`. Both sides are now held open, and history is read at any depth.
