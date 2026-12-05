#!/usr/bin/env -S dotnet --
using System.Runtime.InteropServices;
using static System.Console;

var map = new Dictionary<int, int>();

await foreach (var line in File.ReadLinesAsync("./input.txt"))
{
    var x = int.Parse(line);

    if (map.ContainsKey(x))
    {
        map[x]++;
    }
    else
    {
        map[x] = 1;
    }
}

var mostCommonProduct = map.OrderByDescending(x => x.Value)
    .Take(3)
    .Select(x => x.Key)
    .Aggregate(1, (acc, x) => acc * x);


var leastCommonProduct = map.OrderBy(x => x.Value)
    .Take(3)
    .Select(x => x.Key)
    .Aggregate(1, (acc, x) => acc * x);

WriteLine($"Most Common: {mostCommonProduct}");
WriteLine($"Least Common: {leastCommonProduct}");
