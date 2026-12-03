#!/usr/bin/env dotnet
#:include ../Utils/Aoc.cs
// Day 03: https://adventofcode.com/2026/day/3
// Run: dotnet run day03/day03.cs   (or: ./run 3)

const string example = """

""";

Aoc.Check("Part 1 example", Part1(example), 0);
Aoc.Check("Part 2 example", Part2(example), 0);

var input = Aoc.Input();
Aoc.Run("Part 1", Part1, input);
Aoc.Run("Part 2", Part2, input);
return Aoc.ExitCode;

static object Part1(string input)
{
    var lines = Parse.Lines(input);
    return 0;
}

static object Part2(string input)
{
    var lines = Parse.Lines(input);
    return 0;
}
