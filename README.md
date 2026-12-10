# CSE 3902 — Team Uno Mario

## About the Game

Our team built a Mario game in C# and MonoGame. Mario can explore levels, collect power-ups, fight enemies, and travel through pipes and vines. The game includes keyboard and gamepad controls, a pause menu, a heads-up display, and test areas for trying out specific mechanics. The main World 5 campaign adds traps, unusual pickups, and Deep Fry effects that change the graphics and audio as you play.

Press Enter or Space at the title screen to start World 5-1 as Fire Mario. Use **Esc → Select level** to try another area.

## Build and Run

Open a terminal in the project folder. Install the **.NET 10 SDK (10.0.401 or a newer .NET 10 SDK)**. The SDK version is listed in `global.json`. The game targets .NET 9.

```sh
dotnet --version
dotnet build 3902TeamUnoProject.csproj
dotnet run --project 3902TeamUnoProject.csproj
```

The build copies the level files into the output folder automatically.

Building the Deep Fry shader requires Wine on macOS and Linux. On Apple Silicon Macs, Wine also requires Rosetta.

## Controls

| Key | Action |
| --- | --- |
| A / Left Arrow | Move left |
| D / Right Arrow | Move right |
| W / Up Arrow / Space | Jump |
| S / Down Arrow | Crouch, or enter a connected pipe while standing on top |
| Shift | Sprint |
| W / Up Arrow | Climb up a vine |
| S / Down Arrow | Climb down a vine |
| Z / N | Throw a fireball in Fire form |
| Escape / P | Open the pause menu or resume |
| M | Mute or unmute audio |
| R | Restart the current area and reset progress; replay from the starting area after Game Over or winning |
| Q | Quit during gameplay or on an end screen |
| F1 | Go to the overworld |
| F2 | Go to the underground area |
| F3 | Go to the start of the test area |
| F4 | Go to the item section of the test area |
| F5 | Go to the combat section of the test area |
| F6 | Go to the Bowser section of the test area |
| F7 | Go to the pipe and vine section of the test area |
| F8 | Go to Bowser Party |
| F9 | Go to the floor gap section of the test area |

The Controls page in the pause menu lets you change the main bindings.

Hold the movement and climbing keys to move. Press jump, fireball, pause, reset, and area-selection keys once for each action. To enter a connected pipe, stand near the center of its top and press Down or S. Some pipes have side entrances you can walk into.

The level selector groups areas by world. Use the arrow keys, WASD, or the D-pad to pick a level.

## Pause Menu and Gamepad

Press Escape or P during gameplay to open the pause menu. Use Up/Down or W/S to choose an option and Enter to select it. Escape goes back or resumes from the main menu. The menu includes Resume, Restart area, Select level, Test spots, Volume, Controls, Title screen, and Quit.

The Volume page has separate controls for music and sound effects. Use Left/Right or A/D to adjust them. Custom key bindings last for the current run and are not saved after closing the game.

With a gamepad, use the left stick or D-pad to move, A to jump or swim, X to throw fireballs, and B to crouch or enter pipes. The left stick also controls vine climbing. Start opens the pause menu, Y restarts, and Back toggles mute during gameplay. On Game Over or the win screen, A or Start replays and Back quits. Use the D-pad to navigate the menu, A to select, and B to go back.

## Features

**Mario and power-ups.** Mario can run, jump, crouch, climb vines, and throw fireballs in Fire form. Hold Shift or the gamepad’s right trigger to sprint. Let go of Jump early for a shorter jump. Mario speeds up and slows down gradually, and his animation changes when he runs, jumps, swims, or changes form. After taking a hit as Super or Fire Mario, he shrinks and flashes while briefly protected.

**Regular items.** A mushroom makes Small Mario grow, and a Fire Flower lets him throw fireballs. Mushrooms move along the ground and turn at walls. A Star bounces and gives Mario 10 seconds of invincibility. Another Star restarts that timer. Coins count when collected, and coins from blocks count as soon as the block releases them. A 1-Up adds a life when the game is using limited lives.

**Blocks, platforms, and pipes.** Hit question blocks from below to release coins or items. The block then becomes a used block. Invisible blocks appear when hit, and larger Mario can break bricks. Mario can jump up through platforms and land on them. The latest collision fixes help him land on platforms and stop at blocks when moving quickly. Connected pipes and vines lead to other parts of the game, and reaching the flagpole starts the level-ending sequence.

**Enemies and projectiles.** Mario can stomp enemies such as Goombas and Koopas. Stomping a Koopa leaves a shell that Mario can kick into other enemies or bricks. Jumping on a moving shell stops it. A moving shell can also hurt Mario. Mario’s fireballs bounce along the ground and disappear when they hit a wall. Hammer Bros throw hammers, Bowser shoots fire, and cannon-fired Bullet Bills start faster and can curve toward Mario. Bloopers and Cheep Cheeps appear in some areas. Fire Bars spin, and Piranha Plants move in and out of pipes.

**Camera.** The camera follows Mario left and right and stays within the level. Pipes and vines can move it to a new view when Mario travels. Some pipe exits keep the view fixed in one spot. As Deep Fry builds up, the camera can sway and the screen can warp.

**Levels and test areas.** The main campaign starts in 5-1. You can also visit World 1-1, the earlier overworld and underground areas, Bowser Party, and the underwater area through **Select level**. In the underwater area, tap W, Up, or Space to swim upward. There’s a Blooper, a decoy coin, and hidden coin blocks there. Use **Test spots** or the F-key shortcuts to try blocks, items, combat, pipes, or the floor gap.

**World 5 and Deep Fry.** World 5 adds moving platforms, suction pipes, gravity changes, hidden blocks, and a flagpole that moves away as Mario approaches. In 5‑4, kick a Koopa shell into the brick wall to open a path. The Heat display shows the current Deep Fry stage. As heat rises, the graphics, music, and some sound effects change. In 5‑1, 5‑3, and the cave, stomp the coin thief to get its coin back. Then kick its shell toward the Goombas and reward brick for a Star, or jump past it to skip the bonus. The shell stops at the reward brick or after a short slide.

**World 5 pickups.**

- The Goomba-colored mushroom makes Small Mario grow like a regular mushroom.
- The swim mushroom lets Mario swim on land for 10 seconds. Hold Jump to keep swimming upward.
- The decoy coin hops away three times, then jumps over Mario. You can collect it after it lands.
- The purple mushroom takes one life per run. With unlimited lives enabled, the HUD still shows the penalty as `(-1 item)`.
- The gray Fire Flower slows Mario for five seconds. He gets a gray-blue tint and a brief **“Slowed!”** message.

Lakitu can throw enemies and items. Every fourth throw is a swim mushroom, and the other four troll pickups can show up as random drops.

**Score, lives, and restarting.** The HUD shows the current area, score, coins, lives, and time. This build uses unlimited lives. When Mario dies, he pops up and falls off the screen before returning to the start of the level as Small Mario. Press Enter or R on an end screen to start again.

## Code Design and Tools

`GameSession` handles things like pausing, changing areas, and restarting. `Level` keeps track of the blocks, enemies, and items in the current area. The collision system checks when objects touch and calls the handler for that interaction. Factories set up items and enemies so the rest of the game can use them in the same way.

We used GitHub to track changes and MonoGame’s Content Builder for sprites, sounds, and effects. See [CodeReviews](CodeReviews) for team reviews and [Documentation](Documentation) for sprint reflections and code analysis.

## Level Data

`LevelParser.cs` loads levels from the CSV files and settings in `World/LevelData`. Those files define the layout, where Mario starts, where enemies, items, and platforms appear, where pipes lead, and which area comes next. See the [level editing guide](World/LevelData/README.md) for the file formats and tile names.

## Known Bugs and Limitations

- Mario has been seen twitching or getting stuck at the edge of the floor gap in the test area. This still needs a playtest after the latest collision update.
