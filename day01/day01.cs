#!/usr/bin/env dotnet
#:include ../Utils/Aoc.cs
// Day 01: https://adventofcode.com/2026/day/1
// Run: dotnet run day01/day01.cs   (or: ./run 1)

const string example = """
57
57
55
57
76
78
57
45
43
78
43
76
43
78
57
45
57
76
43
43
76
""";

Aoc.Check("Part 1 example", Part1(example), 186276);
Aoc.Check("Part 2 example", Part2(example), 193050);

var input = Aoc.Input();
Aoc.Run("Part 1", Part1, input);
Aoc.Run("Part 2", Part2, input);
return Aoc.ExitCode;



static object Part1(string input)
{
    var lines = Parse.Lines(input);
    var numbers = lines.Select(int.Parse);
    var result = Day1Helper.GetCounts(numbers)
        .OrderByDescending(n => n.Item2)
        .Select(n => n.Item1)
        .Take(3)
        .Aggregate((n1, n2) => n1 * n2);
    return result;
}

static object Part2(string input)
{
    var lines = Parse.Lines(input);
    var numbers = lines.Select(int.Parse);
    var result = Day1Helper.GetCounts(numbers)
        .OrderBy(n => n.Item2)
        .Select(n => n.Item1)
        .Take(3)
        .Aggregate((n1, n2) => n1 * n2);
    return result;
}

static class Day1Helper {
    public static IEnumerable<(int,int)> GetCounts(IEnumerable<int> ids) => ids
            .Select<int, (int, int)>(n1 => (n1, ids.Count(n2 => n2 == n1)))
            .Distinct();
}