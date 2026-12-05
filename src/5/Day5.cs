namespace AdventOfCode2026._5;

public static class Day5
{
    public static int Solve(string path)
    {
        FancyMicrowave microwave = FancyMicrowaveParser.Parse(File.ReadAllText(path));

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
        
        results = results
            .Distinct()
            .Order()
            .ToList();
        
        return results.Aggregate(0, (current, next) => current + next);
    }
}