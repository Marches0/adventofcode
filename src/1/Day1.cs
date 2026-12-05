using AdventOfCode2026.Shared.Files;

namespace AdventOfCode2026._1;

public static class Day1
{
    public static int Solve(string path, bool mostCommon)
    {
        IEnumerable<int> numbers = PuzzleFileReader.ReadLines(path);

        var order = numbers
            .GroupBy(n => n)
            .Select(n => (Number: n.Key, Count: n.Count()));

        order = mostCommon
            ? order.OrderByDescending(x => x.Count)
            : order.OrderBy(x => x.Count);
        
        var top3 = order
            .Take(3);

        return top3.Aggregate(1, (total, next) => total * next.Number);
    }
}