namespace AdventOfCode2026._7;

public static class Day7
{
    public static int Solve(string path)
    {
        ShovelMap map = ShovelMapLocationParser.GetLocations(File.ReadAllLines(path));

        AbsoluteLocation location = map.Locations.First(l => l.Name == "SHOVEL")
            .GetLocation(map);

        Console.WriteLine(location.Location);
        
        return 0;
    }
}