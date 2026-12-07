using AdventOfCode2026.Shared.Geometry;
using SkiaSharp;

namespace AdventOfCode2026._7;

public static class Day7
{
    public static int Solve(string path)
    {
        ShovelMap map = ShovelMapLocationParser.GetLocations(File.ReadAllLines(path));
        Part2(map);
        return 0;
    }
    
    private static void Part1(ShovelMap map)
    {
        AbsoluteLocation location = map.Locations.First(l => l.Name == "SHOVEL")
            .GetLocation(map);

        Console.WriteLine(location.Location);
    }

    private static void Part2(ShovelMap map)
    {
        ShovelMap complete = ReifyMap(map);
        var complete2 = ReifyMap(InjectLocations(map));

        // I could calculate the X. Or I could draw it, and use my God-given eyes
        // to see where it is instead.
        List<Cartesian> drawable = complete.Locations.Concat(complete2.Locations)
            .OfType<AbsoluteLocation>()
            .Select(a => a.Location)
            .ToList();

        // Find a point which has a diagonal in each corner - that will be the centre x
        var candidates = drawable
            .Where(d =>
            {
                return
                   drawable.Any(t => t.X == d.X - 1 && t.Y == d.Y - 1)
                && drawable.Any(t => t.X == d.X - 1 && t.Y == d.Y + 1)
                && drawable.Any(t => t.X == d.X + 1 && t.Y == d.Y - 1)
                && drawable.Any(t => t.X == d.X + 1 && t.Y == d.Y + 1);
                
            })
            .ToList();

        Console.WriteLine(candidates.Count);
        
        int minX = drawable.Min(d => d.X);
        int minY = drawable.Min(d => d.Y);
        
        int maxX = drawable.Max(d => d.X) + 10 - minX;
        int maxY = drawable.Max(d => d.Y) + 10 - minY;

        SKBitmap bm = new(maxX, maxY, SKColorType.Rgba8888, SKAlphaType.Opaque);
        SKColor red = SKColors.Red;
        
        using SKCanvas canvas = new(bm);
        using SKPaint paint = new()
        {
            Color = SKColors.Red,
            IsAntialias = true,
            Style = SKPaintStyle.Fill
        };

        foreach (var point in drawable)
        {
            // Draw a 3x3 square centered on each point so it's easy to spot
            canvas.DrawRect(point.X - 15 - minX, point.Y - 15 - minY, 30, 30, paint);
        }
        
        SKData x = bm.Encode(SKEncodedImageFormat.Png, 100);
        File.WriteAllBytes("./result.png", x.ToArray());
    }
    
    private static ShovelMap ReifyMap(ShovelMap map)
    {
        // We start with a set of known points
        // Find all the points we can compute using those
        // Repeat this again including the now-known points
        // Keep going until there are no more discoveries
        int discoveries = map.Locations.OfType<AbsoluteLocation>().Count();
        while (discoveries > 0)
        {
            List<AbsoluteLocation> knownLocations = map.Locations
                .OfType<AbsoluteLocation>()
                .ToList();
            
            Console.WriteLine(knownLocations.Count);

            HashSet<string> knownLocationNames = knownLocations
                .Select(l => l.Name)
                .ToHashSet();
            
            List<RelativeLocation> findable = map.Locations
                .OfType<RelativeLocation>()
                .Where(l => l.Dependents.All(knownLocationNames.Contains))
                .ToList();
            
            List<RelativeLocation> unfindable = map.Locations
                .OfType<RelativeLocation>()
                .Except(findable)
                .ToList();
            
            if (!findable.Any())
            {
                // No more work to be done. Means there were some
                // orphans because we never hit discoveries == 0
                break;
            }
            
            List<AbsoluteLocation> newKnown = findable
                .Select(f => f.GetLocation(map))
                .ToList();

            discoveries = knownLocations.Count;

            map = new ShovelMap()
            {
                Locations = [
                    ..knownLocations,
                    ..newKnown,
                    ..unfindable
                ]
            };
        }

        return map;
    }

    private static RelativeLocation TryReverse(RelativeLocation location, List<AbsoluteLocation> knownLocations)
    {
        // Some points are defined multiple times, and some are not at all defined
        // We can reverse the definitions to find those
        if (location is DistanceFromLocation distance && knownLocations.Any(l => l.Name == distance.Origin))
        {
            //  A is 10, 10
            //  A is -20,20 of B
            //  C is 5,5 of B
            // There is no definition of B, but A's second definition provides it because it can be written as
            // B is 20,-20 of A
            return new DistanceFromLocation(distance.Origin, distance.Name, new Cartesian(-distance.Distance.X, -distance.Distance.Y));
        }

        if (location is BetweenLocation between)
        {
            // A is between B and C
            // C is  ?, ?
            // A is 10,10
            // B is  8,20
            // Rewrite to find C at 12,0
            // C = (A - B) + B 
            AbsoluteLocation? anchor1 = knownLocations.FirstOrDefault(l => l.Name == between.Name);
            AbsoluteLocation? anchor2 = knownLocations.FirstOrDefault(l => l.Name == between.PointA) ?? knownLocations.FirstOrDefault(l => l.Name == between.PointB);
            if (anchor1 != null && anchor2 != null)
            {
                string other = between.Dependents.First(d => d != anchor2.Name);
                return new ReverseBetweenLocation(other, anchor1.Name, anchor2.Name);
            }
        }

        return location;
    }
    
    private static ShovelMap InjectLocations(ShovelMap map)
    {
        // If we find those, redefine them so we can link to the actual location
        List<AbsoluteLocation> knownLocations = map.Locations
            .OfType<AbsoluteLocation>()
            .ToList();

        List<RelativeLocation> relatives = map.Locations
            .OfType<RelativeLocation>()
            .Select(r => TryReverse(r, knownLocations))
            .ToList();
        
        return new ShovelMap()
        {
            Locations = [..knownLocations, ..relatives]
        };
    }
}