# How to Start a New Game on Germio

> Written on 2026-12-26, for a chat or a person who begins a new 3D game for phones with an LLM, from zero. It has the steps in order, the numbers to put a new game beside, and what went wrong before, with the cause.
>
> Two games came before this page: `sn2` (one level, 2026-12-25) and `tropika` (24 levels, 2026-12-24 to 2026-12-26). In this page "seen" is what Unity or the owner showed, "by code" is what a tool worked out with no Unity, and "not tried" is what no one has done. Do not take one for the other.

---

## 1. What is settled

| No. | Point | What it says |
| --- | --- | --- |
| 1 | From zero | Models, bones, motions, pictures, levels and game code are made new for each game |
| 2 | What is used as it is | The packages and tools of the family (section 6), and the shared frame of a repository: hooks, word lists, convention tests |
| 3 | What is only read | The games before: `stemic`, `sn2`, `tropika`. Take the numbers and the faults from them, and no file |
| 4 | `stemic` is right | When a body does not move as it has to, put all its values beside those of `stemic` first |
| 5 | One Germio | No game has a Germio of its own. A game changes the values of its objects and its own code. A change of `germio` is for a bug, or for a part that any game can use as it is, and needs the word of the owner. No word of one game goes in (the word of the owner, 2026-12-31) |
| 6 | **The look comes first** | N64 and PS1, with the grid of STUDIO MeowToon. Section 2 is read before any model, bone, motion or picture is begun. Too pretty is a fault |
| 7 | **The levels** | They go the way of `Tomb Raider` 1, 2 and 3, and not of `Super Mario 64`, because the tricks of blocks come to life there (section 3) |
| 8 | **Real places** | Papers and pictures of ruins and towns are collected before the levels are planned (section 4) |
| 9 | The owner | He says if it is good, if he likes it, and what comes next. The LLM makes it, and proves that it works |

---

## 2. The look: N64 and PS1. Read this before any model, bone or motion

**All that is made for the game has the feel of the Nintendo 64 and the first PlayStation.** It is not a style that is put on at the end. It says how many triangles a model has, how it is cut, how its bones hold it, how it moves, how its picture is made, and how it is lighted. A model that was begun with no thought of it has to be thrown away.

"Too pretty is a trouble" is the word of the owner. He turned down each of the first samples that looked like a game of today.

### 2.1 What it is made of

| No. | Part | The rule | Who says so |
| --- | --- | --- | --- |
| 1 | Form | Few triangles, and great simple faces. The outline is seen, with its corners. "Very few triangles is what sells it" | Owner |
| 2 | Color | A level gets its colors from the grid of `latiso` (2.3) | Owner |
| 3 | Picture | Small. Each point of it is seen. No soft edge | Owner |
| 4 | Light | One tone for one face, and the light is written in the points of the model. A light goes on and off, with nothing between | Owner |
| 5 | Move | Few poses, with nothing between them, for plants, cloths and fires. One beat for all | Owner |
| 6 | Far away | One color of mist, so that what is far goes away in it | Seen in two games |
| 7 | Screen | Flat pictures of a few faces with one color each, and no dark line round them | Owner |

### 2.2 The numbers for a model

| No. | Thing | Old games | Our games |
| --- | --- | --- | --- |
| 1 | The one that is played | `Tomb Raider` 546, `Super Mario 64` 752 or 838 | 198 and 736. A figure of the owner that he liked has 158 |
| 2 | An enemy, great and small | 244 to 631, and 58 to 144 | 736 (`sn2`) |
| 3 | A statue, a boat, a round rock | 112 to 156, 76, 64 | |
| 4 | A tree | 52 | 198 for a tree of the south: 5 sticks and 7 leaves |
| 5 | A column, a chest, a plant, a chair | 50, 36, 32, 22 | A leaf 14, a flower 14, a shell 24, a round stick 20 |
| 6 | A bridge, a door, a fence, a small round plant | 12 | A block 12 |
| 7 | A key, a thing to take | 56 to 130 | 8 for the simplest piece |
| 8 | One level | `Tomb Raider` 11,448 to 25,864, `Super Mario 64` 608 to 962 | 5,228 to 15,460 |
| 9 | The greatest picture of a model | 32 by 32 to 112 by 112 | A block has 128 by 128 |

All numbers of rows 1 to 8 are triangles. Where they are from is in `benchmark.md` of `petro`.

| No. | How a model is cut | Rule |
| --- | --- | --- |
| 1 | A round thing | 6 sides. 8 when it is great |
| 2 | A face | Has its own tone. The tone does not go over bit by bit to the next face |
| 3 | A body | Put together from simple forms: a head, a body, sticks for arms and legs. In the old games a body is hard pieces, one put to the other, and no skin goes over a joint |
| 4 | A joint | A point of the body goes with one bone. With two bones on a point, look first if the joint gets soft |
| 5 | A leaf, a cloth | One face, seen from its two sides, with the light of its front |
| 6 | A small mark | In the picture, not in the form |
| 7 | A plant with flowers | The place and the turn of each flower count for more than its form |
| 8 | The face of a character | A picture that is changed. The owner draws it |

### 2.3 The grid: the taste of STUDIO MeowToon

**The look of a grid, two colors in checks with the corners a little out of place, is the taste of STUDIO MeowToon.** It is what makes our games not look like others. All blocks, walls, plants and cloths have it. A character may have flat colors: the figure of 158 triangles that the owner liked has five. The tool for it is `latiso`, made by the owner.

| No. | Point | Rule | How it came |
| --- | --- | --- | --- |
| 1 | Size of a check | 8 checks for 1 `m`, so 0.125 `m`. On great faces of walls and floors 4 for 1 `m`, so 0.25 `m`. The same size on all things of one place | Read from the blocks of `stemic`, and from the worlds that the owner made |
| 2 | Two colors | Next to each other in the ring of colors: `Green` and `Lime`, `Amber` and `Orange`. The difference is small | Owner, in the form of `latiso` |
| 3 | A second grid on it | 4 checks for 1 `m`, with .25 to .45 of its color, in a third color. It takes away the feeling of a board for a game | Used |
| 4 | Corners out of place | .12 of a check. The owner saw .12, .22 and .32 side by side, and took .12. With 0 it is "far too much in order" | Owner |
| 5 | No two blocks the same | One picture holds 4 by 4 blocks, all different. A face takes its part of the picture from its place in the level, so lines go on over the edge of a block | Owner pointed it out |
| 6 | A leaf | The checks lean out from its middle line, like the lines of a leaf | Used, and liked |
| 7 | A shell | The checks go out from one point | Used, and liked |
| 8 | A block that is used | Has a line of 3 points round it: light at the top and the left, dark at the foot and the right. So single blocks are seen, and the player is able to count them | Used |
| 9 | A great face of a wall or a floor | Has no line for each block. The small grid is made weak, and a grid of great checks with two tones is put over it | Used |
| 10 | Rock of nature | Long lines down, dark and light, that go a little to the side each quarter of a meter | Used |

**What the look says about play.** The player reads the block before he reads any word:

| No. | Look | What it says |
| --- | --- | --- |
| 1 | Grid with a line round each block | A hand holds on it |
| 2 | Polished: blue, with white bands from corner to corner | No hand holds on it |
| 3 | A mark on the block: a point that says which way, a hand, a crack | It is pushed, taken up, breaks |
| 4 | Gold | It moves by itself |
| 5 | The ground of the world that hangs over the edge of the top in points | A floor, and an edge to get onto |

A new game may choose other looks for the rows. **Choose them before the first level, and use each for one thing only.**

### 2.4 To make a picture with `latiso`

```sh
dotnet run --project Latiso.CLI -- blocks.json out
```

```json
[
  { "name": "stone", "width": 256, "height": 256, "seed": 101, "tile": true,
    "range_value": 0.03, "adjust_saturation": -0.66, "adjust_value": -0.22,
    "layers": [
      { "pieces_x": 4, "pieces_y": 8, "primary": "Azure", "secondary": "Purple", "swing": 4 },
      { "pieces_x": 4, "pieces_y": 4, "primary": "Orange", "secondary": "Azure", "alpha": 0.3, "swing": 8 } ] }
]
```

| No. | Name | What it is |
| --- | --- | --- |
| 1 | `seed` | The same number gives the same picture each time |
| 2 | `tile` | The edges go together. The number of checks has to be even |
| 3 | `range_value` | How far the light of a check goes up and down by chance: 0.02 to 0.05 |
| 4 | `adjust_saturation`, `adjust_value` | How strong and how light the colors are. Stone and old things: -0.4 to -0.7 of the first. Plants: near 0 |
| 5 | `pieces_x`, `pieces_y` | How many checks. More one way than the other gives bricks (4 and 8), boards (8 and 2) or the lines of a leaf (2 and 10) |
| 6 | `primary`, `secondary` | The two colors, by name |
| 7 | `alpha` | How much of an upper grid is seen |
| 8 | `swing` | How far a corner goes, in points of the picture |

Colors that went well in one world, to put beside a new one. No new game takes them as they are: its worlds need colors of their own, and **the main color of one world is not that of another.**

| No. | Thing | Two colors, and the third |
| --- | --- | --- |
| 1 | Grass, and what grows on wet stone | `Green` and `Lime`. `Green` and `Turquoise`, with `Lime` |
| 2 | Soil, sand | `Amber` and `Orange`, with `Rose`. `Amber` and `Yellow`, with `Orange` |
| 3 | Brick, old stone in the dark | `Orange` and `Amber`, with `Amber`. The same, with `Purple`, and dark |
| 4 | Stone of a castle, white stone | `Azure` and `Purple`, with `Orange`, weak colors. `Blue` and `Amber`, with `White`, very weak colors |
| 5 | Snow, ice | `Azure` and `White`, with `White`. `Azure` and `Turquoise`, with `White` |
| 6 | What a fire has left, hot black rock | `Red` and `Purple`. `Purple` and `Rose`, with `Red`, dark |

### 2.5 In Unity

| No. | What | Value |
| --- | --- | --- |
| 1 | Picture | `filterMode` `Point`, `wrapMode` `Repeat`, `textureCompression` `Uncompressed`, `mipmapEnabled` on. A rule of the editor sets it for a folder, and no hand |
| 2 | Edge of a picture on a face | The face takes its part a little way in from the edge. At the very edge a point took the color of the other side |
| 3 | Material | One shader of the game for all: picture, times the light of the points, times the sun. No second picture for bumps |
| 4 | Sun | One, with hard shadows |
| 5 | A thing near the camera | From 0.9 `m` on it is left out point by point in a square of 4 by 4, with points of 2 by 2 on the screen. Not half clear |
| 6 | Water, by `sn2` | Its picture goes over it in squares of 12.5 `cm`, 10 steps in a second. White marks of 25 by 12.5 `cm` on 1 of 100 of it. Under it all goes over to one blue, from 2 to 13 `m`. 32 steps for red, green and blue |
| 7 | Never | Bumps, metal, glass, soft shadows |
| 8 | Edges of the screen picture | Not made soft by a filter. Not settled for the phone |

### 2.6 How things move

| No. | What | Rule |
| --- | --- | --- |
| 1 | Plants, cloths, flags | Bones. One motion of 2 seconds with 20 poses, 10 poses in a second, nothing between them. All go to one beat |
| 2 | A tree | 3 bones in its body and one for each leaf |
| 3 | A cloth | 2 to 4 bones in a chain. On a wall it goes out, and never in |
| 4 | Fire | A solid form with 2 bones that goes bright and back |
| 5 | The light of a fire, a piece to take | Two states, 0.8 second each for a piece. A piece turns its colors a little and gets darker. White was too much |
| 6 | The character | Clear poses that are read from behind. In the two games its motions go from pose to pose with no steps, and the owner said nothing against it. If it is to go in steps too: ask him with a sample in Unity |

### 2.7 What was turned down

Do not make these again. Each one cost a round with the owner.

| No. | What | His word, or the cause |
| --- | --- | --- |
| 1 | Water with a white edge at the land, small lights, a picture of the sky in it and rays of light | Too pretty |
| 2 | Grass where each leaf bends by itself, many small waves of the wind | It is a game of today |
| 3 | A shader that moves the points of a plant | It pulled the cat out of its form. Bones, as the final answer |
| 4 | A fire on a flat card with small pictures | Not natural. A solid form |
| 5 | Light that goes slowly from one state to the next | On and off |
| 6 | Small pictures on the screen with a strong dark line | It is the look of the Super Nintendo |
| 7 | The grid cut into triangles and fans | He tried it before, and it did not go well |
| 8 | Straight checks, and one picture for each block | Too much in order |
| 9 | A figure with many small parts | It does not go with the world |
| 10 | An island with many small sweet things | The wrong way: see section 3 |
| 11 | A web page as a sample of a move | No help. Show it in Unity |

### 2.8 The board: the first thing that is made

Before the plan of the levels, and before any body, make one picture with these on it, side by side at one size, and ask the owner. This step is put forward by the assistant. It was not done in the games before, and rows 1 to 8 of 2.7 are what it would have shown.

1. Each sort of block, in the look that says what it does.
2. A wall, a floor and a roof of one room, 5 by 5 `m`, with one fire in it.
3. One thing with a character of its own from a real place (section 4), one plant, one cloth.
4. A plain figure of 0.8 `m` for the size.
5. The colors of all worlds, one beside the other.

Then ask of each thing: is it seen at 10 `m` what it is? Is it seen what the player is able to do with it? Does it need all its triangles? Would it be taken for a game of 1996 to 1998?

---

## 3. The levels: Tomb Raider 1, 2 and 3, and not Super Mario 64

**The point to look at for the levels is `Tomb Raider` 1, 2 and 3. It is not `Super Mario 64`.** The owner has said so for `tropika`, and for each game after it. The cause: **our play is in the blocks, and that sort of level is where blocks come to life.** One block is one step, one leap, one thing to push. In an open field with hills a block is only a box that stands there.

It is a point to look at. No room, no trick in its form, no name and no figure is taken over.

### 3.1 The two ways, side by side

| No. | Point | `Super Mario 64` | `Tomb Raider` 1, 2 and 3 | Our games |
| --- | --- | --- | --- | --- |
| 1 | The place | An open field round a hill, seen as a whole | Rooms, halls and ways that go one into the other, with some open places | As in `Tomb Raider` |
| 2 | What it stands on | Free slopes | A grid of squares. The height goes by quarters of a square | Blocks of 1 `m`, thin walls of 0.25 `m` |
| 3 | What the player does | Runs, and tries what is fun | Stops, looks, measures, and then does it | Stops and looks. One thing to think about in each level |
| 4 | The leap | Free, with much room to put it right in the air | Goes by the squares | See 3.3 |
| 5 | The goal | One of many stars. Then the level begins again | A way through, with keys, levers and doors | Three pieces, a door, and tricks on the way |
| 6 | The feeling | Bright, many small friends | Alone in an old place that no one was in for a long time | Old places, and a bright south. The light stays bright: the owner needs that |
| 7 | Triangles of a level | 608 to 962 | 11,448 to 25,864 | 5,228 to 15,460 |

### 3.2 What each of the three gives

| No. | Game | What to look at | What our games take from it |
| --- | --- | --- | --- |
| 1 | The first (1996) | Old halls under the earth. One hall in the middle, and rooms round it, each with its own thing to think about. Water that is let up so that a high place is reached. Blocks that are pushed and pulled to make a step | The bones of a level: a hall, rooms, one trick for each room, and a way that opens at the end |
| 2 | The second (1997) | True places: the Great Wall, `Venice`, a ship on the floor of the sea, the snow of `Tibet`. The sky comes in, and the way goes from outside to inside and back | Each world has a real place under it (section 4). A level goes in and out |
| 3 | The third (1998) | A forest with an old temple, a desert, a great town by night, ice. The ground is cut into triangles, so earth and rock are not only steps. The light has colors | Rock and earth that are not blocks, beside blocks that are. A color of light for each place |

### 3.3 The measure: what makes it work

In those games the body and the grid were made together. The one that is played is three quarters of a square high, gets hold of an edge one and a half squares up, and a leap from a run with a hand at the end goes over about 3 to 4 squares. The player counts squares, and knows.

| No. | What | Those games, in squares | Our body, in blocks of 1 `m` |
| --- | --- | --- | --- |
| 1 | How high the body is | 0.75 | 0.80 |
| 2 | An edge that is got hold of | 1.5 up | A wall of any height is climbed, when a hand holds on it |
| 3 | A leap from a stand or a walk | About 2 | 1.3 to 2.9 |
| 4 | A leap from a run | About 3, and with a hand at the end up to 4 | 2.9 to 4.4 with a short press, up to 5.9 with a long one |
| 5 | **Is the same leap always the same** | **Yes** | **No** |

**Row 5 is the greatest gap between our games and this sort of level.** The speed of our run goes up and down between 3.1 and 4.9 `m` in a second, so the player is not able to count blocks. What follows from it today:

1. A gap that has to be leapt over is 1 or 2 `m`, and the place to land is 2 `m` deep.
2. The thing to think about is in the blocks and the order, and not in the length of a leap.
3. To make the run even is a change of `germio`. It is the word of the owner, and it is not asked for here. He has said that the leap and the speed stay.

### 3.4 The tricks with blocks

These were made and work in Unity. They are the words of our levels. A new game takes some, leaves some, and finds new ones.

| No. | Trick | What the player has to see |
| --- | --- | --- |
| 1 | Push a block to a wall, and use it as a step | One step is missing |
| 2 | Pull a block out of a wall | There is one more stone, and it is in the wall |
| 3 | Push stones onto plates | How many plates, how many stones |
| 4 | A stone on ice goes on till it hits something | Which way first |
| 5 | Carry blocks, and put one on the other | Two make a height that one does not |
| 6 | Water comes up, and blocks come up with it | What is a floor later |
| 7 | Blocks that move by themselves | In what order to ride |
| 8 | A floor that falls behind the foot | A way with no way back |
| 9 | Dig in sand | What is under it |
| 10 | Carry fire to ice | Which ice first |
| 11 | Water on hot rock makes a floor | Where to send it |
| 12 | A lever makes a bridge longer, one piece for each room | Four rooms round one hall |
| 13 | Floors that are there by day, and others by night | Two ways in one place |
| 14 | A room that moves, and joins two ways | The room is the lift |
| 15 | The way out is locked for a cat with its hands full | Make the way back before the key is taken |

**Put them together.** The best of them is not one trick but two: push, then climb, then see from up there where the next one goes. In `tropika` 11 of 24 levels have no trick at all, and those are the ones that feel empty. This is what the assistant sees, and not the word of the owner.

### 3.5 How a level is drawn

1. **One line for the level:** what the player has to see. If it cannot be said in one line, it is two levels.
2. **The goal is seen early**, and it is not reached: a door high on a wall, a key behind bars, a light on the other side of the water.
3. **A hall and its rooms.** One place that the player comes back to. Each room gives one thing, and changes the hall: a bridge gets longer, water comes up, a gate opens.
4. **Back to a known place from another side.** A window high up shows the hall from before.
5. **In and out.** A dark room after an open place, and an open place after a dark way. The numbers of before: outside the eye goes 24 `m` far, inside 4 `m`.
6. **Up and down more than along.** Lay floors over each other. Let the player see the floor he came from.
7. **Look, then do.** At each trick there is a place to stand with no danger, from which all of it is seen.
8. **A fall costs a way, and not the game**, till the last part of a level.
9. **No sign and no words.** Light, a block of another color, and the edge of a floor show the way.
10. **A level of twice the size has twice as many rooms and tricks, and not twice as much grass.**

| No. | Part | Size that felt right |
| --- | --- | --- |
| 1 | Room | 4 to 7 `m` wide, 3 to 6 `m` high |
| 2 | Way between rooms | 1 to 4 `m` wide, 2 `m` high |
| 3 | Great hall | 7 `m` wide and up to 37 `m` long, 6 `m` high, with a floor 5 `m` down |
| 4 | Open place | 24 to 30 `m` to a side. Greater was not tried |
| 5 | Outer wall of an open place | Rock of nature, 5 to 10 `m` high, that no hand holds. No wall that is not seen |

### 3.6 What not to do

| No. | Do not | Do |
| --- | --- | --- |
| 1 | An island with small sweet things here and there | An old place with a plan: a gate, a yard, a hall, a way under it |
| 2 | Blocks in the air with no cause | Blocks that are a part of a wall, a stair, a bridge that broke |
| 3 | Hills to run up and down | Steps, walls, floors one over the other |
| 4 | Things to take, all over the field | Three pieces, each at the end of something that was thought out |
| 5 | A wide place to make it great | One more floor, one more room |
| 6 | One room with a broken roof, 24 times | Places that are not the same: outside, inside, both |

---

## 4. Real places: ruins and towns

**Each world has a real place under it: a ruin, a temple, an old town.** It gives the world its plan, its forms, its colors and its small things. A world that is only "sand" or "ice" looks like every other one. Collect papers and pictures of the place **before** the plan of the levels and before any model.

### 4.1 What to collect

| No. | What | Why | How many, put forward by the assistant |
| --- | --- | --- | --- |
| 1 | Pictures from far away | The outline: what is this place known by | 3 |
| 2 | Pictures from the inside, at the height of the eye | Rooms, light, how high a door is | 5 |
| 3 | Pictures of one thing from near | Forms for models | 1 or more for each thing that is made |
| 4 | A plan from over it, and a cut from the side | Which room is beside which, and what is under it | 1 of each. **This is what gives the level** |
| 5 | What stone, wood and color it is made of | The two colors of the grid | |
| 6 | What the place was for, and what stood in it | So that nothing is put where it makes no sense | One page of text |
| 7 | What lives and lies there today | Roots, sand, cats, washing, boats | |

### 4.2 How

1. Write the names of 3 places for a world, and show the owner pictures of each. He is not able to say yes to a name. **He says which place.**
2. Look on `Wikimedia Commons` first, since its files say who made them and what is allowed. Other pages: read them, and keep the link only.
3. **Look at each picture with your own eyes, and write what is seen on it.** A picture that the LLM has not looked at is of no use: the owner said so.
4. Keep them in the repository of the game, in `docs/reference/<world>/`, small (1280 points wide), with one table for the folder.

   `file | place | who made it | license | link | what is seen | what it becomes`

5. When the shell of the LLM gets no page of the web, the PC gets it by Webio with `curl`. A command has no `%` in it, and a push takes 50 `MB`.

   `https://commons.wikimedia.org/w/api.php?action=query&format=json&generator=search&gsrnamespace=6&gsrsearch=<words with +>&gsrlimit=15&prop=imageinfo&iiprop=url|size|extmetadata&iiurlwidth=1280`

6. A picture is something to look at. It does not go into the game, not on a model and not as a grid. The forms are made new, from numbers, with our triangles and our grid.

| No. | Take care | What to do |
| --- | --- | --- |
| 1 | The license of a file | Each file on `Commons` has its own. Write down the maker and the license with it, also when the game does not show it |
| 2 | A building or a work of art of our time | It may belong to someone, and the law is not the same in each country. Take old places |
| 3 | A place that people pray in today | Take the form of the building. Do not make a god, a place of the dead or a sign of what they believe into a thing that is pushed or broken. Ask the owner |
| 4 | Two places in one world | Do not put things of one people into the house of another |
| 5 | Level of another game at the same place | Do not look at it for forms |

### 4.3 From a place to a level

```mermaid
flowchart TD
    A["Pictures and the plan of the place"] --> B["Its outline<br/>what is it known by from 50 m"]
    B --> C["Its plan<br/>gate, yard, hall, rooms, what is under it"]
    C --> D["Cut into blocks of 1 m and thin walls"]
    D --> E["The trick that this place gives<br/>its water, its bridge, its gate"]
    A --> F["Things with a character<br/>one great one, some of middle size"]
    A --> G["Things that give life<br/>small, many"]
    E --> H["The level"]
    F --> H
    G --> H
    classDef find fill:#FFE0C2,stroke:#F7893B,color:#343A4A
    classDef make fill:#EEF0F4,stroke:#343A4A,color:#343A4A
    class A find
    class B,C,D,E,F,G,H make
```

A level is made of two sorts of form: plain ones (the block, the board, the stick), which are the same in all worlds, and forms with a character. **What makes one world different from another is what is not a block.**

| No. | Sort | What it does | How many in a level | Triangles | Rule |
| --- | --- | --- | --- | --- | --- |
| 1 | The one great thing | It says where we are. Seen from the start, and from many places | 1 | Up to 600 | Made of blocks and a few great forms. It is climbed, or the way goes through it |
| 2 | Things with a character | A gate, a statue, a column, a boat, a well | 3 to 5 sorts | 50 to 160 | **Give each a use in play if it has one**: a statue that is pushed, a boat that floats, a well that goes down |
| 3 | Things that give life | Pots, cloths, baskets, plants, fires, birds | 6 to 10 sorts, 20 to 60 in all | 12 to 50 | Each has a cause: a fire where people went, pots at a wall, cloths over a street. Never before a door, a climb or a piece |

The numbers of this table are put forward by the assistant, from the old games and from `tropika`. The owner has not said yes to them.

Some places, to show how it is read. Look each of them up before it is used:

| No. | Sort of place | Its plan | Things with a character | Things that give life | What trick it asks for |
| --- | --- | --- | --- | --- | --- |
| 1 | A temple that the forest has taken | Walls one in the other, a tower in the middle, water round it | A gate with a tower, a rail in the form of a snake, a wall with roots over it | Roots, green on wet stone, fallen stones, birds | Blocks that fell are the stairs. Roots are climbed |
| 2 | A temple by a river in a desert | Gate, yard, hall of columns, small dark room: each is lower and darker | A tall pointed stone, a row of stone animals, columns like plants | Sand in the rooms, pots, boats, oil lights | Dig out a door. Stones on plates |
| 3 | A town in the water | Narrow ways, bridges, yards, steps into the water | A bridge with an arch, a boat, a post with colored bands, a well | Cloths over the way, windows with light, baskets | Water goes up and down. Boats are floors |
| 4 | A castle on a hill with a town | Walls, gates one after the other, a way that goes round and up | A tower with a pointed roof, a bridge that is let down, a great wheel | Flags, boxes, carts, cats | Go in by the roof. Four rooms and one bridge |
| 5 | A town cut in the rock | Rooms under rooms, holes for air, round stone doors | A front cut in the rock, a round stone door, steps in a hole | Cloths on the floor, pots, birds | A round stone rolls before a way. Floors over floors |

What to ask at the end: with all blocks in one color and no name on it, is it clear which place this is? If not, the great thing or the plan is not right yet.

---

## 5. The whole way

```mermaid
flowchart TD
    P["0. Look and places<br/>the board of the look, pictures of real ruins and towns"] --> Q{"Owner: this look?<br/>these places?"}
    Q -->|no| P
    Q -->|yes| A["1. Plan<br/>worlds, acts, numbers to reach"]
    A --> B{"Owner: GO?"}
    B -->|no| A
    B -->|yes| C["2. Frame<br/>repository, hooks, tests, Unity project"]
    C --> D["3. A grey level<br/>one floor, one wall, one block, a door"]
    D --> E["4. The body<br/>a box that walks, leaps and climbs"]
    E --> F{"Owner plays:<br/>does it feel right?"}
    F -->|no| E
    F -->|yes| G["5. The acts of the plan<br/>one after the other, each with a step of the test bed"]
    G --> H["6. The character<br/>body, bones, motions"]
    H --> I{"Owner looks"}
    I -->|no| H
    I -->|yes| J["7. One world<br/>three levels, with all checks"]
    J --> K{"Owner plays<br/>to the door"}
    K -->|no| J
    K -->|yes| L["8. The other worlds"]
    L --> M["9. Round the levels<br/>keep the state, difficulty, music, screens"]
    M --> N["10. The phone and the store"]
    classDef owner fill:#FBD0D5,stroke:#DD4656,color:#343A4A
    classDef work fill:#EEF0F4,stroke:#343A4A,color:#343A4A
    class Q,B,F,I,K owner
    class P,A,C,D,E,G,H,J,L,M,N work
```

Three things in this order are not as they were done before, and each of them cost much:

1. **The look and the places come before the plan.** Before, the models were begun first, and most of them were turned down.
2. **Play one world to the door before the others are made.** In `tropika` all 24 levels were made first, and each fault was then in all 24.
3. **Try one small build on a phone at step 4**, and not at step 10. No game of the family was on a phone till now.

---

## 6. What the family gives

| No. | Repository | What it gives to a game | State |
| --- | --- | --- | --- |
| 1 | `germio` | The rules file `germio.json`, the change of scenes, the state that is kept, and the base of the body, the camera, the buttons, the sounds and the texts | Used in all games |
| 2 | `briko` | A level from a scene to JSON and back. It knows floors, blocks and marks of places, in steps of 0.25 `m` and four turns | Works in tests. Not used in `sn2` and `tropika`: free plants, thin walls and blocks that change were not in it |
| 3 | `modio` | The test bed (section 16), and an NPC that goes to its goal by itself | The test bed is seen in `sn2`. The NPC gets to the goal in `stemic`, 8 times of 10 in `Level_1` |
| 4 | `animo` | What an NPC wants, from JSON | Works in tests. No game has it at work till now |
| 5 | `latiso` | The pictures of the blocks: a grid of two colors with moved corners | Used |
| 6 | `quyno`, `signo` | Music and sounds made in play | Not joined to a game till now. The older games play sound files |
| 7 | `opinio` (Webio) | The bridge from the chat to the PC: a push, a command, and the tools of Unity and Blender | Used each day |
| 8 | `petro` | Papers and trials on models with few triangles, made from pictures only | Read its papers. Its models are not used here |

What no package gives today, so each game writes it: **the climb, the push and the pull, to take things up, to swim, ladders, blocks that move or change, pieces, keys, the door, and a camera that stays in a room.** The climb is a design only (`climb_draft.md`).

---

## 7. The rules of the work

These are words of the owner. A break of one of them has stopped the work each time.

| No. | Rule |
| --- | --- |
| 1 | No code before his GO. A GO is for what was named, and for nothing more |
| 2 | Tests first. A test that builds and fails comes before the code |
| 3 | One question at a time, and never in the same answer as a file for Webio |
| 4 | One file for Webio in one answer. A push needs his Yes |
| 5 | The answer begins with OK or NG. Tables have numbers |
| 6 | Say what is a fact and what is a guess. Do not give marks to your own design |
| 7 | Find the cause. Do not take away only what is seen |
| 8 | What he points out one time is looked for in all levels and in all things of the same sort, and gets a check |
| 9 | Put on record each step and each decision, with who made it and why, in `docs/worklog/<date>.md`. All that was made is kept |
| 10 | Unity is right about `.meta` files. No one and no tool writes one by hand |
| 11 | No body and no engine made by hand in the tests to take the place of Unity. What Unity does is seen in Unity |
| 12 | No figure, mark or level of another maker |
| 13 | He draws the faces. The LLM does not |
| 14 | When he is away from his PC, only work with no Unity is put before him |
| 15 | Nothing is put on his PC, and no file of his is written over, before he said yes to it with the folder |

---

## 8. Step 1: the plan

Do not begin with levels, and do not begin before the look and the places are there (sections 2 and 4). Get an answer to each row, one at a time, and write it in `docs/`. Rows 10 to 19 were not in the plan of `tropika`, and were found missing after 24 levels were made.

| No. | What the plan has to say | What helps |
| --- | --- | --- |
| 1 | What the player does again and again, in one line | "See how to get to the door, and do it" |
| 2 | What it is like, and what it is not like | The levels: `Tomb Raider` 1, 2 and 3, and not `Super Mario 64` (section 3). No form is taken from them |
| 3 | The real place under each world | A ruin or an old town, with its pictures and its plan (section 4) |
| 4 | How many worlds and levels, and how great a level is | `tropika`: 8 worlds, 3 levels each, 24 to 30 `m` to a side |
| 5 | How long a level takes | See section 9.3. The numbers of before are too small |
| 6 | The acts of the body, all of them, as one list | Each act costs code, motions, a hint, a step of the test bed and a button |
| 7 | The one thing that only one world has | A table with a row for each world. An empty row is a hole |
| 8 | How a level ends | Three pieces open the door, in the two games of before |
| 9 | What is not climbed, and how it is seen | One look for all of it: polished blocks |
| 10 | How the player learns each button | A place for the first time of each act |
| 11 | What a fall costs | The start of the level, or the last safe place |
| 12 | How the game goes on after it was closed | `germio` is able to keep the state. The game has to say when |
| 13 | What easy, normal and hard do | If nothing, leave them out |
| 14 | The music: how many songs, and from where | |
| 15 | Enemies and other people: yes or no | |
| 16 | The buttons on the screen of a phone | All acts have to go with two thumbs |
| 17 | The order of difficulty over all levels | A line that goes up, with rests |
| 18 | What is for the work only, and goes out before the sale | A key that goes to the next level, the number of frames |
| 19 | The numbers to reach, with who measures them and how | Section 9 |

**Rules for the levels that the owner took:**

1. The same three ways (front, down, up) are not used in two worlds.
2. Two worlds, one after the other, do not end in the same way.
3. Each level has one thing that only its world has.
4. Height counts for more than how wide a level is.
5. The door is seen from the start, or soon after it.
6. An inside may be greater than the house it is in.
7. Levels are made only of things that the LLM is able to make. A storm of snow, a train on a bent road and a room with its floor over the head were taken out for this.
8. What is not a block makes one world different from another. The block is the same in all.

---

## 9. The numbers to put a new game beside

All of these are from the games of before. They are a guide and no limit. "To reach" is the aim that was used.

### 9.1 The body

By these, a level that is right for one body is right for the next. They are the rules of the test bed (`modio`, `docs/testbed_spec.md`, section 2).

| No. | What | Number | How it is known |
| --- | --- | --- | --- |
| 1 | The round form that runs against things | 0.80 `m` high, 0.15 `m` from its middle to its side | Seen |
| 2 | Where the hand takes hold | 0.40 `m` over the feet, 0.29 `m` before the middle | Seen |
| 3 | Walk | Limit 1.5 `m` in a second. Up to 3.1 was measured | Seen |
| 4 | Run | Limit 3.25. It goes from 3.1 to 4.9 all the time, with the same button down | Seen in the logs of a play |
| 5 | Leap, straight up | 1.77 `m`, 1.2 seconds in the air | Seen |
| 6 | Leap at a run, short press | 2.9 to 4.4 `m` far | Seen in the logs |
| 7 | Leap at a run, long press | Up to 5.9 `m` | By code |
| 8 | Leap at a walk, short and long press | 1.3 to 2.9, and 1.7 to 3.8 `m` | By code |
| 9 | Climb | Up 1.0, to the side 0.8 `m` in a second | Seen |
| 10 | Push | 1 `m` in 1 second | Seen |
| 11 | Water | 1.0 on the top, 1.5 `m` in a second under it | Seen |
| 12 | Frame | 0.02 second for a step of the engine. `Env.FPS` is 120 | Read |

**The leap and the speed are not changed for a level.** The level is changed.

### 9.2 What a gap does

| No. | The far side is | The cat gets over up to | A gap that has to stop it |
| --- | --- | --- | --- |
| 1 | One block up | 5.2 `m` | 6 `m` |
| 2 | At the same height | 6.2 `m` | 7 `m` |
| 3 | One block down | 6.9 `m` | 8 `m` |
| 4 | Two blocks down | 7.5 `m` | 8 `m` |
| 5 | At the same height, and a hand holds on its side | 7 `m`, since the hand gets the edge on the way down | 8 `m` |

1. These have 0.3 `m` in them for the feet over the two edges. All of it is by code.
2. A gap that the player has to leap over is 1 or 2 `m`. No level of `tropika` asks for more. `sn2` has one river of 2.56 `m`.
3. **A place to land is 2 `m` deep or more, or it has a wall behind it.** The owner found a leap to blocks of 1 `m` too hard, and the logs say why: the same press gives 2.9 to 4.4 `m`.

### 9.3 A level

`tropika` on 2026-12-26. Rows 6, 7 and 9 are of the trial of 2026-12-24, before some levels got longer.

| No. | What | Number |
| --- | --- | --- |
| 1 | Levels | 24: 8 outside, 8 inside, 8 with both |
| 2 | Triangles: least, all by 24, most | 5,228, 8,719, 15,460 |
| 3 | Parts (objects) of a level: least, all by 24, most | 90, 226, 447 |
| 4 | Bones of plants, cloths and fires in one level, most | 135 |
| 5 | All model files of the levels | 42.6 `MB` |
| 6 | How far the eye goes: outside, both, inside | 23.8, 19.9, 4.3 `m` |
| 7 | Free height over the head: outside, both, inside | 20, 18, 6.2 `m` |
| 8 | The door is seen from the start | 15 of 24 |
| 9 | Acts from the start to the door (a step, a leap or a climb) | 18 to 64 |
| 10 | Tricks that a level is not done without | 35 in 13 levels. 11 levels have none |
| 11 | The shortest way, in time | 5 to 49 seconds for a level, about 10 minutes for all 24 (by code) |

Row 11 is a warning. A plan of the owner says 3 minutes for a level. A game of twice the size needs more to do in each level, and not only more floor.

### 9.4 The character

| No. | What | `tropika` | `sn2` |
| --- | --- | --- | --- |
| 1 | Triangles | 198 | 736 |
| 2 | Bones | 15 | 19 |
| 3 | Motions | 114 | 181 |
| 4 | What the two ask for | A cat seen from behind: head and ears first | Arms and legs too, for many acts |

Three old games, for the one that is played: 546, 752 to 838, and 2,802 triangles.

### 9.5 Proof

| No. | What | Now | To reach |
| --- | --- | --- | --- |
| 1 | Levels done to the door by the check in Unity that puts the cat before each thing | 24 of 24 | All |
| 2 | Levels done to the door by a person | 0 in the logs that are here | All |
| 3 | Tricks that work in Unity | 35 of 35 | All |
| 4 | Tricks with no way round them | 35 of 35, by code | All |
| 5 | Times the body went through a wall, in 324 runs into walls | 0 | 0 |
| 6 | Places where the camera is out of the room, of 144 | 0. It was 141 with no code for it | 0 |
| 7 | Errors of Unity | 0 | 0 |
| 8 | Steps of the test bed that are good (`sn2`) | 26 of 26 | All |
| 9 | Three rounds are the same | Not tried | 3 of 3 |
| 10 | Tests with no Unity | `tropika` 433 and 100, `sn2` 582 | All good |

### 9.6 Speed and memory

| No. | What | Now | To reach |
| --- | --- | --- | --- |
| 1 | Memory made in play, `tropika` | 44,864 bytes in 70 of 36,004 frames | 0 |
| 2 | Memory made in one round, `sn2`: at rest, and with buttons | 17,220 and 30,408 bytes | 0 |
| 3 | The longest frame in a round of `sn2` | 0.0195 second | Not set |
| 4 | Frames in a second in the editor, first level of `tropika` | About 119 | Not set |
| 5 | Frames in a second on a phone | Not known | 60 |

### 9.7 The store

Looked up on 2026-12-25. Look again before the work: such numbers change each year.

| No. | What | Number |
| --- | --- | --- |
| 1 | Android version a new game is made for | 36 or later |
| 2 | Memory in use on a phone with 4 `GB` | Under 2.25 `GB` |
| 3 | First part that is taken from the store | Under 200 `MB` |
| 4 | Players who see the game come to a stop | Under 1.09 of 100 |
| 5 | Players who see the game not answer | Under 0.47 of 100 |

---

## 10. Step 2: the frame

### 10.1 The tools

| No. | Tool | Version | What for |
| --- | --- | --- | --- |
| 1 | Unity | `6000.3.14f1`, the same for all games | The game |
| 2 | `python` with `bpy` 5.3.1 in it | 3.13 | Models, bones and motions, with no window |
| 3 | `Node` | 22 | The hooks, and files of text |
| 4 | `dotnet` | 8 | Tests, `latiso`, and the tool of Webio |
| 5 | Webio | The newest | Each push and each command on the PC |

### 10.2 The repository

| No. | Step | What to look at |
| --- | --- | --- |
| 1 | The owner makes the empty repository on GitHub | Its name and if it is open to all are his to say |
| 2 | A line for it in the list of Webio (`opinio`, `docs/webio_allow.json`), with its test, by a push | Then Webio is started again **with its new code**. To open the old program again is not enough: the list is built in |
| 3 | A command makes the clone on the PC beside the others, and puts `.githooks` in the first commit | A push of Webio never takes `.githooks` or `.github/workflows` |
| 4 | The shared frame goes in by a push | At most 300 files and 50 `MB` for one push. Split it |
| 5 | On each side: `git config core.hooksPath .githooks` | Without it no hook runs at all |

What the frame is: `CLAUDE.md`, `HANDOFF.md`, `ROADMAP.md`, `TASKLIST.md`, `README.md`, `.markdownlint.json`, `.githooks`, the checks in `tools`, the papers in `docs/standard`, and `game/tests/ConventionTests` with its word lists. Take it from a family repository as it is, and change only the names.

| No. | A trap | What to do |
| --- | --- | --- |
| 1 | `game/.gitignore` keeps out every `.csproj` file but the ones it names | Name the files of the tests in it |
| 2 | Germio keeps `snapshot_*.json` in `StreamingAssets` in the editor | Keep it and its `.meta` out, after the line that lets `.meta` files in |
| 3 | The manifest on the PC has a package more, the one that Webio talks to | `Packages/manifest.json` and `packages-lock.json` of the PC are never put in |
| 4 | A push that is right here fails on the PC | Try it first in a clean copy, with the same `git add` |
| 5 | A word is refused by the hook | Write it in plainer words. Only when there is no way, put it in `draft_words.md`, and in no other list |

### 10.3 The Unity project

Make a new 3D project, with the way to draw that is built into Unity (no `URP`), in the folder `game`. Then:

| No. | Part | How |
| --- | --- | --- |
| 1 | `com.meowtoon.germio` | `file:` and the place of the clone, in `Packages/manifest.json`. The copies are side by side |
| 2 | `com.meowtoon.modio` and `com.meowtoon.animo` | The same, when the test bed or an NPC is used. `modio` needs `animo` |
| 3 | `com.unity.inputsystem`, `com.unity.ugui` | Come with `germio` |
| 4 | `UniRx`, `SimpleAnimationComponent`, `Newtonsoft.Json` | By hand: see `README.md`, "What it needs" |
| 5 | `GameDev.asmdef` in `Assets/Scripts` | Names `Germio`, `UniRx`, `Unity.InputSystem`, `SimpleAnimationComponent`, and `modio` when it is used |
| 6 | Color space | `Linear`. A color that is written in a file as a number for light is not turned again |

`SimpleAnimationPlayable_States.cs` made an object at each look for a motion: 2,322,560 bytes in one round. In a copy for a game that look has to be a loop.

### 10.4 The first tests

| No. | Folder | What is in it |
| --- | --- | --- |
| 1 | `game/tests/ConventionTests` | How each line of C# is written. Run it after each change of one line of code |
| 2 | `game/tests/UnitTests` | The rules of the game with no Unity in them (section 12.3) |

A whole run is to be under one minute. One test is to be under 0.1 second.

---

## 11. The rules file: `germio.json`

Read `dsl_spec.md` and the patterns in `dsl_cookbook.md`. This is the smallest file that goes from the title to a level and back.

```json
{
  "schema_version": 1,
  "initial_state": {
    "flags": { "is_clear": false },
    "counters": {}, "inventory": {}, "persistence": {},
    "current_node": "title", "current_team": ""
  },
  "root": {
    "id": "world", "name": "World", "kind": "world", "scene": "",
    "children": [
      { "id": "title", "name": "Title", "kind": "title", "scene": "Title",
        "rules": [
          { "id": "rule_title_start", "trigger": "signal_btn_start_pressed",
            "command": { "request_transition": "level_1_1" }, "once": false } ] },
      { "id": "level_1_1", "name": "1-1", "kind": "level", "scene": "Level_1_1",
        "rules": [
          { "id": "rule_level_1_1_clear", "trigger": "home_touched",
            "command": { "set_flag": { "key": "is_clear", "value": true }, "request_notify": "level_clear" }, "once": true },
          { "id": "rule_level_1_1_next", "trigger": "signal_btn_start_pressed",
            "condition": "flags.is_clear",
            "command": { "request_transition": "title" }, "once": false },
          { "id": "rule_level_1_1_fall", "trigger": "sig_despawn",
            "command": { "request_transition": "level_1_1" }, "once": false } ] }
    ]
  }
}
```

| No. | Point | What is known now |
| --- | --- | --- |
| 1 | `next` moves nothing | The running game goes to another node by `request_transition` in a rule, and by nothing else. `next` is read by the checks and the charts only |
| 2 | Signals that `germio` gives | `signal_btn_start_pressed`, `signal_btn_select_pressed`, `signal_btn_up_pressed`, `signal_btn_down_pressed`, `sig_despawn`, and `_on_enter_node` when a scene begins |
| 3 | Signals of the game | `GameSystem.Bus.Publish(signal_id: "...")`. Name them `sig_...` |
| 4 | A new game | Clear the flags, counters and things on `_on_enter_node` of the title (pattern 8.1) |
| 5 | Many levels | The file is made by a tool from the list of levels, and not by hand |
| 6 | The check | `Germio > Dashboard`, or `Validator.Validate`. Give the text of `ToLlmReadable()` back to the LLM word for word |
| 7 | What the rules are able to do | `docs/dsl_spec.md`, 1.1 to 1.3, and the pattern 8.3 of `docs/dsl_cookbook.md`: a level with a time, coins and a fight, with no code. `tropika` is the first game that goes by it |
| 8 | What stays in code | The rules file holds how the game goes on. What a body or a block does in one frame is code |
| 9 | Logs | A game that is sold writes none. `GermioLog.Enabled` is on in the work only: look at it in the first build. On a phone there is no folder beside the game to write in |

---

## 12. Step 3 and 4: the scene and the body

### 12.1 The scene is made by code

No one puts a scene together by hand. A menu of the editor (`<Game>`, `Make all`) makes the materials, the title, each level, and the list of the build. `sn2` has this form (`Assets/Editor/SceneMaker.cs`). `tropika` took the scenes of `stemic` and changed their text, and each change of a level was then harder.

Names that `germio` looks for. When one is not there, it fails at the start:

| No. | Object | What it has |
| --- | --- | --- |
| 1 | `GameSystem` | `GameSystem`, or the class of the game that comes from it |
| 2 | `SoundSystem` | `SoundSystem`, one `AudioSource` for sounds and one for the music, and the seven files it names |
| 3 | `NoticeSystem` | `NoticeSystem` with its texts, when they are used |
| 4 | `Human` | The body: `Rigidbody` with no turn, its `CapsuleCollider`, and the class of the game that comes from `Human` |
| 5 | `RayBox`, under `Human` | A box that is a trigger: where the hand is |
| 6 | `CameraSystem`, under `Human` | At `0, 1.1, -1.5`, 15 degrees down, with `HorizontalAxis`, `VerticalAxis`, `MainCamera` under it, and a `LookTarget` at `0, 1.8, 0` |
| 7 | `Level` | The class of the scene |
| 8 | `Home` | Where a level ends, when the part of `germio` is used |
| 9 | `Despawn` | The box under the level that starts it again |
| 10 | `VController` | The buttons on the screen |

A name begins with its sort, and `germio` goes by it: `Block...`, `Ground...`, `Wall...`, `Item...`, `Balloon...`.

Values that were right in two games: field of view 50, nothing nearer than 0.05 `m` drawn, mist in the mode `Linear`, one sun with hard shadows and `shadowNormalBias` 0 (with 0.4 a thin line of light is seen where a wall and a roof meet), flat light of the air.

### 12.2 The odd ways of the body of Germio

Read `npc_input_compat_checklist.md` too. These cost days.

| No. | What it does | What follows |
| --- | --- | --- |
| 1 | **Freeze.** A body that is stopped at the side of a `Ground` or a `Block` with up or down held is moved to the side at 0.3 `m` in a second, or up, or down | A body beside a wall goes along it slowly. Let the numbers of a test have this in them |
| 2 | **Each touch of a `Ground` in the air** was taken for a floor | The floor parts end a little way in from an open edge, so that a body on a wall does not touch them |
| 3 | The weight of the body is turned on again by `germio` when it gets off a block | On a wall, a ladder or in water, the code of the game says it again in each step |
| 4 | The push of a run is there in the air too | At a wall that is not climbed the body stays up or goes to the side. A smooth material on such a wall is what `tropika` has. The cause is still open |
| 5 | `GetReach` is right for blocks of 1 `m` only | Do not build on it for other heights |
| 6 | Up held in a leap makes it lower. `Y` held makes it higher | 1.17 `m` and 1.83 `m` by code |
| 7 | To let go of the button ends the way up after 0.05 second | A short press is a low and short leap |
| 8 | While a pad is on, the keys are not read | Take the pad off to try with keys |
| 9 | `Look` is one value for all bodies | While the player looks around, an NPC stops too |
| 10 | The point 0 of the body is not at its feet in all games | Put the feet at 0 in a new one |

### 12.3 How the code is cut

| No. | Part | Rule |
| --- | --- | --- |
| 1 | `Players/Rules`, `Levels/Rules`, `Systems/Rules` | Classes with no Unity in them: which motion, where in it, how far, when. All of them have tests |
| 2 | `Players/Abilities` | One file for each act: `Human_Climb`, `Human_Push`, `Human_Hold`, `Human_Swim`. All are parts of one class |
| 3 | One frame, one order | The buttons, then the place the body is in, then the act, then the motion, then what is in the hands, then the camera. One method has this order |
| 4 | One state | The body is in one place at a time: floor, low, wall, ladder, water, push. On the floor and in the air `germio` moves it. In all others the game moves it and `germio` is off |
| 5 | One way to shift a body | All code that writes a place looks for room on the way (`BodyShift`) |
| 6 | One class for a block | What it does goes by its values, and not by its name: `move`, `push`, `hold`, `climb`, `life` |
| 7 | The end of an act | For each act, write how it ends: by the button, by a blow, by the water, by the end of the level, by a pad that goes off |

Row 7 is where most faults were. An act that is right while it goes on is not proved to end.

### 12.4 The buttons of before

| No. | Button | What it does |
| --- | --- | --- |
| 1 | Cross | Walk |
| 2 | `Y` | Run. At a wall: hold on and climb |
| 3 | `B` | Leap |
| 4 | `A` | Low. At a block, with up: push. With down: pull |
| 5 | `R` | The hands: take up while it is held, lever, dig |
| 6 | `L` | Throw. On a wall: look back |
| 7 | `X` with the cross | Look around |

The owner asked how a block is pulled, and if a green wall is climbed. So the pull by `A` and down is not found by a player, and a thing that is climbed has to look like it.

---

## 13. Step 6: the character and its motions

### 13.1 The order

1. The list of all motions, from the list of the acts. Read what each button does to the body, and not the names of motions. In `sn2` the list was wrong three times, since it was made by what came to mind.
2. The owner takes the body from a picture that shows it from behind, as the camera of the game does.
3. The motions, by code. A motion says where the hands and the feet are, and the code finds how the arms and the legs bend. So a hand is truly on the block, and numbers can prove it.
4. The checks of 13.2. All are OK before any file is made.
5. A page of pictures, one row for each motion, and a person looks at it.
6. One reference file with all motions: name, seconds, if it goes round, speed, what drives it, what is seen. It changes in the same push as the motion.

### 13.2 What a motion is asked

| No. | Question | What it found |
| --- | --- | --- |
| 1 | Is the foot at rest on the floor, and does it go back as fast as the body goes to the front | `Walk` and `Run` went 2 to 4 times too slow |
| 2 | Is a foot, a hand, a head or a held thing in the floor, in the wall or in a step | The head was in the held block |
| 3 | Do the two ends of a round motion meet | |
| 4 | Do all bones hang together | The ears came off the head |
| 5 | Is the head turned too far from the breast | |
| 6 | Are the hands seen from behind, by the camera of the game | An arm that goes straight up is behind the head |
| 7 | Do rest, start, way, end, up, down, left and right all exist | 48 of 133 were not on the page, and stairs were left out |
| 8 | Is the time of the leap motion as long as the leap | 0.47 second for a leap of 1.2 |

Climb, ladder and stairs are played by how far the body went, and not by the clock. Then a hand never slides.

### 13.3 How it gets into Unity

1. One `FBX` file with all motions. The points are turned before, and the file says in the common way which way is up. The first level came in half way round.
2. Each motion has a name that does not change. The number of a motion in Unity comes from its name.
3. Code reads the materials by the names of the pictures, and sets which motions go round. No one sets it by hand.
4. Read the `FBX` file again with another program and put it beside the numbers.
5. The bones stop when the body is not seen.
6. The code that moves the points of a model is only in its bones. A shader that moves points pulled the cat out of its form, and the owner turned that way down for good.

---

## 14. Step 7: the levels

### 14.1 The form

A level is code, not a scene. One file for each world. From this one code come the model, the boxes to run into, the values of the parts, the rules, the pictures, and the checks. Nothing is told two times.

| No. | Part of the form | What it is |
| --- | --- | --- |
| 1 | A cell | 1 `m` to each side. A block, or air |
| 2 | A thin wall | 0.25 `m`, on the line between two cells. It takes the last 0.25 `m` of its cell |
| 3 | Things | A form, a place, a turn. Not on the grid |
| 4 | The steps | How the level is played: take, push, carry, do, key, door. **The most important part**: tricks, checks and the walk in Unity all come from it |
| 5 | The sort of a block | Is it climbed, is it a floor, does it move, how does it look. One table says it for the tool and for the game, and a test keeps the two the same |

### 14.2 From the code to Unity

| No. | Rule | Why |
| --- | --- | --- |
| 1 | Cut a level into parts of at most 4 blocks (walls) and 8 blocks (floors) | One great object goes away as one when the camera touches it |
| 2 | Cut by the height first | A climb must not go from one part to the next |
| 3 | Each part has a box, and the tool stops when a block has none | A body goes through it |
| 4 | The point 0 of a part is at its foot | `germio` reads the height from there |
| 5 | The floor on a block is a part of its own, a little way in from an open edge | See 12.2, row 2 |
| 6 | A block that moves is a part of its own, with its values in the file | |
| 7 | Two faces never lie in one place, at the start and at the end of a level | The place is not still in the game |
| 8 | What changes is one part: a change has a number, and blocks come, go or move by it | One code for levers, sand, ice, plates and pieces |
| 9 | A lever may be used again | A cat that falls off is not to be shut out for good |

### 14.3 The checks, before any model is made

Make these before the second level. Each was made in `tropika` only after a fault was seen.

| No. | Check | What it asks | What it found |
| --- | --- | --- | --- |
| 1 | The way | Can the level be done from the start to the door with all pieces, by the acts and the sure leaps only | A wall with green on it that no hand holds, in 3 levels |
| 2 | Ways round | Leave out one trick after the other, and do all the rest with the longest leap, the hold on a far edge, the way to the side on a wall and the leap off it. Is the door still closed | 23 faults in 9 of 24 levels. The check of before took a leap of 3 `m` |
| 3 | Places to land | Is each 2 `m` deep, or is there a wall behind it | 8 leaps with no sure place |
| 4 | Faces | Do two lie in one place | Doors, corners of thin walls |
| 5 | Things | Is a thing in a block or a wall, over the floor, all in the earth, before the door, on the way up, on a piece, with no bone, or before the eye at the start | 79 faults, and 51 more when thin walls were known |
| 6 | Blocks that move | Is any cell on their way in a wall, in a block or in a thing | A stone of 1 `m` in a way of 0.75 `m` |
| 7 | Boxes | Has each block one | |

A check with no fault put in it says nothing. Put one in, and see that it is named.

### 14.4 What makes a level hard

By the logs and the words of the owner:

| No. | What | What to do |
| --- | --- | --- |
| 1 | Where a leap has to end | 2 `m` deep or more |
| 2 | A thing that is not known to do something | Show it first at a place where nothing is lost |
| 3 | A new act and a fall at one time | Not in one place |
| 4 | Many tricks in one level | 7 is the most in `tropika`, and it is more than in its last level |
| 5 | What is climbed is not seen as such | The same look for all that is climbed, from the first world on |

---

## 15. The camera, the sounds and the screen

| No. | What | Values that were right |
| --- | --- | --- |
| 1 | A wall between the head and the camera | The camera comes nearer at once, to 0.1 `m` before the wall. It goes back in 0.3 second |
| 2 | Nearer than 0.5 `m` | It goes up, at most 0.7 `m`, and looks down |
| 3 | What does not stop it | Trees, fires, cloths |
| 4 | While the player looks around | The code of 1 and 2 is off, and the first frame after it goes at once |
| 5 | The end of the look around | By the state of the button, not by the one frame in which it is let go |
| 6 | A wall made half clear | Turned down: the sea was seen through a room |
| 7 | Sounds of steps, swim and climb | They end when the body ends the act |
| 8 | Pieces on the door | Not taken 0.6 of the light, taken all of it, from the left. All bright from the start said nothing |
| 9 | Texts | Made before the level begins. The first draw of a letter makes memory |

---

## 16. The test bed, and who says what

Three play, and each says one thing.

| No. | Who | What it says | What it does not say |
| --- | --- | --- | --- |
| 1 | The fixed steps of `modio` | Each act is right by its numbers, and what memory it makes | If a level can be done |
| 2 | The NPC of `modio` | If a level can be played to its end. It does walk, run, climb, drop and leap today, and not swim, hold, push, ladder or shoot | If it is good |
| 3 | The owner | If it is good to play | |

### 16.1 The steps of the test bed

Read `docs/testbed_spec.md` of `modio`. What a new game gives:

1. One class of the kind `IGameFacing`: the scene, the steps, the names of the events, the starts, and what was done.
2. A table of steps in text. One line for each act:

   `name | x y z yaw | seconds | buttons | events | moves | start`

   `climb a wall | 0.65 0.02 29.5 90 | 2 | up 0-1.2, y 0.1-2 | Climbed | rise 0.9-1.3 |`
3. An event for each act: `Climbed`, `Pushed`, `Grabbed`, `Released`, `Moved`, `Collected`. The code of the act tells it.

| No. | Rule | Why |
| --- | --- | --- |
| 1 | Write the step with the act, on the same day | A list of acts with no steps gets holes |
| 2 | Each step is able to be not good | A step that asks for nothing is no test |
| 3 | Name what is **not** to be done too: `!Climbed` | With the key in the hands no wall is climbed |
| 4 | Ask for a measured number, not for one that was worked out | 0.80 was worked out for a leap off a wall, and 0.78 came |
| 5 | Look at the picture of the end of a step before its numbers are changed | Three times the step was wrong, and not the game |
| 6 | Take the tick off `Tools/Modio/NPC play` before a person plays | It is one choice for the whole PC. The cat goes off by itself |

Run it with `-executeMethod Modio.TestBed.Editor.MemoryCheck.MeasureAndClose`. The report is `Logs/measure.txt`, and its first line is `OK` or `NG`. All steps of `sn2` take 108 seconds.

### 16.2 The walks through all levels

Four checks of `tropika` that a new game needs too. Each is a menu and a method that is called from the outside, and writes one report with `OK` or `NG` first.

| No. | Walk | What it does | Its limit |
| --- | --- | --- | --- |
| 1 | Through all levels | Puts the cat before each thing of the steps, presses the true buttons, and goes to the door. A picture of each start and each door | The way between the things is not walked |
| 2 | Into all walls | Runs, walks and leaps into walls, and looks after each step of the engine if the body is in or behind one | Long. Take a few levels for one run |
| 3 | Up all climbs | From the foot to the top with the true buttons, then a look around and its end, also with the pad gone | |
| 4 | The camera | Puts the back of the cat to walls, and asks if the camera is out of the room | |

### 16.3 The log of each play

A log is written in the editor each time the owner plays, with no button for it: each step of the engine with place, speed, turn, motion, buttons, what is under the feet, how deep the body is in what, each pad, each look around, and errors. Out of these logs came the true speed of the run, the length of the leap, and the times when no button came in. **Make this at step 4.** Read it after each play, before the cause of a fault is named.

---

## 17. The day with Webio

Read `docs/how_to_work_with_unity_editor.md` and `docs/webio_bridge.md` of `opinio`. In short:

| No. | Point | Rule |
| --- | --- | --- |
| 1 | A push | `webio make-push <folder> "<message>" --out <folder> --parent <the newest commit on GitHub>` |
| 2 | A push, then commands | `webio make-mixed <steps file> --out <folder>`. At most 15 pushes and commands |
| 3 | The message | One line of 57 to 61 letters: `feat:`, `fix:` or `docs:`, then Add or Update. No number, no comma, no name of a repository |
| 4 | Before it | `git add -A`, `sh .githooks/pre-commit`, `sh .githooks/commit-msg <file>` |
| 5 | After the answer | Put your own copy at the same state, and take the new commit as the next parent |
| 6 | A command | Ends by itself under one minute, and writes a line each few seconds. A long run is cut in pieces, with `3/24` in each line |
| 7 | No `%` in a command | The `.bat` file takes it away |
| 8 | The editor is open on the PC | A run with `-batchmode` or a second editor stops. Look first, wait for it, and never close it by force |
| 9 | What Unity made | Scenes, materials and `.meta` files are pushed from the PC |
| 10 | Which PC | Ask one time at the start of the day. The two have the copies in two places |

Pictures from the PC come back as text in the log, each on one line. Look at each of them. Three times a report said OK and the picture showed the fault.

---

## 18. What went wrong before, and the rule that came of it

| No. | What was seen | True cause | Rule |
| --- | --- | --- | --- |
| 1 | "24 of 24 levels are done", and two could not be done | The check in Unity put the cat before each thing, and the way was checked by code that knew a wall the game did not | Say what a check does not say, each time its number is given |
| 2 | Four causes were named for a body in walls. None was what the owner saw | A guess before a log | First the log, then the cause |
| 3 | A smooth wall was put in for a cat that hangs in the air. Then it slid to the side | What is seen was taken away, not the cause | Put all values beside `stemic` first |
| 4 | Trees in blocks were put right. Then plants, fires and blocks had the same fault | Only what he named was looked at | One fault is a sort of fault. Look in all things |
| 5 | The cat was pulled out of its form | It had the same shader as the levels | Who else uses this? Ask it for each file that is changed |
| 6 | Plants were seen near the camera again after they got bones | A new name of a part, and code that knew the old one | Look for all code that has the old name |
| 7 | After a look around no button worked | The end was seen in one frame only | Read a state, not a moment |
| 8 | A lever did nothing in 9 levels | The press came while the cat was in a motion, and was lost | A press while busy waits as long as the button is held |
| 9 | The picture for the owner showed all right, and he saw a fault | The pictures were only of doors | A picture of each start, each door and the cat |
| 10 | Leaps were called easy by their mean length | The owner had said that one was hard, and the run is not even | When he says it is hard, it is hard. Find out why |
| 11 | A trick was not needed in 9 levels | The check took a leap that is too short | A check takes the most that the body can do, and the right way takes the least |
| 12 | "0 faults" was said, and blocks went into walls at 265 places | The check did not know thin walls | When a check finds nothing, ask what it does not know |
| 13 | Posts and islands were put under floors that are in the air | It was taken that they need it, and no one was asked | Ask, or leave it as it is |
| 14 | A fall into the sea started the level again | An idea of the assistant, written as if it was settled | Mark who made each decision |
| 15 | A motion list had holes three times | It was made by what came to mind | Read the code of the buttons from start to end |
| 16 | A build error went to GitHub | The check with no Unity does not know Unity types | The first thing of each run on the PC: is the console empty |
| 17 | All memory was said to be made in one line | The tool gave one place for all | One place for all is a sign that the measure is wrong |
| 18 | The master waited many minutes and saw nothing | Three checks in one command | One check, under a minute, with lines |
| 19 | The controller did nothing in some plays | Not proved. It was put on after the play had begun, or it was gone for a moment | Put it on first, and click the game view. Write every pad in the log |
| 20 | The first two samples of a move looked like a game of today | Many small waves, soft changes | 10 steps in a second, one beat, two states |

---

## 19. The order of the work, with what ends each step

| No. | Step | It is done when |
| --- | --- | --- |
| 0 | The look and the places | The owner said yes to the board of 2.8 and to one real place for each world. The pictures are in the repository, and each was looked at |
| 1 | The plan | Each row of section 8 has an answer, and the owner said GO |
| 2 | The frame | A push goes through, Unity opens the project with no error, and the two sets of tests run |
| 3 | A grey level | `Make all` makes the title and one level: a floor, a wall that is climbed, one that is not, a block, water if the plan has it, a door. The rules file goes from the title to the level and back |
| 4 | The body | A plain form with the size of 9.1. Walk, run, leap, climb and camera, with a step of the test bed for each, the log of a play, and no memory made. One build on a phone |
| 5 | The other acts | One at a time: rule with tests, code, event, step, hint. The owner plays each one |
| 6 | The character | It goes with the rules of section 2. The checks of 13.2 are OK, the owner took the body, and it takes the place of the plain form |
| 7 | One world | It is seen which place it is with all blocks in one color. Three levels with all checks of 14.3 and the four walks. A person did all three to the door, and the logs were read |
| 8 | The other worlds | The same for each. One world, one push, one play |
| 9 | Round the levels | The game goes on where it was left. Difficulty, music, screens, words |
| 10 | The store | The numbers of 9.7, on a phone. What is for the work only is out |

How long parts of it took with an LLM, for a guess: the first 24 levels, from the trial to the play with the controller, one day. The motions, the acts and the tricks of 24 levels, one day. The faults after that took more than a day till now, and no person has played the game to its end.

---

## 20. What no one has done yet

Say so when you come to one of these. There is no way here to follow.

1. A game of the family on a phone, with the buttons on the screen, and how fast it is there.
2. A build for the store, and the first sale.
3. Music from `quyno` and `signo` in a game.
4. An NPC with `animo` in a game that is sold.
5. A level of more than 30 `m` to a side. How many parts and triangles a phone takes is not known.
6. A whole game that a person played from the first level to the last.
7. The climb, the push and the hold as parts of `germio`. Till then each game has its own, and a fault that is put right in one is still in the other.

---

## 21. The first day

| No. | Do this |
| --- | --- |
| 1 | Read `CLAUDE.md` and `HANDOFF.md` of `germio`, then this page from the first line to the last, then `docs/testbed_spec.md` of `modio` |
| 2 | Read sections 2, 3 and 4 one more time. **No model, no bone and no motion before the board of 2.8 has the yes of the owner** |
| 3 | Find 3 real places for the first world, with pictures that you looked at, and put them before the owner |
| 4 | Read the plan of the game. Make a list of the rows of section 8 that have no answer |
| 5 | Ask the owner the first of them. One question |
| 6 | When all are there, write the plan with the numbers to reach, and wait for his GO |
| 7 | Do step 2 of section 19. Write the record of the day from the first command on |

---

## 22. Where to read more

| No. | Paper | Repository | What for |
| --- | --- | --- | --- |
| 1 | `docs/llm_workflow_guide.md` | `germio` | To write the rules file with an LLM |
| 2 | `docs/dsl_cookbook.md` | `germio` | Patterns of rules |
| 3 | `docs/npc_input_compat_checklist.md` | `germio` | The body, measured |
| 4 | `docs/climb_draft.md` | `germio` | The climb, and the ideas that were turned down |
| 5 | `docs/testbed_spec.md` | `modio` | The test bed |
| 6 | `docs/how_to_work_with_unity_editor.md` | `opinio` | The editor through Webio |
| 7 | `docs/petro_spec.md`, `docs/world_spec.md` | `petro` | The look, and how a world is told from another |
| 8 | `docs/benchmark.md` | `petro` | Three old games, by number |
| 9 | `docs/standard/unity_mobile_pitfalls.md` | each game | What makes memory on a phone |
| 10 | `docs/level_making.md`, `docs/worklog/` | `tropika` | How 24 levels were made, and each fault in full. To read, not to copy |
| 11 | `docs/design.md`, `docs/motion_reference.md`, `docs/worklog/` | `sn2` | Scenes by code, 181 motions, and each decision. To read, not to copy |
| 12 | `docs/phone_game_making.md` | `germio` | How `tropika` was made step by step, up to the phone. It is newer than section 20: a game has been on a phone since then |
