#!/usr/bin/env dotnet
#:include ../Utils/Aoc.cs
// Day 02: https://adventofcode.com/2026/day/2
// Run: dotnet run day02/day02.cs   (or: ./run 2)

string[] examples = [
"obbvb",
"roygbv",
"vbgyor",
"vvvvvv"
];

string[] examples2 = [
    "rybryb",
    "vrvbvg",
    "groovyyoyo",
    "roygbvroygbvroygbv"
];

Aoc.Check("Part 1 example a", Part1(examples[0]), 16);
Aoc.Check("Part 1 example b", Part1(examples[1]), 11);
Aoc.Check("Part 1 example c", Part1(examples[2]), 30);
Aoc.Check("Part 1 example d", Part1(examples[3]), 35);
Aoc.Check("Part 2 example a", Part2(examples2[0]), 32);
Aoc.Check("Part 2 example b", Part2(examples2[1]), 33);
Aoc.Check("Part 2 example c", Part2(examples2[2]), 55);
Aoc.Check("Part 2 example d", Part2(examples2[3]), 103);

var input = Aoc.Input();
Aoc.Run("Part 1", Part1, input);
Aoc.Run("Part 2", Part2, input);
return Aoc.ExitCode;

static object Part1(string input)
{
    var waypointBase = "roygbv".ToCharArray();
    var getWaypoint = (int index) => waypointBase[index % waypointBase.Length];
    var getDistance = (char initial, char instruction) =>
    {
        if (initial == instruction) return waypointBase.Length;
        var dist = waypointBase.IndexOf(instruction) - waypointBase.IndexOf(initial);
        return dist > 0 ? dist : waypointBase.Length + dist;
    };
    var instructions = Parse.Lines(input)[0].ToCharArray();
    var currentIndex = 0;
    var currentWaypoint = waypointBase[0];
    for (var i = 0; i < instructions.Length; i++)
    {
        var distance = getDistance(currentWaypoint, instructions[i]);
        currentIndex += distance;
        currentWaypoint = getWaypoint(currentIndex);
    }

    return currentIndex;
}

static object Part2(string input)
{
    var waypointBase = "roygbv".ToCharArray();
    var getWaypoint = (int index) => waypointBase[index % waypointBase.Length];
    var getDistance = (char initial, char instruction) =>
    {
        if (initial == instruction) return waypointBase.Length;
        var dist = waypointBase.IndexOf(instruction) - waypointBase.IndexOf(initial);
        return dist > 0 ? dist : waypointBase.Length + dist;
    };
    var getTotalDistance = (char[] instructions) =>
    {
        var currentIndex = 0;
        var currentWaypoint = waypointBase[0];
        for (var i = 0; i < instructions.Length; i++)
        {
            var distance = getDistance(currentWaypoint, instructions[i]);
            currentIndex += distance;
            currentWaypoint = getWaypoint(currentIndex);
        }
        return currentIndex;
    };
    var instructions = Parse.Lines(input)[0].ToArray();
    var popInstructions = instructions.ToList();
    var result = 0;
    var optimizedInstructions = new List<char>();
    var waypoint = 0;

    while(popInstructions.Count > 0)
    {
        var matrix = popInstructions.Select((instr, index) => (instr, distance: getDistance(getWaypoint(waypoint), instr), index));
        var max = matrix.First((item) => item.Item2 == matrix.Max(p => p.Item2));
        
        result += max.distance;
        waypoint += max.distance;

        popInstructions.RemoveAt(max.index);
        optimizedInstructions.Add(max.instr);
    }

    return result;
}
