namespace AdventOfCode2026.Shared.Linq;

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

    /// <summary>
    ///  Repeats the items in <paramref name="source"/> until <paramref name="length"/> are given.
    /// </summary>
    /// <param name="source"></param>
    /// <param name="length"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public static IEnumerable<T> RepeatToLength<T>(this List<T> source, int length)
    {
        int repeated = 0;
        while (repeated < length)
        {
            foreach (T item in source)
            {
                yield return item;
                if (++repeated >= length)
                {
                    yield break;
                }
            }   
        }
    }
}