using AdventOfCode2026._5.Buttons;

namespace AdventOfCode2026._5;

public static class Day5
{
    public static int Solve(string path)
    {
        FancyMicrowave microwave = FancyMicrowaveParser.Parse(File.ReadAllText(path));

        var results = Part2(microwave);
        return results.Aggregate(0, (current, next) => current + next);
    }

    private static IEnumerable<int> Part1(FancyMicrowave microwave)
    {
        List<int> results = [];
        
        // This covers 1 and 2 presses
        // because we end up with 0 after 1 or 2 presses
        // depending on the buttons we press,
        // so it just works out.
        foreach (var button1 in microwave.Buttons)
        foreach (var button2 in microwave.Buttons)
        foreach (var button3 in microwave.Buttons)
        {
            int start = 0;
            int a = button1.Push(start);
            int b = button2.Push(a);
            int c = button3.Push(b);

            results.Add(c);
        }
        
        return results
            .Distinct()
            .Order()
            .ToList();
    }

    private static HashSet<int> SeenNumbers = [];
    
    private static IEnumerable<int> Part2(FancyMicrowave microwave)
    {
        Explore(microwave, 0);
        return SeenNumbers;
    }

    private static void Explore(FancyMicrowave microwave, int number)
    {
        // Take each button, and explore the number through that.
        // As soon as we hit a number we've already seen, stop
        // because we have already explored that path.
        // Once all paths are explored, we've seen everything.
        foreach (IMicrowaveButton button in microwave.Buttons)
        {
            int next = button.SafePush(number);
            if (!SeenNumbers.Contains(next))
            {
                SeenNumbers.Add(next);
                Explore(microwave, next);
            }
        }
    }
}