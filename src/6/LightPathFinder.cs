using System.Diagnostics;

namespace AdventOfCode2026._6;

public static class LightPathFinder
{
    private record SearchContext(List<Light> Path);
    
    public static List<Light> FindShortestPathTo(
        this Light start,
        Func<Light, bool> terminationCriteria,
        Func<Light, bool> allowedPath)
    {
        if (terminationCriteria(start))
        {
            // Shortcut if we're already there, since we explicitly
            // don't search the start later to avoid backtracking
            return [];
        }
        
        HashSet<int> explored = [start.Id];

        Queue<SearchContext> search = new();
        search.Enqueue(new SearchContext([start]));

        // BFS
        while (search.Any())
        {
            SearchContext current = search.Dequeue();
            Light light = current.Path.Last();
            
            List<Light> candidates = [ 
                ..light.Connections.Where(c => allowedPath(c) && !explored.Contains(c.Id)) 
            ];

            Light? destination = candidates.FirstOrDefault(terminationCriteria);
            if (destination != null)
            {
                // Drop the first item because that is start
                return [..current.Path[1..], destination];
            }
            
            foreach (Light c in candidates)
            {
                explored.Add(c.Id); // todo - is it a problem that this is shared between search contexts
                search.Enqueue(new SearchContext([.. current.Path, c]));
            }
        }
        
        throw new UnreachableException("Ran out of search");
    }
}