namespace AdventOfCode2026._6;

public static class Day6
{
    public static int Solve(string path)
    {
        List<LightDescription> descriptions = [.. LightDescriptionReader.Read(path)];
        List<Light> lights = LightCreator.Create(descriptions);
        
        var result = LightCoordinateFinder.FindCoordinate(
            lights,
            new LightCoordinate(lights.First(l => l.Id == 1), 47, 30),
            new LightCoordinate(lights.First(l => l.Id == 2), 29, 59),
            new LightCoordinate(lights.First(l => l.Id == 3), 56, 35),
            2026
        );

        Console.WriteLine(result);
        return 0;
    }

    private static int Part1(List<Light> lights)
    {
        return MiddleLightFinder.Find(lights).Id;
    }
}