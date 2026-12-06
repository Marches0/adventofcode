namespace AdventOfCode2026._6;

public static class LightCoordinateFinder
{
    public static LightCoordinate FindCoordinate(
        List<Light> lights,
        LightCoordinate light1,
        LightCoordinate light2,
        LightCoordinate light3,
        int targetId)
    {
        List<LightSide> sides = GetSides(lights);
        List<LightCoordinate> knownLights = [light1, light2, light3]; 
        
        // For each side, find the path that each known light takes to it
        // We can tell the coordinate used to move towards that side by considering
        // the length of the paths and how the coords change
        // The shortest path should have the smallest change, middle medium change, longest longest
        // We need this for each side so it works out
        var sideDistances = sides
            .Select(s => new
            {
                Side = s,
                Distances = knownLights
                    .Select(l => new
                    {
                        Light = l,
                        Distance = l.Light.FindShortestPathTo(s.Contains, static _ => true).Count
                    })
                    .OrderBy(x => x.Distance)
                    .ToList()
            })
            .ToList();

        
        // for the example, hardcode it because it's ambiguous
        /*     20  21  22    <-- C2
         *      4--9--2  10  <-- C1 Low
                |  |  |
                1--6--5  11
                |  |  |
                3--8--7  12  <-- C1 High
                          ^-- C1
         *      ^     ^
         *      |     | C2 High
         *      C2 Low
         */
        List<LightSideAffinity> affinities = [
            /*new(sides.First(s => s.Lights.Any(l => l.Id == 9)), CoordinateAffinity.C1Low),
            new(sides.First(s => s.Lights.Any(l => l.Id == 8)), CoordinateAffinity.C1High),
            new(sides.First(s => s.Lights.Any(l => l.Id == 1)), CoordinateAffinity.C2Low),
            new(sides.First(s => s.Lights.Any(l => l.Id == 5)), CoordinateAffinity.C2High),*/
        ];
        
        // Mark each side as either C1 or C2, and high or low
        foreach (var s in sideDistances)
        {
            // Compare the order of the light's coordinates in each possible orientation,
            // and see which one matches the order of their distances to this side
            List<SortPossibility> possibilities = [
                new(CoordinateAffinity.C1High, [.. knownLights.OrderByDescending(l => l.C1)]),
                new(CoordinateAffinity.C1Low,  [.. knownLights.OrderBy          (l => l.C1)]),
                new(CoordinateAffinity.C2High, [.. knownLights.OrderByDescending(l => l.C2)]),
                new(CoordinateAffinity.C2Low,  [.. knownLights.OrderBy          (l => l.C2)])
            ];
            
            // the example fucks some of these because they have multiple known lights on the same side,
            // but the real doesn't so let's tank it and pray.
            SortPossibility match = possibilities.First(p => p.Lights.SequenceEqual(s.Distances.Select(d => d.Light)));
            affinities.Add(new LightSideAffinity(s.Side, match.Affinity));
        }
        
        // Find the distance to a known coordinate, in terms of this coordinate system
        // and then just apply it to that known coordinate to find that thing
        (int dC1, int dC2) distance = GetCoordinateDistance(light1.Light, targetId, affinities);
        return new LightCoordinate(
            lights.First(l => l.Id == targetId),
            light1.C1 + distance.dC1,
            light1.C2 + distance.dC2
        );
    }

    private static (int dC1, int dC2) GetCoordinateDistance(
        Light source,
        int targetId,
        List<LightSideAffinity> affinities)
    {
        // Find the path from a known coord to the target.
        // For each step in the path, figure out what direction we moved in, according to coordinate
        // affinity - so moving towards the C2 high side means the C2 offset increases by 1
        List<Light> path = source.FindShortestPathTo(l => l.Id == targetId, static _ => true);
        int dC1 = 0, dC2 = 0;

        Light lastStep = source;
        foreach (Light step in path)
        {
            CoordinateAffinity direction = GetMovedAffinityDirection(lastStep, step, affinities);
            lastStep = step;

            switch (direction)
            {
                case CoordinateAffinity.C1High:
                    dC1++;
                    break;
                case CoordinateAffinity.C1Low:
                    dC1--;
                    break;
                case CoordinateAffinity.C2High:
                    dC2++;
                    break;
                case CoordinateAffinity.C2Low:
                    dC2--;
                    break;
            }
        }
        
        return (dC1, dC2);
    }

    private static CoordinateAffinity GetMovedAffinityDirection(Light previous, Light current, List<LightSideAffinity> affinities)
    {
        // Find the old and new distance between each side
        // The one which has gone down is the direction we moved in
        // and thus the affinity direction we went
        var oldDistances = affinities
            .Select(a => new
            {
                PreviousDistance = a.Side.GetDistanceFrom(previous),
                CurrentDistance = a.Side.GetDistanceFrom(current),
                Affinity = a
            })
            .ToList();

        return oldDistances.Single(d => d.CurrentDistance < d.PreviousDistance).Affinity.Affinity;
    }
    
    private static List<LightSide> GetSides(List<Light> lights)
    {
        Light start = lights.First(l => l.IsVertex);

        HashSet<int> exploredPerimeter = [];
        List<LightSide> sides = [];
        
        for (int i = 0; i < 4; i++)
        {
            List<Light> path = start.FindShortestPathTo(
                l => l.IsVertex && l != start,
                l => !l.IsInner && !exploredPerimeter.Contains(l.Id)
            );
            
            LightSide ls = new([start, ..path]);
            sides.Add(ls);
            
            // Exclude already searched points so we don't backtrack
            exploredPerimeter = [.. exploredPerimeter, .. ls.Lights.Where(l => l.IsEdge).Select(l => l.Id) ];
            start = ls.Lights.Last();
        }

        return sides;
    }
}

public record LightCoordinate(Light Light, int C1, int C2);

public record LightSide(List<Light> Lights)
{
    public bool Contains(Light light) => Lights.Contains(light);

    public int GetDistanceFrom(Light light) => light.FindShortestPathTo(
        l => Lights.Any(lightSide => lightSide == l),
        static _ => true
    ).Count;
    
    public override string ToString() => string.Join(", ", Lights.Select(l => l.Id));
}

public record LightSideAffinity(LightSide Side, CoordinateAffinity Affinity);

public record SortPossibility(CoordinateAffinity Affinity, List<LightCoordinate> Lights);

public enum CoordinateAffinity
{
    C1High = 1,
    C1Low = 2,
    C2High = 3,
    C2Low = 4,
}