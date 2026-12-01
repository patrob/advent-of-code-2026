// Shared Advent of Code helpers. Pulled into each day with `#:include ../Utils/Aoc.cs`.
using System.Diagnostics;
using System.Numerics;
using System.Text.RegularExpressions;

public readonly record struct Point(int X, int Y)
{
    public static Point operator +(Point a, Point b) => new(a.X + b.X, a.Y + b.Y);
    public static Point operator -(Point a, Point b) => new(a.X - b.X, a.Y - b.Y);
    public static Point operator *(Point a, int k) => new(a.X * k, a.Y * k);

    public static readonly Point Up = new(0, -1), Down = new(0, 1), Left = new(-1, 0), Right = new(1, 0);
    public static readonly Point[] Dirs4 = [Up, Right, Down, Left];
    public static readonly Point[] Dirs8 = [Up, new(1, -1), Right, new(1, 1), Down, new(-1, 1), Left, new(-1, -1)];

    public int Manhattan(Point o) => Math.Abs(X - o.X) + Math.Abs(Y - o.Y);
    public double Euclidean(Point o) => Math.Sqrt(Math.Pow(X - o.X, 2) + Math.Pow(Y - o.Y, 2));
    public IEnumerable<Point> Neighbors(bool diagonal = false) { var self = this; return (diagonal ? Dirs8 : Dirs4).Select(d => self + d); }
}

public readonly record struct Point3(long X, long Y, long Z)
{
    public long Manhattan(Point3 o) => Math.Abs(X - o.X) + Math.Abs(Y - o.Y) + Math.Abs(Z - o.Z);
    public double Euclidean(Point3 o) => Math.Sqrt(Math.Pow(X - o.X, 2) + Math.Pow(Y - o.Y, 2) + Math.Pow(Z - o.Z, 2));
}

public static class Parse
{
    public static string[] Lines(string input) =>
        input.ReplaceLineEndings("\n").Trim('\n').Split('\n');

    public static string[] Sections(string input) =>
        input.ReplaceLineEndings("\n").Trim('\n').Split("\n\n");

    /// All integers (including negatives) found in the text.
    public static long[] Longs(string text) =>
        Regex.Matches(text, @"-?\d+").Select(m => long.Parse(m.Value)).ToArray();

    public static int[] Ints(string text) =>
        Regex.Matches(text, @"-?\d+").Select(m => int.Parse(m.Value)).ToArray();

    public static char[][] Grid(string input) =>
        Lines(input).Select(l => l.ToCharArray()).ToArray();

    public static T[][] Grid<T>(string input, Func<char, T> map) =>
        Lines(input).Select(l => l.Select(map).ToArray()).ToArray();

    public static int[][] DigitGrid(string input) => Grid(input, c => c - '0');

    public static string[][] Delimited(string input, string delimiter = ",") =>
        Lines(input).Select(l => l.Split(delimiter, StringSplitOptions.TrimEntries)).ToArray();

    /// "3-7" -> (3, 7)
    public static (long Start, long End) Range(string text)
    {
        var parts = text.Split('-');
        return (long.Parse(parts[0]), long.Parse(parts[1]));
    }
}

public static class GridExt
{
    public static bool InBounds<T>(this T[][] grid, Point p) =>
        p.Y >= 0 && p.Y < grid.Length && p.X >= 0 && p.X < grid[p.Y].Length;

    public static T At<T>(this T[][] grid, Point p) => grid[p.Y][p.X];

    public static IEnumerable<Point> Points<T>(this T[][] grid)
    {
        for (var y = 0; y < grid.Length; y++)
            for (var x = 0; x < grid[y].Length; x++)
                yield return new(x, y);
    }

    public static IEnumerable<Point> NeighborsIn<T>(this T[][] grid, Point p, bool diagonal = false) =>
        p.Neighbors(diagonal).Where(grid.InBounds);

    public static T[][] Transpose<T>(this T[][] grid) =>
        Enumerable.Range(0, grid[0].Length).Select(x => grid.Select(row => row[x]).ToArray()).ToArray();

    public static void Print(this char[][] grid) =>
        Console.WriteLine(string.Join('\n', grid.Select(r => new string(r))));
}

public class DefaultDict<TKey, TValue>(Func<TValue> factory) : Dictionary<TKey, TValue> where TKey : notnull
{
    public new TValue this[TKey key]
    {
        get => TryGetValue(key, out var v) ? v : base[key] = factory();
        set => base[key] = value;
    }
}

public class Counter<T> : Dictionary<T, long> where T : notnull
{
    public Counter() { }
    public Counter(IEnumerable<T> items) { foreach (var i in items) Inc(i); }

    public new long this[T key]
    {
        get => TryGetValue(key, out var v) ? v : 0;
        set => base[key] = value;
    }

    public void Inc(T key, long amount = 1) => this[key] += amount;
    public IEnumerable<KeyValuePair<T, long>> MostCommon(int? n = null)
    {
        var sorted = this.OrderByDescending(kv => kv.Value);
        return n is { } k ? sorted.Take(k) : sorted;
    }
}

public static class Algo
{
    public static T Gcd<T>(T a, T b) where T : INumber<T>
    {
        while (b != T.Zero) (a, b) = (b, a % b);
        return T.Abs(a);
    }

    public static T Lcm<T>(T a, T b) where T : INumber<T> => a / Gcd(a, b) * b;

    public static long Product(this IEnumerable<long> xs) => xs.Aggregate(1L, (a, b) => a * b);

    public static IEnumerable<T[]> Permutations<T>(IReadOnlyList<T> items)
    {
        if (items.Count <= 1) { yield return items.ToArray(); yield break; }
        for (var i = 0; i < items.Count; i++)
        {
            var rest = items.Where((_, j) => j != i).ToArray();
            foreach (var p in Permutations(rest)) yield return [items[i], .. p];
        }
    }

    public static IEnumerable<T[]> Combinations<T>(IReadOnlyList<T> items, int size, int start = 0)
    {
        if (size == 0) { yield return []; yield break; }
        for (var i = start; i <= items.Count - size; i++)
            foreach (var c in Combinations(items, size - 1, i + 1)) yield return [items[i], .. c];
    }

    public static Func<TArg, TResult> Memoize<TArg, TResult>(Func<TArg, TResult> fn) where TArg : notnull
    {
        var cache = new Dictionary<TArg, TResult>();
        return arg => cache.TryGetValue(arg, out var r) ? r : cache[arg] = fn(arg);
    }

    /// Shortest distances from start over unweighted edges.
    public static Dictionary<T, int> Bfs<T>(T start, Func<T, IEnumerable<T>> next) where T : notnull
    {
        var dist = new Dictionary<T, int> { [start] = 0 };
        var q = new Queue<T>([start]);
        while (q.TryDequeue(out var cur))
            foreach (var n in next(cur))
                if (dist.TryAdd(n, dist[cur] + 1)) q.Enqueue(n);
        return dist;
    }

    /// Shortest distances from start over weighted edges (non-negative).
    public static Dictionary<T, long> Dijkstra<T>(T start, Func<T, IEnumerable<(T Node, long Cost)>> next) where T : notnull
    {
        var dist = new Dictionary<T, long> { [start] = 0 };
        var pq = new PriorityQueue<T, long>([(start, 0L)]);
        while (pq.TryDequeue(out var cur, out var d))
        {
            if (d > dist[cur]) continue;
            foreach (var (n, c) in next(cur))
                if (!dist.TryGetValue(n, out var old) || d + c < old)
                    pq.Enqueue(n, dist[n] = d + c);
        }
        return dist;
    }
}

public static class Aoc
{
    static int _failures;

    /// Reads input.txt next to the day's .cs file (pass [CallerFilePath] implicitly).
    public static string Input(string file = "input.txt",
        [System.Runtime.CompilerServices.CallerFilePath] string caller = "")
    {
        var path = Path.Combine(Path.GetDirectoryName(caller)!, file);
        return File.Exists(path) ? File.ReadAllText(path) : "";
    }

    /// Assert an example answer. Prints ✅/❌ and keeps going.
    public static void Check(string name, object? actual, object? expected)
    {
        var ok = Equals(actual?.ToString(), expected?.ToString());
        if (!ok) _failures++;
        Console.WriteLine($"{(ok ? "✅" : "❌")} {name}: {actual}{(ok ? "" : $" (expected {expected})")}");
    }

    /// Run a part against the real input with timing.
    public static void Run(string name, Func<string, object> part, string input)
    {
        if (string.IsNullOrWhiteSpace(input)) { Console.WriteLine($"⏭️  {name}: no input.txt yet"); return; }
        var sw = Stopwatch.StartNew();
        var result = part(input);
        Console.WriteLine($"⭐ {name}: {result}  ({sw.Elapsed.TotalMilliseconds:F1} ms)");
    }

    public static int ExitCode => _failures == 0 ? 0 : 1;
}
