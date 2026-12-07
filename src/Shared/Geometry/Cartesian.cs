namespace AdventOfCode2026.Shared.Geometry;

public record struct Cartesian(int X, int Y)
{
    public static Cartesian operator +(Cartesian a, Cartesian b)
    {
        return new Cartesian(
            a.X + b.X,
            a.Y + b.Y
        );
    }
}