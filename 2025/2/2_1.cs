#!/usr/bin/dotnet run
using static System.Console;


var ranges = File.ReadAllText("file.txt")
    .Split(',');


var part1 = Part1(ranges);
var part2 = Part2(ranges);


WriteLine($"Sum of Part1 invalids: {part1}");
WriteLine($"Sum of Part2 invalids: {part2}");





static long Part1(IEnumerable<string> ranges)
{
    long valid = 0L, invalid = 0L;
    long sum = 0L;

    foreach (var range in ranges)
    {
        var parts = range.Split('-');

        var start = long.Parse(parts[0]);
        var end = long.Parse(parts[1]);

        for (long i = start; i <= end; i++)
        {
            var str = i.ToString();

            if (str.Length % 2 != 0)
            {
                valid++;
                continue;
            }

            var a = str.AsSpan()[..(str.Length / 2)];
            var b = str.AsSpan()[(str.Length / 2)..];


            if (MemoryExtensions.Equals(a, b, StringComparison.Ordinal))
            {
                invalid++;
                sum += i;
            }
            else
            {
                valid++;
            }
        }
    }
    return sum;
}


static long Part2(IEnumerable<string> ranges)
{
    long valid = 0L, invalid = 0L;
    long sum = 0L;

    foreach (var range in ranges)
    {
        var parts = range.Split('-');

        var start = long.Parse(parts[0]);
        var end = long.Parse(parts[1]);

        for (long i = start; i <= end; i++)
        {
            var str = i.ToString();

            for(int j = 1; j <= str.Length; j++)
            {
                var a = str.AsSpan()[..j];
            }
        }
    }
    return sum;
}

