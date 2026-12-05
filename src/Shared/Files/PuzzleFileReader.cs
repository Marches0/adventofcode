namespace AdventOfCode2026.Shared.Files;

public static class PuzzleFileReader
{
    public static IEnumerable<int> ReadLines(string path)
    {
        return File.ReadAllLines(path)
            .Select(int.Parse);
    }
}