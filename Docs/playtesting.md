# Playing DOT EXE

[Back to the project README](../README.md)

Open the repository root in [Unity Hub](https://unity.com/download) with Unity **6000.3.31f1**. Choose **Add → Add project from disk** and let Unity finish importing packages. In the Project window, double-click [RooftopRelay.unity](../Assets/DotExe/Scenes/RooftopRelay.unity). Select a landscape Game view and press **Play**. The scene creates its camera and sprites when Play starts.

## Rooftop Relay

![The ninja waits beneath the setting sun on the starting rooftop.](rooftop-relay.png)

Press **Space** to start. Run into the first wall to climb it, then jump near the right edge of the next roof. Cross 18 rooftops and dodge or destroy eight drones on the way to the exit gate. A drone hit costs one of three health points.

## Foundry

![The ninja runs up the east wall toward a diagonal jump marker.](foundry.png)

Press **Tab** on the title screen to switch courses. Climb 440 pixels through a steelworks, changing direction at each catwalk. Run up to a diagonal arrow and press **Jump** to kick away. In the last shaft, kick left and jump from the inner wall to reach the roof. A lower catwalk can save a mistimed jump.

Both previews use the game's drawing code outside Unity. The original Rooftop Relay prototype ran in the Windows Editor. The revised courses still need an Editor playtest and physical iPhone testing.

## Controls

| Action | Touch | Keyboard or mouse |
| --- | --- | --- |
| Start, resume or retry | Tap the prompt | Space or Enter |
| Switch courses on the title, pause or results screen | Tap the other course name | Tab |
| Reverse direction | Turn | A or ← |
| Jump or kick off a wall | Jump | Space or ↑ |
| Slash up close or throw ahead | Tap Strike | J |
| Aim a throw | Drag from Strike and release | Drag the on-screen button with the mouse |
| Pause | Pause icon | P or Esc |
| Restart immediately | Pause, then Restart | R |

Running into a wall triggers a short hop, then a climb that spends stamina. Jumping into one gives a brief hold. Press Jump again to kick away or wait to climb.

The clock stops at the exit gate. The courses save separate local best times. The faster version of Rooftop Relay saves to a new slot so earlier records stay intact.

## Test on an iPhone

On a Mac with Xcode installed, add **iOS Build Support** to the same Unity version. Open **File → Build Profiles**, switch to iOS, confirm that Rooftop Relay is in the scene list, and build into `Builds/iOS`. Open the generated Xcode project, select your team under **Signing & Capabilities**, choose your connected iPhone, and run. Change the prototype bundle ID in Player Settings if needed.

A free [Apple Account](https://developer.apple.com/support/compare-memberships/) supports local device testing with periodic re-signing. TestFlight and App Store distribution require a separate developer membership.

## Verify both routes

Install the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) and run this command from the repository root.

```sh
dotnet run --project Tests/RelayChecks.csproj --configuration Release
```

The [Rooftop Relay](../Tests/Route.cs) and [Foundry](../Tests/FoundryRoute.cs) checks replay ordinary jump and attack inputs through the same C# simulation as the game. The reference runs finish Rooftop Relay in **23.20 seconds** with eight drone kills and full health, and Foundry in **14.475 seconds** with four wall jumps. Other checks cover foot placement, stamina recovery, solid ceilings, simultaneous inputs, assisted aim and sprite bounds at two screen widths.

## Explore the code

- [Movement and timing](movement.md) follows a jump from thumb press to landing.
- [Core](../Assets/DotExe/Core/) defines the courses, movement, combat, and run state.
- [Art](../Assets/DotExe/Art/) draws the scene and HUD and generates sound cues. [Sprite sheets](../Assets/DotExe/Resources/Art/) contain the original pixel art.
- [Runtime](../Assets/DotExe/Runtime/) connects the simulation to Unity input, pooled sprites, audio, and local storage.
