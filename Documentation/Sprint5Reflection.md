# Team Uno — Sprint 5 Reflection

Team size: 5

## Overall Progress

This sprint, we built the World 5 levels around Deep Fry and Troll Mario. We split up the graphics, audio, level traps, enemies, and items. The graphics and music change as the heat goes up. The levels use things like moving platforms, pipe traps, gravity changes, and flags that move away. We also added new enemy behavior and 5 troll pickups which are Goomba-colored mushroom, which looks like a Goomba but works as a regular mushroom power-up, blue swim mushroom which lets Mario swim on land for 10 seconds, decoy coin which hops away 3 times and then jumps behind Mario, the purple life-loss mushroom, which takes away 1 life, once per run, and finally the gray fire flower which slows Mario’s horizontal speed for 5 seconds.

## Burnup Chart and Task Progress

![Sprint 5 board burnup chart showing 19 completed issues and 10 open issues on December 8](images/sprint5-burnup-chart.jpeg)

The chart covers November 16th (which is when Sprint 4 ended) through December 8th. The board started with 3 completed issues and 26 open, which was after we discussed the features we wanted to implement and split them up, as well as the files we were each planning to refactor at that point. The completed count reached 7 on December 1st and stayed there until December 7th. On December 8th, it increased to 19, with 10 issues still open. A lot of progress was recorded on the last day, so again to reflect, updating the board as we go would make it easier to see how the sprint is going.

## What Worked Well

Splitting the work by which feature each person was responsible for helped us build and test things separately. The level selector made it easier to try a specific section without playing through the whole game first. Playtesting also helped us make smaller changes that mattered, like spacing out the pickups and making sure Mario could only grab the decoy coin after its last jump, as well as strategically choosing which enemies to include where, and if the "Deep Fried" graphics and motion was working successfully. Moving the pipe fade, enemy ledge checks, and shared projectile timing into smaller classes made those parts easier to follow.

## What Was Difficult

Graphics, audio, and movement all use the Deep Fry timer, so there was more to check once everything was combined. The camera and screen effects build up over time, the music switches tracks at each stage, and some levels change Mario's speed or gravity. We had to see how those changes felt while trying to land on platforms, use pipes, or avoid enemies.

## Code Quality and Testing

We used the .NET analyzers in the project and checked the build with the Deep Fry shader enabled. The final check on this checkout reported zero warnings and zero errors with the existing project suppressions. The build put all 66 level-data files into a fresh output folder without a manual copy. Code reviews are in `CodeReviews/Sprint5`.

## What We Can Do Next Sprint

We should get readability and maintainability reviews done earlier, and keep task statuses and estimates up to date so the chart shows our progress more clearly.
