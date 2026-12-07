using System.Diagnostics;
using AdventOfCode2026.Shared.Geometry;

namespace AdventOfCode2026._7;

public static class ShovelMapLocationParser
{
    public static ShovelMap GetLocations(IEnumerable<string> lines)
    {
        return new ShovelMap
        {
            Locations = [.. lines.Select(Parse)]
        };
    }

    private static ShovelMapLocation Parse(string line)
    {
        string[] segments = line.Split(' ');
        
        if (line.Contains("is at"))
        {
            // A is at 10606,13707
            string[] coords = segments[^1].Split(',');
            return new AbsoluteLocation(
                segments[0],
                new Cartesian(int.Parse(coords[0]), int.Parse(coords[1]))
            );
        }

        if (line.Contains("is between"))
        {
            // D is between E and B
            return new BetweenLocation(
                segments[0],
                segments[^3],
                segments[^1]
            );
        }

        if (line.Contains("from"))
        {
            // B is +17,-161 from A
            string[] coords = segments[2].Split(',');
            return new DistanceFromLocation(
                segments[0],
                segments[^1],
                new Cartesian(int.Parse(coords[0]), int.Parse(coords[1]))
            );
        }

        throw new UnreachableException(line);
    }
}