namespace Shared.Linq;

public static class EnumerableExtensions
{
    // Combines by equality rather than index
    // Make Combinations instead of Permutations when you feel like it
    public static IEnumerable<(T, T)> GetPermutations<T>(this List<T> source)
    {
        foreach (T first in source)
        {
            foreach (T second in source)
            {
                if (!first.Equals(second))
                {
                    yield return (first, second);    
                }
            }
        }
    }
}