# Team Uno — Sprint 5 Reflection

Team size: 5

## Overall Progress

We built World 5 around two main ideas. Deep Fry changes the look and sound of the game as the heat rises. Troll Mario changes what players expect from familiar things like pipes, platforms, enemies, and pickups. We split up graphics, audio, level traps, enemies, and items, then brought them together in the same levels. By the end of the sprint, World 5 had its own challenges, including a retreating flagpole, homing Bullet Bills, and pickups that could help or trick the player.

## Burnup Chart and Task Progress

![Sprint 5 board burnup chart showing 19 completed issues and 10 open issues on December 8](images/sprint5-burnup-chart.jpeg)

From November 16 to December 8, the board went from 3 completed issues to 19. It showed 7 completed issues from December 1 through December 7, then jumped to 19 on December 8, with 10 still open. That tells us when work was marked done. It gives us less detail about how far along the work was during the week, which made it harder to tell what still needed help before the deadline.

## What Worked Well

Splitting the work by feature let us build and test pieces in parallel. The level selector made it easy to go straight to the area we needed. The features also started to work together in ways we could show in the game. For example, Lakitu could throw the same troll pickups that were placed around World 5, and the graphics and music both changed as the same heat timer advanced.

Playtesting gave us specific things to improve. We spread pickups and enemies across different areas, made the decoy coin collectible only after its last jump, and fixed a music loop. We also moved the pipe fade, enemy ledge checks, and shared projectile timing into smaller pieces so those parts were easier to follow when someone else needed to work on them.

## What Was Difficult

It was easy to check a feature on its own and harder to see how it would feel with everything turned on. Camera sway and screen distortion can change how easy it is to judge a landing, especially in an area that also changes Mario's speed or gravity. The audio had to switch tracks as the heat rose and still play the right sounds for things like finishing a level.

Getting a clean build was another challenge. Our earlier submission feedback showed that the SDK requirement needed to be clearer and that the level files had needed a manual copy. We checked that the files copied automatically in a fresh build and documented what was needed to build the Deep Fry shader.

## Code Quality and Testing

We used the project's .NET analyzers and built with the Deep Fry shader enabled. The clean build of commit `16e9510` reported zero warnings with the project's existing suppressions and zero errors. It copied all 66 level-data files to the output folder. We checked that all 12 areas could load and run, then separately checked examples of block, enemy, and item interactions. The area check confirmed the levels could start. The interaction checks let us see things like a question block giving one coin and the gray flower slowing Mario temporarily. Team code reviews are in [CodeReviews/Sprint5](../CodeReviews/Sprint5).

## What We Would Do Differently

For a project like this again, we would merge a playable version earlier and try a full level with the graphics, audio, and gameplay changes running together. On the board, we would update task status and remaining time as we go and set aside time for readability and maintainability reviews before the last few days. Getting things done sooner is also another adjustment to make in the future so we have extra leeway time.
