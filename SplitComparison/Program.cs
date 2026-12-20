using System.Globalization;

const string usage = "Usage: dotnet run --project SplitComparison -- [path-to-splits.tsv]";
if (args is ["--help"] or ["-h"])
{
    Console.WriteLine(usage);
    return 0;
}
if (args.Length > 1)
{
    Console.Error.WriteLine(usage);
    return 2;
}

var path = args.Length == 0 ? Path.Combine(AppContext.BaseDirectory, "firewall.tsv") : args[0];
try
{
    var (first, second, splits) = ReadSplits(path);
    Console.WriteLine($"{"Checkpoint",-14} {first,10} {second,10} {"Section",10} {"Gap",10}");
    long previousGap = 0;
    foreach (var split in splits)
    {
        var gap = split.Second - split.First;
        Console.WriteLine($"{split.Name,-14} {Seconds(split.First),10} {Seconds(split.Second),10} " +
                          $"{Delta(gap - previousGap),10} {Delta(gap),10}");
        previousGap = gap;
    }

    Console.WriteLine();
    Console.WriteLine(previousGap == 0 ? "Tied at the finish." :
        $"{(previousGap < 0 ? second : first)} finished {Seconds(Math.Abs(previousGap))} s ahead.");
    return 0;
}
catch (Exception error) when (error is IOException or UnauthorizedAccessException or
                              InvalidDataException or ArgumentException or NotSupportedException)
{
    Console.Error.WriteLine(error.Message);
    return 1;
}

// Each simulation step lasts 1/120 second. Round only after comparing the runs.
static string Seconds(long ticks) => (ticks / 120m).ToString("0.000", CultureInfo.InvariantCulture);
static string Delta(long ticks) => (ticks > 0 ? "+" : "") + Seconds(ticks);

static (string First, string Second, List<Split> Splits) ReadSplits(string path)
{
    using var file = File.OpenText(path);
    var header = file.ReadLine()?.Split('\t', StringSplitOptions.TrimEntries);
    if (header is not ["Checkpoint", var first, var second] ||
        first.Length == 0 || second.Length == 0 || first == second)
        throw new InvalidDataException("Expected Checkpoint and two distinct run names, separated by tabs.");

    var splits = new List<Split>();
    var names = new HashSet<string>();
    while (file.ReadLine() is string line)
    {
        var fields = line.Split('\t', StringSplitOptions.TrimEntries);
        if (fields.Length != 3 || fields[0].Length == 0 || !names.Add(fields[0]) ||
            !int.TryParse(fields[1], NumberStyles.None, CultureInfo.InvariantCulture, out int a) ||
            !int.TryParse(fields[2], NumberStyles.None, CultureInfo.InvariantCulture, out int b) ||
            a <= 0 || b <= 0 || (splits.Count > 0 && (a <= splits[^1].First || b <= splits[^1].Second)))
            throw new InvalidDataException($"Line {splits.Count + 2} needs a unique label and two increasing tick counts.");

        splits.Add(new Split(fields[0], a, b));
    }
    if (splits.Count == 0)
        throw new InvalidDataException("Add at least one row for the finish.");
    return (first, second, splits);
}

readonly record struct Split(string Name, int First, int Second);
