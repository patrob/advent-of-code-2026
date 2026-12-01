# Advent of Code 2026

C# solutions for [Advent of Code 2026](https://adventofcode.com/2026), written as .NET file-based apps — just `.cs` files, no `.csproj`, no build step.

Requires .NET 10+ SDK.

## Workflow

```bash
./new-day 3     # creates day03/day03.cs + day03/input.txt
./run 3         # same as: dotnet run day03/day03.cs
```

1. `./new-day N`
2. Paste the puzzle example into the `example` string and set the expected answers in the `Aoc.Check(...)` calls
3. Implement `Part1` / `Part2` until the examples pass ✅
4. Paste your puzzle input into `dayNN/input.txt`
5. `./run N` — prints example checks, then ⭐ answers with timings

The exit code is non-zero if any example check fails.

## Layout

```
Utils/Aoc.cs        # shared helpers, pulled in with `#:include ../Utils/Aoc.cs`
scripts/template.cs # template used by ./new-day
dayNN/dayNN.cs      # solution (top-level statements + static Part1/Part2)
dayNN/input.txt     # puzzle input
```

## Helpers (`Utils/Aoc.cs`)

- **Parse** — `Lines`, `Sections`, `Ints`/`Longs` (all numbers in text), `Grid`, `DigitGrid`, `Delimited`, `Range`
- **Point / Point3** — `+ - *`, `Dirs4`/`Dirs8`, `Manhattan`, `Euclidean`, `Neighbors`
- **GridExt** — `InBounds`, `At`, `Points`, `NeighborsIn`, `Transpose`, `Print`
- **DefaultDict / Counter** — dictionaries with defaults; `Counter.Inc`, `Counter.MostCommon`
- **Algo** — `Gcd`, `Lcm`, `Product`, `Permutations`, `Combinations`, `Memoize`, `Bfs`, `Dijkstra`
- **Aoc** — `Input()`, `Check()`, `Run()` (timed)

Need a NuGet package in one day? Add `#:package Name@Version` at the top of that file.
