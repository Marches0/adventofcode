namespace AdventOfCode2026._6;

public static class LightCreator
{
    private record struct RawConnection(int Source, int Destination);
    
    public static List<Light> Create(List<LightDescription> descriptions)
    {
        // Flatten it out, so both sides are aware of their connections
        var primaryConnections = descriptions
            .SelectMany(l => l.Connections.Select(c => new RawConnection(l.Id, c)));
        var secondaryConnections = descriptions
            .SelectMany(l => l.Connections.Select(c => new RawConnection(c, l.Id)));
        
        List<RawConnection> allConnections = [.. primaryConnections, .. secondaryConnections];
        
        // Upgrade these so instead of just IDs, we're linked to the actual object
        // so we can traverse it better
        List<Light> lights = allConnections
            .DistinctBy(c => c.Source)
            .Select(c => new Light(c.Source))
            .ToList();

        // for each status, find its connections
        // and add them to itself
        var groups = lights
            .GroupJoin(allConnections,
                s => s.Id,
                c => c.Source,
                (source, connections) => (source, connections)
            );
        
        foreach (var g in groups)
        {
            g.source.Connections = lights
                .Join(
                    g.connections,
                    s => s.Id,
                    g => g.Destination,
                    (status, _) => status)
                .ToList();
        }

        return lights;
    }
}