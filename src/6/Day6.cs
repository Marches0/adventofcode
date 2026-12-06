namespace AdventOfCode2026._6;

public static class Day6
{
    public static int Solve(string path)
    {
        List<LightDescription> descriptions = [.. LightDescriptionReader.Read(path)];
        List<Light> lights = LightCreator.Create(descriptions);

        Light middle = MiddleLightFinder.Find(lights);
        
        return middle.Id;
    }
}