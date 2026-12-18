# How a jump works

The ninja runs automatically. The interesting choice at a wall is whether to let the climb carry you up, jump early to clear the lip, or kick away to reverse direction.

## From touch to takeoff

1. [RelayInput](../Assets/DotExe/Runtime/RelayInput.cs) maps screen touches into the same coordinates as the buttons. It keeps the ID of the finger aiming a throw so a second finger can jump at the same time.
2. [RelayGame](../Assets/DotExe/Runtime/RelayGame.cs) collects elapsed time and advances the simulation in steps of 1/120 second. At 60 rendered frames per second, most frames advance two steps. A button press is consumed once.
3. [Runner](../Assets/DotExe/Core/Runner.cs) checks ground, wall contact and the short period after leaving an edge. If takeoff is possible, it sets vertical speed. Otherwise the press stays buffered briefly in case the runner is about to land.
4. [Run](../Assets/DotExe/Core/Run.cs) advances drones, projectiles and the timer, then reports sound cues. [Stage](../Assets/DotExe/Art/Stage.cs) chooses a pose and converts world height into a position on the screen.

## Wall running

The last 15 pixels before a climb take about a tenth of a second. During that approach the ninja hops 10 pixels up. A turn cancels the hop, and a manual jump still gets the normal takeoff and wall hold.

[Ninja.cs](../Assets/DotExe/Art/Ninja.cs) selects the wall poses by distance traveled. Each planted boot moves five pixels down the sprite sheet from one frame to the next as the ninja climbs five pixels up the wall. The two motions cancel out at the sole. [FrameChecks](../Tests/FrameChecks.cs) checks that the supporting foot stays at the same world height until the next stride.

## Current tuning

| Setting | Value | What to look for |
| --- | ---: | --- |
| Run speed | 144 px/s | Enough time to read the next landing |
| Climb speed | 104 px/s | A jump can save time over a long climb |
| Wall hold | 140 ms | Time to press Jump again without feeling stuck |
| Coyote time | 75 ms | A slightly late press still clears the edge |
| Jump buffer | 100 ms | Pressing just before landing starts the next jump |
| Aim correction | About 20° | A close miss can connect, but aiming away still misses |
| Health | 3 hits | A mistake costs health while a missed roof ends the attempt |

A full jump on level ground covers about 112 pixels. The first gap is 48 pixels. Try changing the second entry in `JumpAt` in [Route.cs](../Tests/Route.cs), then run the checks after each change. These are the outcomes from the faster run.

| Takeoff mark | What happens | Finish time |
| ---: | --- | ---: |
| 355 | Clears the gap and lands on the roof | 23.20 s |
| 310 | Catches the far wall, holds and climbs | 23.38 s |
| 305 | Falls below the lip before reaching the wall | Run ends |

Restore 355 after trying the earlier jumps. The wall catch gives a player who mistimes a jump a chance to recover, while a clean landing rewards precision.

## First phone playtest

Start by running into the first wall. Retry and jump just before contact. Try kicking away during the hold, then reversing in the air. Repeat while aiming a throw with the other thumb. Record any missed presses, whether a thumb covers the next landing, and whether an assisted throw picks the intended drone. These observations will guide the next tuning pass.
