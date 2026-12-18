# DOT EXE

A precision platformer for iPhone. Run across a neon skyline, scale walls, and cut through drones on the way to the exit gate. The clock stops when you cross the gate.

![DOT EXE. The runner starts beneath the setting sun in Rooftop Relay.](Docs/rooftop-relay.png)

**First prototype · Rooftop Relay**

Unity 6.3 LTS · C# · Landscape · Single player · Offline

The first course has 18 rooftops, eight drones, and a local personal best. The image above is an offline render from the game's drawing code. Unity Editor import and physical iPhone playtesting are still pending.

## Play in Unity

1. Install Unity **6000.3.31f1** through [Unity Hub](https://unity.com/download). For device builds on a Mac, include **iOS Build Support**.
2. In Hub, choose **Add → Add project from disk** and select the repository root. Allow time for the first package import.
3. Open [RooftopRelay.unity](Assets/DotExe/Scenes/RooftopRelay.unity) in the Project window. Press **Play** and select a landscape Game view. The scene creates its camera and sprites when Play begins.
4. Press **Space** to start. Let the first wall carry you up, then jump near the right edge of the next roof.

| Action | Touch | Keyboard |
| --- | --- | --- |
| Start, resume or retry | Tap the prompt | Space or Enter |
| Reverse direction | Turn | A or ← |
| Jump or kick off a wall | Jump | Space or ↑ |
| Slash up close or throw ahead | Tap Strike | J |
| Aim a throw | Drag from Strike and release | Drag the on-screen button with the mouse |
| Pause | Pause icon | P or Esc |
| Restart immediately | Pause, then Restart | R |

Running into a wall spends stamina to climb. Jumping into one gives a short hold. Press Jump again to kick away or wait to climb. A drone hit costs one of three health points. Falling between roofs ends the run.

## Test on an iPhone

On a Mac with Xcode installed, open **File → Build Profiles** in Unity. Switch to iOS, confirm the scene list includes Rooftop Relay, and build into `Builds/iOS`. Open the generated Xcode project, select your signing team under **Signing & Capabilities**, choose your connected iPhone, then run. The prototype bundle ID can be changed in Player Settings if needed.

A free [Apple Account](https://developer.apple.com/support/compare-memberships/) supports local device testing with periodic re-signing. TestFlight and App Store distribution require a separate developer membership.

## Verify the route

With the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), run this from the repository root.

```sh
dotnet run --project Tests/RelayChecks.csproj --configuration Release
```

The checks replay ordinary jump and attack inputs through the same C# simulation as the game. The reference route finishes in **25.75 seconds** with eight drone kills and full health. Other checks cover simultaneous inputs, missed jumps, assisted aim, damage, pause, retry, and sprite bounds at two screen widths.

## Explore the code

- [Movement and timing](Docs/movement.md) walks through a jump from thumb press to landing.
- [Core](Assets/DotExe/Core) defines the course, movement, combat, and run state.
- [Art](Assets/DotExe/Art) draws the scene and HUD and generates short sound cues. [Sprite sheets](Assets/DotExe/Resources/Art) contain the original pixel art.
- [Runtime](Assets/DotExe/Runtime) connects the simulation to Unity input, pooled sprites, audio, and local storage.
- [Route](Tests/Route.cs) records the input positions used to check every gap.
