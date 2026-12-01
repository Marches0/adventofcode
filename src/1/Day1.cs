using Shared.Files;

namespace AdventOfCode2026._1;

public static class Day1
{
    public static int Solve(string path)
    {
        IEnumerable<int> numbers = PuzzleFileReader.ReadLines(path);
        var top3 = numbers
            .GroupBy(n => n)
            .Select(n => (Number: n.Key, Count: n.Count()))
            .OrderByDescending(x => x.Count)
            .Take(3);

        return top3.Aggregate(1, (total, next) => total * next.Number);
    }
}