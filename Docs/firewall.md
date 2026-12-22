# Two Routes Through Firewall

[Back to DOT EXE](../README.md)

Can fighting save time in a speedrun? In two automated runs through the same course, **the combat route finished 0.725 seconds ahead**. Both runs ended at full health.

| Route | Strategy | Finish |
| --- | --- | ---: |
| Dodge | Jump over obstacles and avoid every enemy without attacking | 44.650 s |
| Combat | Break containers and fight sentries to collect shields | 43.925 s |

Both routes reached the first checkpoint together. The largest gain came between checkpoints three and four, where the combat route saved 0.292 seconds. These runs show two ways to clear the course. A different set of jumps could change the result.

## How the comparison works

The [C# tool](../SplitComparison/Program.cs) reads [checkpoint times](../SplitComparison/firewall.tsv) from the v0.1.0 simulation. The simulation advances 120 times per second. Each class produced the same times on these two routes with its standard abilities.

- **Section** shows how much time the second run gained or lost since the previous checkpoint
- **Gap** shows how far ahead or behind the second run is overall
- Negative values mean the second run is faster

The tool subtracts the original tick counts before rounding to milliseconds. This keeps rounding errors from accumulating across sections.

## Compare your own runs

With the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) installed, run these commands from the repository root.

```sh
dotnet run --project SplitComparison
dotnet run --project SplitComparison -- SplitComparison/firewall.tsv
```

The first command uses the included data. To try your own comparison, copy the file and replace the path in the second command. Keep the three tab-separated columns, use distinct run names, and enter increasing cumulative tick counts. The last row marks the finish.
