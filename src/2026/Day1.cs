namespace AdventOfCode._2026;

internal class Day1 : Problem
{
    public override void Solve()
    {
        var result = Items
            .OrderByDescending(g => g.count)
            .Take(3)
            .Aggregate(1, (a, b) => a * b.key);

        Console.WriteLine(result);
    }

    public override void Solve2()
    {
        var result = Items
            .OrderBy(g => g.count)
            .Take(3)
            .Aggregate(1, (a, b) => a * b.key);

        Console.WriteLine(result);
    }

    private IEnumerable<(int key, int count)> Items => File.ReadAllLines(Input)
        .Select(int.Parse)
        .GroupBy(p => p)
        .Select(g => (g.Key, g.Count()));
}
