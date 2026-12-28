# How a Phone Game Was Made on Germio, from the First Part to the Phone

> Written on 2026-12-27, and more on 2026-12-28, from the work on `tropika`: 24 levels, on the phone of the owner. It is for a chat or a person who makes the next game on Germio. It has each step in order, with what goes in, what is run, what comes out, how it is seen that the step is done, and what went wrong at that place.
>
> `game_startup.md` says **what** to make: the look, the size of a body, the places, the rules of the work. Read it first. This page says **how** it was made, and goes on where that page stops: levels from fixed parts, screens, music, the phone and the start page.
>
> "Seen" is what Unity or a phone showed. "By code" is what a tool worked out. "Trial" is a number that nobody has settled. "Not done" is what nobody has tried. Do not take one for the other.

---

## 1. The whole way

```mermaid
flowchart TD
    A["1. Settle the parts<br/>and their sizes"] --> B["2. Draw one level<br/>on squares"]
    B --> C{"Owner: is this<br/>the right look?"}
    C -->|no| B
    C -->|yes| D["3. Make it in Unity<br/>and let the cat try it"]
    D --> E{"Owner plays"}
    E -->|no| D
    E -->|yes| F["4. All other levels<br/>in the same way"]
    F --> G["5. The way to the door<br/>by code, then in Unity"]
    G --> H["6. Enemies, roofs,<br/>fires, small things"]
    H --> I["7. What floats,<br/>and the three modes"]
    I --> J["8. What is on the screen"]
    J --> K["9. The screens that move,<br/>and the list of levels"]
    K --> L["10. The music"]
    L --> M["11. The phone:<br/>name, sign, first file"]
    M --> N["12. Tries on the phone"]
    N --> O{"Owner plays<br/>on the phone"}
    O -->|a fault| N
    O -->|good| P["13. The start page<br/>with all pictures"]
    P --> Q["14. The store"]
    classDef owner fill:#FBD0D5,stroke:#DD4656,color:#343A4A
    classDef work fill:#EEF0F4,stroke:#343A4A,color:#343A4A
    class C,E,O owner
    class A,B,D,F,G,H,I,J,K,L,M,N,P,Q work
```

| No. | Step | Done when | How it is in `tropika` |
| --- | --- | --- | --- |
| 1 | The parts | Each part has a fixed size, and the owner said yes to each | Done |
| 2 | One level on squares | The tool finds no fault, and the owner likes the drawing | Done |
| 3 | One level in Unity | The cat gets up where it has to, and not where it must not | Done |
| 4 | All levels | Each one has a map of its own | Done |
| 5 | The way to the door | The cat goes it with the buttons, with no help | 22 of 24, before the roofs were there. After that only five levels were gone again, and 5-3 had one bad step |
| 6 | Enemies and things | The places come from numbers, and not by eye | Done |
| 7 | Three modes | All three pieces are reached in each mode, by code | Done |
| 8 | The screen | The owner reads it on every ground: grass, sand, snow, hot rock | Done |
| 9 | The other screens | Pictures from Unity were looked at, one by one | Done |
| 10 | The music | Each scene has its song, and nothing is cut from it | Done |
| 11 | The first file for a phone | The build ends with no error | Done |
| 12 | Tries on the phone | Each fault was seen before, and is gone after | Going on |
| 13 | The start page | The plan and the picture of each level are in it | Done |
| 14 | The store | It is in the store | Not done |

**Do step 11 much earlier in the next game.** Put one level with one title on a phone at the end of step 3. The faults of the phone all came out on the last day, and three of them were in `germio` from the start (section 13).

---

## 2. Who does what

| No. | Who | What |
| --- | --- | --- |
| 1 | The owner | Says what he wants, says yes or no to a drawing, plays, and says GO. He draws all faces. He makes the songs in another chat |
| 2 | The LLM | Asks one thing at a time, makes the tools, the code, the tests and the papers, and proves that it works |
| 3 | The PC of the owner | Has Unity. It makes the scenes, the `.meta` files, the pictures and the file for the phone |
| 4 | Webio (`opinio`) | Takes a file from the chat to the PC, does its steps one after the other, and brings the answer back |

One round is: the LLM makes a file for Webio, the owner says Yes to the push, the PC works, the answer comes back as a file, and the LLM **looks at each picture** before it says OK.

---

## 3. What is in which folder

| No. | Folder | What is in it |
| --- | --- | --- |
| 1 | `tools/part_trial/maps` | One map of squares for each level. **This is where a level is changed** |
| 2 | `tools/part_trial/src` | The tool: makes the parts, finds faults, finds the way, the enemies, the roofs and the places of the pieces, and draws the plans |
| 3 | `tools/letters` | Makes all letters, marks and the sign of the game |
| 4 | `game/Assets/Layouts` | What the tool writes for Unity: the parts, the things, the way, and the enemies |
| 5 | `game/Assets/Editor` | Makes the scenes from these files, and the file for the phone |
| 6 | `game/Assets/Scripts/**/Rules` | The rules of the game with no Unity in them. Tests run on them in a second |
| 7 | `game/Assets/Scripts` | The code that needs Unity. It asks the rules, and does as they say |
| 8 | `game/Assets/StreamingAssets/germio.json` | Which scene comes after which |
| 9 | `docs/worklog` | Each day: what was said, what was done, what went wrong, and why |

Nothing in a scene is made by hand. When a scene is lost, a menu makes it again.

---

## 4. Step 1: the parts of a level

A level is built from a small number of fixed parts, as a child builds with blocks. The owner settled them one at a time.

| No. | Part | Size in meters | Rule |
| --- | --- | --- | --- |
| 1 | Floor plate | 2.5, 5, 7.5 or 10 to a side, 0.5 high | All floors are plates. The side is climbed |
| 2 | Wall | 2.5, 2, 1.5 or 1 wide, 3 high, 0.5 deep | Not climbed. A wall and a plate make a step of 3.5 |
| 3 | `Pillar`, and the two corners | 0.5 to a side, 3 high | At each corner, and under a roof |
| 4 | Block | 1 or 0.5 to a side | To stand on, to climb, to push, to take along |

1. All parts stand on a grid of 0.25 meters, and all plates on a net of 2.5.
2. No part is made to fill a hole. When a hole is there, the plan is wrong.
3. The high rock is made of the same walls and plates. No great box takes its place.
4. The look comes from the end of the name of a part: `Grass`, `Cliff`, `Polish`, `Panel`. So one level may be grass, sand or snow with the same parts.
5. A smooth wall (`Polish`) is the sign for "no hand holds here". It has the same color in all worlds.

The sizes are in `docs/level_parts.md` of `briko`. Take them as they are. The first try with other sizes put 4,982 blocks into the holes, and was turned down.

---

## 5. Step 2 and 3: one level, from a drawing to Unity

### 5.1 The map

One JSON file for each level. It has squares of 2.5 meters with their height, the walls, the blocks, the water, the start, the door, the three pieces, and what does something.

### 5.2 The commands

```text
dotnet run --project tools/part_trial/src -- maps tools/part_trial/maps game/Assets/Layouts <folder for pictures>
```

| No. | What comes out | What it is for |
| --- | --- | --- |
| 1 | `Parts_1_1.json` | The parts, for Unity |
| 2 | `Parts_1_1_things.json` | What does something: levers, blocks, sand, ice |
| 3 | `Parts_1_1_way.txt` | The way from the start to the door, step by step |
| 4 | `enemies.json` | All enemies, with the mode from which they are there |
| 5 | `Parts_1_1.ppm`, `Parts_1_1_life.svg` | The plan, and the marks that go over it |

The tool stops when a part has a wrong size, when it is not on the grid, when two parts are in one place, or when something is in the air that was not made to float.

### 5.3 In Unity

| No. | Menu | From the outside | What it does |
| --- | --- | --- | --- |
| 1 | `Make the levels with the fixed parts` | `GameDev.Editor.PartScene.Make` | Makes all scenes from these files |
| 2 | `Try the levels with the fixed parts` | `GameDev.Editor.PartCheck.GoAndClose` | The cat goes the whole way with the buttons |

Write the names of the levels into `game/Logs/part_only.txt` to try only those. **Do not try all levels each time.** The owner said so, and he is right: a round of all 24 takes many minutes.

### 5.4 What was hard at this place

| No. | What was seen | Cause | What to do |
| --- | --- | --- | --- |
| 1 | The leap from one block to the plate at 3.5 did not come up | The side of the plate held the body, because the body is pressed to it | The body is smooth while it is in the air |
| 2 | A leap from close to a wall comes 1.46 up, and from a little way off 1.78 | The wall takes some of the leap | Begin the leap a little way off, in the tool too |
| 3 | The key was never taken up | The cat had to come nearer to it than the box of the key lets it | Stand as near as the box lets it |
| 4 | A thin line of light was at the edges | The side of a wall and the plate over it did not meet | A test looks for light between two parts in each level |
| 5 | A leap in the plan went through rock | The tool looked at squares of 2.5 | It looks at places of 0.25 now |

---

## 6. Step 4 and 5: all levels

1. **Make a map for each level by hand, from the thought of the level.** One line is enough for the thought: "four rooms, and each lever makes one part of the bridge". A map that a tool made out of an older level was not good.
2. No two levels have the same thought. Put the 24 lines in one table and look at them side by side.
3. A level is not the same on its two sides, is not shut in by high rock, and shows all of itself: what is seen at the start is the place where the player will be later.
4. No floor and no wall with nothing on it. Each one has a plant, a stone, a fire or a leaf.
5. The door is north of the start in each level. So a needle for north helps a player who is lost.
6. The way by code is one check, and the way in Unity is another. Say which one was done.
7. The way in Unity puts the cat at the end of a step that went wrong, and writes `NG` for that step. So one bad step does not stop the rest.

| No. | What the check by code asks | Why |
| --- | --- | --- |
| 1 | With all tricks the door and all pieces are reached | The level can be done |
| 2 | With no trick the door is **not** reached | The trick is needed |
| 3 | After each act there is still a way on | The player is never shut in |

---

## 7. Step 6: enemies and small things

| No. | Point | Rule |
| --- | --- | --- |
| 1 | The places | A tool finds them: near the way, and not where a jump comes down, not on the way of a block, not before a piece, a lever or the door |
| 2 | How near | 1.5 meters from the way where there is room, and 4 at most. At first 26 of 46 were more than 1.5 meters away, and the owner said "they do not come out at all" |
| 3 | The color | It says how hard one is, and says the same in all worlds: gray, green, purple |
| 4 | More by the mode | 47, 89 and 131 in all. One of an easy mode is in the harder ones too, at the same place |
| 5 | The strong ones | Six other cats, one in a level at most. The music goes away while one is near, so music says that a place is safe |
| 6 | Roofs | Only where the trick is still needed and the start still sees the level |
| 7 | Fires | Their light is made in the shader. A light of Unity draws each part once more for each fire |

One that is not in the mode is put away before the level begins. Then no other code has to know of modes.

---

## 8. Step 7: what floats, and the three modes

1. The level is **the same** in easy, normal and hard. Only the places of the three pieces and the number of enemies change. So one level is made, and three are played.
2. In each level one thing floats, and no two have the same form. In hard one piece is on it. The floating thing is a great part of the world of STUDIO MeowToon.
3. A piece has a color for each mode: yellow, blue and green, pink. The same colors are on the screen and in the list of levels.
4. Who falls from the floating thing comes to a place from which he gets up again.

```text
dotnet run -c Release --project tools/part_trial/src -- modes tools/part_trial/maps game/Assets/Layouts/enemies.json <folder for pictures> 1_1,2_3
```

The last word names the levels. With none it does all of them, and takes about 9 minutes.

**A trap:** when the owner asked for this, the first answer was a plan for great new things. He said: "Wait. This is no great change." When a level is good, put in a little, and take nothing out.

---

## 9. Step 8 and 9: the screen, the letters and the other screens

### 9.1 What is always on the screen

| No. | What | Where |
| --- | --- | --- |
| 1 | A needle for north, with a letter | At the top on the left |
| 2 | The three pieces | Under it |
| 3 | The level and the mode | At the top on the right |

### 9.2 The letters

1. The words that do not change are pictures. `node letters.js` in `tools/letters` makes them all from one file of letters, in white, with a small shadow.
2. The words that the code writes use a file of letters that is made from one picture with all letters.
3. What is picked is yellow. Nothing else is.
4. Look at them on grass, sand, snow and hot rock. On snow the shadow had to be two points deep.
5. **A trap:** the germio node has a `name`, and it is seen for a moment when a level begins. A word of the work ("1-1 parts") was in it, and nobody saw that till pictures of all levels were taken.

### 9.3 The screens that move

The title, the picking of the mode, the list of levels and the end have a level behind them. It is made of the parts of that level, with no code and no bodies on them.

| No. | Rule | Why |
| --- | --- | --- |
| 1 | No screen shows a level that the player has not come to | The first title had the last world in it. That tells too much |
| 2 | Each button works at any time | Nobody waits for a camera |
| 3 | Take a picture at each part of the move, and look at all of them | A flag was before the camera two times |

### 9.4 The list of all levels

1. It has three marks for each level, one for each mode. A mark gets its color when the level was done.
2. **Any level may be picked at any time.** The owner likes this, and it is a part of the game: one may skip through all levels to hear the songs.
3. The song of the level plays when the pick has stayed for half of a second.
4. What was done is kept in a small file in `Application.persistentDataPath`. A fault of the file never stops the game.

---

## 10. Step 10: the music

| No. | Step | Rule |
| --- | --- | --- |
| 1 | The files | `ogg`, one for each level, and one each for the title, the end and a level that is done. No `mp3`: it puts a gap at the start and the end |
| 2 | The names | A table in one place says which scene has which file |
| 3 | The round | All of the file goes round. Nothing is cut |
| 4 | Unity | `Compressed In Memory`, `Vorbis`, quality 0.7, and not read before it is played |
| 5 | The check | Each scene has its song, and each song is as long in Unity as in the file, to the last sample |
| 6 | **On a phone** | Set `m_SampleRate` in `ProjectSettings/AudioManager.asset` to `48000`. With 0 Unity plays at 24000 on a phone, and the high notes are lost |

A push takes 50 MB at most. 27 songs did not go into one. Make two of it.

---

## 11. Step 11: the file for a phone

### 11.1 The settings

| No. | What | Where | In `tropika` |
| --- | --- | --- | --- |
| 1 | The name for the phone | `applicationIdentifier` in `ProjectSettings.asset` | `com.meowtoon.tropika`. `com.meowtoon` comes from a name on the web that the owner has. **After the game is in the store it may never be changed** |
| 2 | The sign | `m_BuildTargetPlatformIcons` | Made by `tools/letters/icon.js`, and put in by `PhoneMaker.GiveSign` |
| 3 | The first Android that it runs on | `AndroidMinSdkVersion` | 29 |
| 4 | The Android it is made for | `AndroidTargetSdkVersion` | 34. The store asks for more. Look it up before the work |
| 5 | The way of building | `scriptingBackend` | `IL2CPP`. For a try only the 64 bit part is made |

### 11.2 The sign

A phone cuts the sign to a form of its own. So it has a back and a front, each 432 by 432, and only the 288 in the middle are sure to be seen. Phones of before take one picture of 192. The store takes 512 by 512.

1. Take it from the game: one figure from near, one thing, one ground with another color.
2. No words. The name is under it.
3. Look at it at 48 points. That is what a person sees.

### 11.3 The build

`PhoneMaker.MakeTrial` makes the file with no hand. It changes three settings for a try, and puts them back at the end: only 64 bit, the key of a trial, and one `apk`.

| No. | What | Number, as seen |
| --- | --- | --- |
| 1 | The first build | 380 seconds, since all pictures are made for Android |
| 2 | A later build | 99 to 210 seconds |
| 3 | The file | 86 MB on 2026-12-27, and 91 MB on 2026-12-28 with the new sounds |
| 4 | Room on the disk of the PC | 12 GB were free at the first one, and that was enough. How much it takes was not measured |

The file is `game/Logs/phone/tropika.apk`. It is in no commit.

**The build takes what is on the PC, and not what is on GitHub.** So a trial that was not pushed is in it too. On 2026-12-28 the trial for a wall (`TASK-121`) went to the phone in this way, and so did the scenes that were made again and not pushed. Say this to the owner, and write it down with the number of the commit.

### 11.4 What has to be there before the first time

| No. | What | How it is seen |
| --- | --- | --- |
| 1 | Unity with the part for Android, its SDK, its NDK and its JDK | The folder `Editor\Data\PlaybackEngines\AndroidPlayer` has `SDK`, `NDK` and `OpenJDK` in it |
| 2 | On the phone: the settings for people who make programs are open, and `USB debugging` is on | `adb devices` gives one line that ends with `device` |
| 3 | The phone has said yes to this PC | If not, the line ends with `unauthorized`. The question is on the glass of the phone |
| 4 | A yes of the owner to put the game on his phone | Say the name of the package, that the old one is written over, and how it is taken off again |

`adb` comes with Unity. Nothing more is put on the PC:

```text
C:\Program Files\Unity\6000.3.14f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe
```

### 11.5 From the PC to the phone, step by step

This is the way of 2026-12-28. It went from the start to the end in one round, with no fault. All of it is in one file for Webio, and there is no push in it, so nobody has to say Yes.

What the owner does:

| No. | What |
| --- | --- |
| 1 | He puts the phone on the PC with a USB line, and takes the lock off |
| 2 | He stops the play, and closes the Unity of this game |
| 3 | He opens the file with Webio, and waits |

What the PC does:

| No. | Step | It is good when | It stops when |
| --- | --- | --- | --- |
| 1 | Wait till the Unity of this game is closed | `FREE` | It is open after 10 minutes |
| 2 | Say the last commit, and take the old `apk` away | `READY` | — |
| 3 | Start Unity with no window, and with a log of its own | `STARTED` | — |
| 4 | Wait till that Unity has ended. Write a line each 15 seconds | `Unity has ended` | — |
| 5 | Read the log | `[PhoneMaker] Succeeded, 0 errors` | That line is not there |
| 6 | Wait for the phone. Write a line each 5 seconds | `PHONE_OK` and the name of the phone | No phone after 10 minutes |
| 7 | Put the game on it | `Success`, and `lastUpdateTime` is now | `INSTALL_NG` |
| 8 | Start it, wait 14 seconds, take one picture, read the log of the phone | There is a `pid`, no error, and the title is on the picture | — |
| 9 | Open Unity again, for Windows | `OPENED` | — |

Step 2 is there for a reason: with the old file gone, a build that went wrong is never put on the phone as if it were the new one. The phone comes at step 6, after the build, so that it does not have to be on the line for all the time.

Step 3, the build:

```text
start "" "C:\Program Files\Unity\6000.3.14f1\Editor\Unity.exe" -projectPath <game> -batchmode -quit -buildTarget Android -executeMethod GameDev.Editor.PhoneMaker.MakeTrial -logFile <game>\Logs\phone.txt
```

Step 5, the words to look for in the log:

```text
error CS|Exception:|Shader error|Error building|BUILD FAILED|FAILURE:
```

Step 6 to 8, the phone:

```text
adb devices
adb shell getprop ro.product.model
adb shell pm list packages meowtoon
adb install -r <game>\Logs\phone\tropika.apk
adb shell dumpsys package com.meowtoon.tropika
adb shell input keyevent KEYCODE_WAKEUP
adb logcat -c
adb shell am force-stop com.meowtoon.tropika
adb shell monkey -p com.meowtoon.tropika -c android.intent.category.LAUNCHER 1
adb shell screencap -p /data/local/tmp/tp.png
adb pull /data/local/tmp/tp.png <game>\Logs\phone\tp.png
adb shell rm /data/local/tmp/tp.png
adb shell pidof com.meowtoon.tropika
adb logcat -d -v time Unity:W AndroidRuntime:E DEBUG:E *:S
```

Step 9, open Unity again:

```text
start "" "C:\Program Files\Unity\6000.3.14f1\Editor\Unity.exe" -projectPath <game> -buildTarget Win64 -executeMethod GameDev.Editor.PartScene.Open
```

Give `-buildTarget Win64` here. If not, the editor opens for Android.

With `-r` what the player has done stays. It is in `/sdcard/Android/data/com.meowtoon.tropika/files`. To take the game off again: `adb uninstall com.meowtoon.tropika`. That takes away what the player has done too, so ask first.

### 11.6 When it does not go

| No. | What is seen | What to do | Seen or not |
| --- | --- | --- | --- |
| 1 | `adb devices` gives no line | Another USB line, take the lock off, then `adb kill-server` and `adb start-server`. After a build Unity stops its server | Seen on 2026-12-27. On 2026-12-28 the server started by itself |
| 2 | The line ends with `unauthorized` | Say yes on the glass of the phone | Not seen here |
| 3 | `INSTALL_FAILED_UPDATE_INCOMPATIBLE` | The game on the phone was made on another PC, with another key. It has to be taken off first, and what the player has done goes with it. **Ask the owner first** | Not seen here |
| 4 | The build says `BUILD FAILED` | Read the lines before it. The first `error` is the one that counts | Not seen here |
| 5 | The game starts and ends at once | `adb logcat -d -v time AndroidRuntime:E DEBUG:E *:S` | Not seen here |
| 6 | A thing is pink | Its shader is not in the file, or does not work on the phone. Look for `Shader error` in the log of the build | Not seen here |

### 11.7 What to tell the owner after it

1. OK or NG first, and the name of the phone.
2. What was seen, and by what. One picture of the title says nothing of the water, the sound or the speed.
3. What he is to look at, in a short table. Take it from the parts "Not seen yet" in the record of the days.
4. Which letter is on which button. The glass has the letters of the code, and the pad in his hands may have others: what is `Y` on the glass is `X` on a pad of the Xbox kind.

---

## 12. Step 12: tries on the phone, with no hand

The PC is able to press the glass, take pictures and read the log. So the owner is asked only for what a machine does not know: how it feels.

| No. | What | Command |
| --- | --- | --- |
| 1 | Is it there | `adb devices` |
| 2 | How great is the glass | `adb shell wm size` |
| 3 | Press at a place | `adb shell input swipe x y x y 150`. The last number is how long, in milliseconds |
| 4 | Move a finger | `adb shell input swipe x1 y1 x2 y2 900` |
| 5 | A picture | `adb shell screencap -p /data/local/tmp/a.png`, then `adb pull` |
| 6 | The errors | `adb logcat -d -v time Unity:V AndroidRuntime:E *:S` |
| 7 | The sound: how loud, and to where | `adb shell dumpsys audio` |
| 8 | The sound: is it there at all | `adb shell dumpsys media.audio_flinger`, "Signal power history" |
| 9 | A file of the game | `adb shell cat /sdcard/Android/data/<name>/files/<file>` |

**Where a button is on the glass.** The scene is made for 1920 by 1080, goes by the height, and has all buttons from its middle. With `k` as the height of the glass through 1080:

```text
x on the glass = wide / 2 + x of the scene * k
y on the glass = high / 2 - y of the scene * k
```

`VController` stands 20 over the middle. Put that to `y`.

| No. | Rule for a try | Why |
| --- | --- | --- |
| 1 | Do the same presses on the old file first, and then on the new one | Only so is it proved that the fault was there, and that it is gone |
| 2 | Take a picture after each press | A press that did nothing is seen at once |
| 3 | Put back what the try changed | The owner gets his phone as it was |
| 4 | Say what the try does not say | Two fingers at one time, how it feels, and how fast it is were not tried by a machine |

---

## 13. What went wrong on the phone

None of these was seen on the PC. Look for each of them in the next game.

| No. | What was seen | Cause | What was done | Where |
| --- | --- | --- | --- | --- |
| 1 | By code: no button of the title would do a thing | On Android `StreamingAssets` is inside the file of the game. `File.Exists` says no, and the game went on with no rules and no word | The rules are read with a request of Unity. When there are none, an error is told | `germio`, `ShippedFile.cs` |
| 2 | By code: the state of the game had no place to be written | The same folder. Nothing may be written there | On a phone it goes to `persistentDataPath` | `germio`, `Storage.cs` |
| 3 | "There is no sound" | The sound went to a thing on Bluetooth, and the speaker was at 0. The game was right | Read the log of the phone first. Do not change code for a guess | — |
| 4 | By the log: the high notes were lost | Unity plays at 24000 on a phone | 48000 | `AudioManager.asset` |
| 5 | "The buttons are too near the middle" | The glass was 2432 to 1080, and all buttons were put for 1920 | They go to the sides by themselves, out of the way of the hole of the camera. In a pause the player moves them | `ButtonPlaces.cs`, `ButtonDrag.cs` in `tropika` |
| 6 | "Select goes on by two or three levels" | The finger is still on the glass when the next scene opens, and there it is a new touch | An old finger presses nothing till it goes. The cross and the run go on | `germio`, `ButtonWait.cs` |
| 7 | `L2` was not on the glass | A new act was made for the pad, and nobody put a button for it on the phone | One was put there: one tap for on, one for off | `SceneMaker.cs` in `tropika` |

| 8 | The black behind the letters ended before the edge | It was made 2400 wide, and the glass was longer | It goes by the size of the glass | `CoverSize.cs` in `tropika` |
| 9 | By the code: the needle and the pieces may be under the hole of the camera | They were at a fixed distance from the edge | They go in as far as the free part of the glass says | `SignRoom.cs` in `tropika` |
| 10 | By the code: after a call the level went on at once | Nothing made it stand still | It stands still when the player goes away, and waits for start | `tropika` |
| 11 | By the code: the back button did nothing | It comes to the game as `Esc`, and nobody asked for that | In a level it is start, on other screens it goes back, and on the title it goes out | `tropika` |

Number 8 was seen on the phone before it was put right. The new form of 9 to 11 was not seen on a phone when this was written.

Number 6 was proved in this way: select held down for 1.5 seconds in 1-1 went to 7-2 before, and to 1-2 after.

**When a new button is used in the game, ask at once: where is it on the phone, and does a thumb have to hold it?**

What is known for a phone, and was not tried:

1. How many pictures there are in a second.
2. A phone with less memory. The one of the tries has 5.4 GB.
3. A glass that is less wide than 16 to 9. The rule is there with a test, but nobody saw it.
4. `germio.dat`, the rules in a form that no one can read. Its key is still read in the old way, and that does not work on Android.

---

## 14. Step 13: the start page

1. `PartCheck.LookAndClose` plays with no window and takes all pictures: the start of each level, each whole level from the side of its plan, and each move of the cat. They go to `Logs/looks`.
2. The tool of the levels draws the plans again from the maps of now. Plan and picture have the same side, so they are put side by side.
3. The page has: the title, what it has, the moves, the screens, the enemies, the phone, all worlds with three starts and three plans each, how it stands, the buttons, and how to start.
4. Write how it stands as it is. "The title and the start of 1-1 were tried" is better than "it works on a phone".
5. One step of Webio gives back 4 MB of text at most. More is cut **at the front**, with no word. Bring about 25 pictures of 960 by 540 in one step.

---

## 15. Step 14: the store

Not done yet. What is known to be open:

| No. | What | Who |
| --- | --- | --- |
| 1 | A person plays all levels to the door, on a phone | The owner |
| 2 | The face of the cat in the sign | The owner |
| 3 | The Android that the store asks for (11.1, row 4) | The LLM |
| 4 | What is there for the work only goes out: the first form of the levels, the old songs, packages that nobody uses | The LLM, with a yes for each |
| 5 | The key for the store. It is with the owner, and never in a repository or a chat | The owner |
| 6 | How many pictures there are in a second, and how much memory it takes | The LLM, on the phone |

---

## 16. How each change is made

| No. | Step | How |
| --- | --- | --- |
| 1 | Say the cause | From the code or a log. Say which of the two, and if it was seen |
| 2 | Say the plan in a table, and wait | No code before GO |
| 3 | Write the test, and see it fail | `game/tests/UnitTests`, or `Tests~/CoreTests` in `germio` |
| 4 | Write the rule with no Unity in it, then the code that asks it | The rule has the numbers. The code has none |
| 5 | Run both sets of tests | `UnitTests` and `ConventionTests` |
| 6 | Write it in the record of the day | `docs/worklog/<date>.md` |
| 7 | `git add -A`, `sh .githooks/pre-commit`, `sh .githooks/commit-msg <file>` | All three have to be good before the file for Webio is made |
| 8 | Make one file for Webio | The push first, then Unity, then the pictures, then the `.meta` files, then open the editor |
| 9 | Look at the answer | The number of errors, and each picture |
| 10 | Tell the owner | OK or NG first, then what was seen, then what was not |

**Where does a fault go?** When any other game on Germio would have it too, it is put right in `germio`. When it is a wish for this game, it is made in the game. `germio` gets no new act for one game.

### 16.1 The owner plays, and says what is not right

This is how the water was made on 2026-12-28, in one evening, and it was the best way of all days. **Small rounds, with the owner at the game.**

| No. | Step | Rule |
| --- | --- | --- |
| 1 | He says one thing, as he feels it | "It jumps", "it is too loud", "half is enough" |
| 2 | Find the cause in the code or in the log of his play | `game/Logs/play/<date>/track.txt` has each step of the body. Do not guess |
| 3 | Put right that one thing, and what has the same cause | Nothing more. What else was seen is told, and waits |
| 4 | The test first, then the rule, then the record of the day | The number he will want to change stands alone, with a name |
| 5 | One push, with a Yes | He stops the play. **Unity may stay open**: it reads the new code by itself |
| 6 | He plays the same place again | Say to him in one line what to press, and what to look at |
| 7 | He says OK, and what is next | Only then go on |

| No. | What he said | Cause | What was done |
| --- | --- | --- | --- |
| 1 | The water does not feel right, look at the first game | The speed came straight from the buttons | Each press is a stroke, the water holds the body back, and takes it up when nothing is pressed |
| 2 | The sound is much too loud | Each press gave the hit on the water | A soft sound, and one in 0.45 seconds at the most |
| 3 | Too fast under the water, half is enough | The speed was that of the face of the water | Half of it |
| 4 | The motion jumps | Each press began the motion again, and it went to another one and back in between | The way down is shown one time, and the motion goes on for 0.7 seconds after a press |
| 5 | The head goes up too suddenly | One motion went over to the next in 0.1 seconds | 0.5 seconds from lying to standing |

What he likes in it: **when nothing is pressed the cat comes up.** A player who does not know what to do is safe. Keep this in the next game.

A round takes a few minutes, since no scene has to be made again. A phone round takes more. So try with the PC till he says OK, and go to the phone with all of it at one time (11.5).

### 16.2 The steps of a file for Webio

| No. | Step | What to look at |
| --- | --- | --- |
| 1 | Wait till the editor of this project is closed | Never close it by force. Write a line each five seconds, so that the owner sees what it waits for |
| 2 | The push | The parent is the last commit on GitHub |
| 3 | Start Unity with `start ""` and a log file of its own | Take the old log away first |
| 4 | Wait till that Unity has ended | Look for the name of the log in the list of programs |
| 5 | Read the log | Count `error CS` and `Exception:`, and look for the one line that says it is done. With no such line it is `NG` |
| 6 | Bring the pictures | As text, one on each line |
| 7 | Push what Unity made | Only the files that belong to this change |
| 8 | Open the editor at the title | The owner goes on there |

### 16.3 Traps of the way over the PC

| No. | Trap | What comes of it |
| --- | --- | --- |
| 1 | A percent mark in a command | It is taken away on the PC, and the rest does not run. This one cost a round |
| 2 | One `}` too many in a command | The same. Count them first |
| 3 | A command of more than 2000 letters | It is refused. Make two steps of it |
| 4 | `make-mixed` with one push and nothing after it | It is refused. Put a short look at the log of Git after it |
| 5 | A scene file from the copy of the assistant | It is older than the one on the PC, and writes over it |
| 6 | Unity with no window has no keys | `InputMapper` writes an error in each frame till the check gives its own buttons. It is no fault of the game |
| 7 | More than 15 steps in one file | It is refused |
| 8 | A step that ends with a number other than 0 | All steps after it are left out. Use this: a build with a fault never goes to the phone |
| 9 | Unity is open while another Unity is to work on the same game | The second one ends at once. So wait at the first step |

---

## 17. What to do in another way next time

| No. | What | Why |
| --- | --- | --- |
| 1 | Read the papers of the family before a tool is begun | A tool for levels was begun while `briko` had the design for it |
| 2 | Settle the parts before the first level | 24 levels were made two times |
| 3 | Put the first level on a phone | All of section 13 would have come out on the first day |
| 4 | Let the owner play one world before the others are made | A fault of one level was in all 24 |
| 5 | Put the enemies near the way from the start | The first ones were not seen at all |
| 6 | Take pictures of all levels often | "1-1 parts" was on each of them, and no test says so |
| 7 | Keep the words of the work out of all that is seen | The same |
| 8 | Do not show a level that the player has not come to | The title and the first plans of the screens did |
| 9 | Ask before something great is made out of a small wish | Two times the answer was "that is too much" |

---

## 18. A list to go through for a new game

| No. | Ask | Section |
| --- | --- | --- |
| 1 | Are the look and the places settled? | `game_startup.md`, 2 and 4 |
| 2 | Are the parts of a level fixed, with a size for each? | 4 |
| 3 | Does one level run in Unity, and did the owner play it? | 5 |
| 4 | Does that level run **on a phone**, with sound and all buttons? | 11, 12, 13 |
| 5 | Has each level a thought of its own, in one line? | 6 |
| 6 | Is each trick needed, and is there always a way on? | 6 |
| 7 | Are the enemies near the way? | 7 |
| 8 | Is the level the same in all modes? | 8 |
| 9 | Are all words read on the lightest and the darkest ground? | 9 |
| 10 | Is no word of the work seen in the game? | 9.2 |
| 11 | Has each scene its song, and is the sound at 48000 on the phone? | 10 |
| 12 | Is the name for the phone settled for ever? | 11.1 |
| 13 | Does a long press do only one thing? | 13 |
| 14 | Does what was done stay after the game is closed? | 9.4, 12 |
| 15 | Did a person play it to the end, on a phone? | 15 |

---

## 19. Where to read more

| No. | Paper | Repository |
| --- | --- | --- |
| 1 | `docs/game_startup.md` | `germio` |
| 2 | `docs/level_parts.md` | `briko` |
| 3 | `docs/part_trial/README.md`, `docs/floats_and_modes.md`, `docs/enemies.md` | `tropika` |
| 4 | `docs/level_making.md`, sections 9 to 11 | `tropika` |
| 5 | `docs/worklog/2026-12-27.md` and `2026-12-28.md` | `tropika` |
| 6 | `docs/how_to_build_android.md` | `quyno` |
| 7 | `docs/webio_bridge.md` | `opinio` |
