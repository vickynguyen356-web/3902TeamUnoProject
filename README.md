# CSE 3902 — Team Uno Mario

## About the Game

Root namespace: `TeamUno.Mario`

Our team built a Mario game in C# and MonoGame. Mario can explore levels, collect power-ups, fight enemies, and travel through pipes and vines. The game includes keyboard and gamepad controls, a pause menu, a heads-up display, and test areas for trying out specific mechanics. The main World 5 campaign adds traps, unusual pickups, and Deep Fry effects that change the graphics and audio as you play.

Press Enter or Space at the title screen to start World 5-1 as Fire Mario. Use **Esc → Select level** to try another area.

## Build and Run

Open a terminal in the project folder. Install the **.NET 10 SDK (10.0.401 or a compatible newer .NET 10 SDK)**. This checkout uses the SDK version in `global.json` and targets `net9.0`.

```sh
dotnet --version
dotnet build 3902TeamUnoProject.csproj
dotnet run --project 3902TeamUnoProject.csproj
```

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

Hold the movement and climbing keys to move. Press jump, fireball, pause, reset, and area-selection keys once for each action. To enter a connected pipe, stand near the center of its top and press Down or S, or walk into a side-entry pipe in its authored direction. Not every pipe has a destination.

The pause menu's level selector arranges levels in one column per world. Use arrows, WASD, or the gamepad directions to move by the displayed rows and columns; holding a direction repeats the selection more quickly.

## Pause Menu and Gamepad

Press Escape or P during gameplay to open the pause menu. Use Up/Down or W/S to choose an option and Enter to select it. Escape goes back or resumes from the main menu. The menu includes Resume, Restart area, Select level, Test spots, Volume, Controls, Title screen, and Quit.

The Volume page has separate controls for music and sound effects. Use Left/Right or A/D to adjust them. Custom key bindings last for the current run and are not saved after closing the game.

With a gamepad, use the left stick or D-pad to move, A to jump or swim, X to throw fireballs, and B to crouch or enter pipes. The left stick also controls vine climbing. Start opens the pause menu, Y restarts, and Back toggles mute during gameplay. On Game Over or the win screen, A or Start replays and Back quits. Use the D-pad to navigate the menu, A to select, and B to go back.

## Features

**Mario:** Mario can move, jump, fall, crouch, climb vines, and throw fireballs in Fire form. He accelerates and brakes gradually, including when reversing or releasing sprint. Sprinting raises his top speed and uses a faster run cycle with the correct facing-direction sprites. His animations change with his action, facing direction, and form. On land, Mario can jump when grounded and not crouching. Small Mario cannot crouch.

Mario lands on blocks and stops at their sides. A mushroom grows Small Mario without downgrading Fire Mario. A fire flower changes him to Fire Mario. Damage changes a larger Mario to Small Mario, and Small Mario dies when hit. After taking damage, Mario has 2.5 seconds of protection and flashes to show it is active.

**Items:** The regular items include:

- Mushroom and 1-Up Mushroom move, land on blocks, and turn at walls.
- Fire Flower and Floating Coin stay at their positions and animate.
- Star moves up and down, bounces on blocks, and turns at walls.
- Block Coin moves up and down, then disappears after its short animation.

Collected items disappear and apply their effect once, including floating coins while Mario is swimming underwater. Coins add to the coin count, and 1-ups add a life. A block coin gives a coin when the block releases it, so touching its animation does not count it again.

A star gives Mario 10 seconds of invincibility. He changes colors to signal it is active and defeats enemies when in contact. Another star restarts the timer. The effect ends when its timer runs out or the game resets. Items that leave the level are removed.

**World 5 pickups:** The Goomba-colored mushroom works like a regular power-up. The blue mushroom lets Mario swim on land for 10 seconds, and holding Jump repeats the swim stroke. The decoy coin hops away 3 times, then jumps behind Mario and can be collected after landing. The purple mushroom can take one life per run. The gray Fire Flower slows Mario's horizontal speed for 5 seconds. The levels have different mixes of pickups, and Lakitu can also throw items.

**Blocks:** The types are Brick, Question, Used, Ground, Pipe, Solid, FlagPole, Empty, Platform, Vine, and Invisible. Question blocks release their item when hit from below and become Used. Invisible blocks only respond from below until revealed. Larger Mario can break bricks, which show a breaking animation before being removed.

Platforms can be landed on from above and passed through from below or the sides. Mario can climb vines with Up and Down. Connected pipes take Mario to another area. The flagpole has a climb and slide sequence that finishes the area.

**Enemies:** The game includes Goomba, Koopa, Piranha Plant, Hammer Bro, Bowser, Lakitu, Spiny, and Bullet Bill. Cannon tiles launch Bullet Bills while on camera, and authored Fire Bars rotate as hazards. Walking enemies turn at walls, ledges, and their patrol limits. They use gravity, land on blocks, and fall if their supporting block is removed. Dead enemies and enemies below the level are removed.

Mario can stomp Goombas, Koopas, and Bullet Bills and bounce afterward. Stomping a Koopa creates a shell. Mario can kick a stopped shell by touching its side, and stomping a moving shell stops it. Moving shells can hurt Mario after a short delay following a kick. Bowser, Piranha Plant, and Fire Bars cannot be safely stomped. Piranha Plant moves into and out of its pipe between pauses.

Hammer Bro can jump and stops to throw hammers before turning. Bowser fires during patrol and takes 3 fireball hits to defeat. Mario's fireballs and moving shells defeat enemies. Moving shells do not damage Bowser.

**Projectiles:** Mario's fireballs bounce on the floor and disappear against walls. He can have up to 2 active fireballs, with a quick cooldown between shots. Bowser's fire travels horizontally, and hammers follow an arc. Enemy projectiles damage Mario and disappear with contact unless star power protects him. Moving shells turn at walls and can break bricks. Fireballs can destroy shells, and shell collisions remove both shells when at least 1 is moving.

**Areas and Camera:** The camera follows Mario horizontally as he explores an area. Pipes and vines can move the camera to a new starting position, and some pipes lock it in place for their destination. During Deep Fry, the camera can also sway as the heat rises.

The earlier overworld and underground areas are still available. They have their own blocks, enemies, and connected pipes, and the earlier overworld leads to Bowser Party. Use **Select level** to jump to an area or **Test spots** to check a specific mechanic. F1–F9 are shortcuts to the earlier areas and test spots listed above.

**World 5 and Deep Fry:** The main campaign starts in 5-1 and includes moving platforms, pipe traps, gravity changes, invisible blocks, and a retreating flagpole. The Heat display shows the Deep Fry stage. The heat rises as you play, changing the graphics and music.

**Swimming:** Choose Select level in the pause menu, then underwater. Use the movement keys and tap W, Up, or Space to swim upward. This separate test area has a Blooper, a decoy coin, and hidden coin blocks.

**Progress and Game States:** The Heads up display shows the current area, score, coins, lives, and remaining time. The current build uses unlimited lives. Death pauses the game and respawns Small Mario at the level's starting area. The purple mushroom still shows its one-life penalty in the HUD. The game also has a pause menu, level-clear sequence, and win screen. Press Enter or R on Game Over or the win screen to replay. Replaying resets progress, restores Small Mario, and returns to the starting area.

## Code Design and Tools

The project uses interfaces to define common actions for players, items, enemies, and sprites. Commands connect keyboard input to game actions. Factories create items, enemies, projectiles, and sprites.

`GameSession` owns Mario, the camera, game progress, the collision system, and the session state. It handles area changes, death, pause, and level completion. `Level` owns the blocks, items, enemies, and projectiles for the active area. The main campaign uses level files in `World/LevelData`.

The collision system checks object pairs and calls the matching handler. Handlers change the objects through their methods. Shared behavior stays in base classes, while each item or enemy keeps its own movement and animation behavior. Mario's state machine handles forms, transitions, and the star timer. A Draw overload lets Mario use changing colors while other objects keep their normal draw calls.

The project uses Git/GitHub and MonoGame's Content Builder. Code reviews are stored in CodeReviews. The Documentation folder includes code analysis results and sprint reflections.

Hold **Left Shift** or the gamepad **Right Trigger** while moving to sprint. Jump height varies with the jump button: releasing it during ascent shortens the jump. Character, enemy, item, and projectile sprites use the same 3× source-tile scale as the 48-pixel level tiles.

## Level Data

`World/Parsing/LevelParser.cs` loads the level folders in `World/LevelData`. CSV coordinates are scaled to the game's 48-pixel tile size. Level grids accept readable, layer-specific tile names as well as numeric atlas IDs; see [World/LevelData/README.md](World/LevelData/README.md) for the authoring guide. The parser reads foreground collision tiles, collectibles, enemy markers, start positions, next-level links, and warp-pipe destinations. It groups vertical and attached sideways pipe tiles into complete pipes, renders pipe tops and bodies from the block atlas, and uses authored targets, camera coordinates, and freeze-camera settings for pipe transitions. Same-level warps relocate Mario without rebuilding the active level; cross-level warps load the authored destination area. Collectible markers embedded in question, brick, and invisible blocks are released when the block is hit. It also exposes the authored moving-platform, fire-bar, pulley-platform, and floating-text records through spawn-definition classes.

LevelParser.cs loads levels from the CSV files in World/LevelData. These files define the layout, where Mario starts, and where enemies, items, and platforms appear. They also control where pipes lead and which level comes next.
## Known Bugs and Limitations

- Mario can get stuck or appear to twitch at the floor gap's edge. The landing check can treat edge contact as support
