using AdventOfCode2026.Shared.Geometry;

namespace AdventOfCode2026._7;

public class ShovelMap
{
    public required List<ShovelMapLocation> Locations { get; init; }
}

public closed record ShovelMapLocation(string Name)
{
    public abstract AbsoluteLocation GetLocation(ShovelMap map);
}

public record AbsoluteLocation(string Name, Cartesian Location) 
    : ShovelMapLocation(Name)
{
    public override AbsoluteLocation GetLocation(ShovelMap map)
    {
        return this;
    }
}

// It would be cleaner to have depends be ShovelMapLocation, but
// I don't want to unwind the chicken-and-egg just yet
// Also not ideal how every class has to register the absolutelocation is makes
// but there's only 3 so just tank it
public closed record RelativeLocation(string Name, List<string> Dependents) 
    : ShovelMapLocation(Name);

public record DistanceFromLocation(string Name, string Origin, Cartesian Distance) 
    : RelativeLocation(Name, [Origin])
{
    public override AbsoluteLocation GetLocation(ShovelMap map)
    {
        // Make sure we don't pick up the reversed definition of this
        ShovelMapLocation origin = map.Locations.First(l => l.Name == Origin);
        return new(Name, origin.GetLocation(map).Location + Distance);
    }
}

public record BetweenLocation(string Name, string PointA, string PointB)
    : RelativeLocation(Name, [PointA, PointB])
{
    public override AbsoluteLocation GetLocation(ShovelMap map)
    {
        Cartesian a = map.Locations.First(a => a.Name == PointA).GetLocation(map).Location;
        Cartesian b = map.Locations.First(b => b.Name == PointB).GetLocation(map).Location;
        
        // between (10379,13888) and (10623,13546)
        // = 10501,13717
        return new(
            Name,
            new Cartesian(
                (a.X + b.X) / 2,
                (a.Y + b.Y) / 2
            )
        );
    }
}

public record ReverseBetweenLocation(string Name, string PointA, string PointB)
    : RelativeLocation(Name, [PointA, PointB])
{
    public override AbsoluteLocation GetLocation(ShovelMap map)
    {
        // A is between B and C
        // C is  ?, ?
        // A is 10,10
        // B is  8,20
        // Reverse to find C at 12,0
        // C = (A - B) + A
        Cartesian a = map.Locations.First(a => a.Name == PointA).GetLocation(map).Location;
        Cartesian b = map.Locations.First(b => b.Name == PointB).GetLocation(map).Location;
        return new(
            Name,
            new Cartesian(
                a.X + a.X - b.X,
                a.Y + a.Y - b.Y
            )
        );
    }
} 