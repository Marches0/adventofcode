namespace AdventOfCode2026._6;

public record LightDescription(int Id, List<int> Connections)
{
    public override string ToString() => $"{Id} -> {string.Join(", ", Connections)}";
};

public class Light(int id)
{
    public int Id { get; } = id;
    public List<Light> Connections { get; set; } = [];

    public bool IsConnectedTo(Light other)
    {
        return Connections.Any(c => c.Id == other.Id);
    }

    public bool IsVertex => Connections.Count == 2;
    public bool IsEdge => Connections.Count == 3;
    public bool IsInner => Connections.Count == 4;
    
    public override string ToString() => $"{Id} -> {string.Join(", ", Connections.Select(c => c.Id))}";
}

public static class LightDescriptionReader
{
    public static IEnumerable<LightDescription> Read(string path)
    {
        return File.ReadAllLines(path)
            .Select(ToDescription);
    }

    private static LightDescription ToDescription(string line)
    {
        string[] parts = line.Split('-');
        return new LightDescription(
            int.Parse(parts[0]),
            [.. parts[1].Split(',').Select(int.Parse)]
        );
    }
}