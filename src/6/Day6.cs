namespace AdventOfCode2026._6;

public static class Day6
{
    public static int Solve(string path)
    {
        List<LightDescription> descriptions = [.. LightDescriptionReader.Read(path)];
        List<Light> lights = LightCreator.Create(descriptions);

        Light middle = FindMiddle(lights);
        
        return middle.Id;
    }

    private static Light FindMiddle(List<Light> lights)
    {
        // Edge lights have 2 connections
        // Perimeter lights 3
        // Inner lights 4
        // It's a square. Area = num lights.
        // To have a single centre point, it must have an odd length/width
        // so just /2 to get how far we need to traverse
        // This doesn't work because we don't have a directionality apart from "on the perimeter"
        // and "in the middle"
        /*int area = lights.Count;
        int widthHeight = (int)Math.Sqrt(area);
        int traverse = widthHeight / 2;*/

        // We want to specifically travel towards the middle, but we have to be able to
        // map out our path.
        // First layer (perimeter) - everything has 2 or 3 connections
        // Next layer - it has 1 or more connections to the previous layer and hasn't been seen yet
        // etc
        List<Light> currentLayer = lights
            .Where(l => l.Connections.Count is 2 or 3)
            .ToList();

        HashSet<int> exploredLights = currentLayer.Select(p => p.Id).ToHashSet();

        while (currentLayer.Count > 1)
        {
            currentLayer = GetNextLayer();
            exploredLights = [ ..exploredLights, ..currentLayer.Select(l => l.Id) ];
        }

        return currentLayer.First();
        
        List<Light> GetNextLayer()
        {
            return currentLayer
                .SelectMany(l => l.Connections)
                .Where(c => !exploredLights.Contains(c.Id) && currentLayer.Any(l => l.IsConnectedTo(c)))
                .DistinctBy(l => l.Id)
                .ToList();
        }
    }
}