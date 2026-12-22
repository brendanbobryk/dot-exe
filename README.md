# DOT EXE 🥷⏱️

Race across rooftops, dodge sentries, and breach the firewall in this pixel art platformer for iPhone!\
DOT EXE is a speedrunning game built with MonoGame and C#. Is it faster to fight for a shield or jump over a laser?

![The Ninja blocks a laser, clears a gap, and slides under a shutter in Firewall](Docs/firewall.gif)

## Features

- Race through Rooftop Relay, Foundry, Firewall, Bypass, and Stack Trace
- Play as the Ninja, Spellcaster, or Ranger
- Slide under shutters, kick off walls, and pull yourself onto ledges
- Break crates or defeat sentries to pick up Shield.exe
- Unlock a light trail and an alternate ability for each class
- Track personal bests down to the millisecond
- Race a ghost of your best run or compare checkpoint times on their own

![The Ninja, Spellcaster, and Ranger sprint side by side at sunset](Docs/classes.gif)

[Class animations](Docs/classes.md) · [Development milestones](Docs/milestones.md)

## Technologies Used

- MonoGame (DesktopGL and iOS)
- C# and .NET 10
- Custom pixel art, sound effects, and original music

## C# Example – Comparing Speedrun Times

In [two recorded runs through Firewall](Docs/firewall.md), the combat route finished **0.725 seconds** ahead of the dodge route. This [C# console app](SplitComparison/Program.cs) prints the time difference at each checkpoint so you can see where the lead grew.

The game’s source code is private. These commands run the standalone comparison and require the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```sh
git clone https://github.com/brendanbobryk/dot-exe.git
cd dot-exe
dotnet run --project SplitComparison
```

## License

© 2026 Brendan Bobryk. All rights reserved. See the [copyright notice](LICENSE).
