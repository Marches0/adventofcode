namespace AdventOfCode2026._2;

public class Day2
{
    private static readonly List<ColourPosition> ColourPositions = Enum.GetValues<RobotFarmColour>()
        .Select((c, i) => new ColourPosition(c, i))
        .ToList();

    private static readonly int RepeatSize = ColourPositions.Count;
    
    public static int Solve(string path)
    {
        string line = File.ReadAllLines(path).Single();
        List<RobotFarmColour> instructions = line
            .Select(ToColour)
            .ToList();

        return Part2(instructions);
    }

    private static int Part1(List<RobotFarmColour> instructions)
    {
        int travelled = 0;
        
        // The map is roygbv repeated
        // The instructions are which letters on the map to go to
        foreach (RobotFarmColour next in instructions)
        {
            travelled += DistanceTo(travelled, next);
        }
        
        return travelled;
    }
    
    private static int Part2(List<RobotFarmColour> instructions)
    {
        List<RemainingInstruction> remainingSteps = instructions
            .CountBy(i => i)
            .Select(x => new RemainingInstruction
                {
                    ColourPosition = ColourPositions.First(p => p.Colour == x.Key),
                    Remaining = x.Value
                }) 
            .ToList();
        
        int travelled = 0;

        while (remainingSteps.Any())
        {
            // We could probably sort this in a smart way but I don't feel like it
            // Just examine what colours we have remaining and make the choice at that point, locally
            // optimum is probably generally correct
            (RemainingInstruction Position, int Distance) next = remainingSteps
                .Select(s => (Position: s, Distance: DistanceTo(travelled, s.ColourPosition.Colour)))
                .MaxBy(x => x.Distance);
            
            travelled += next.Distance;
            next.Position.Remaining--;

            if (next.Position.Remaining == 0)
            {
                remainingSteps.Remove(next.Position);
            }
        }
        
        return travelled;
    }

    private static int DistanceTo(int currentPosition, RobotFarmColour colour)
    {
        // Are we ahead of the current repeat?
        int repeatPosition = currentPosition % RepeatSize;
        int thisColourPos = ColourPositions.First(p => p.Colour == colour).Index;

        if (thisColourPos <= repeatPosition)
        {
            int distance = RepeatSize - repeatPosition; // Consume the rest of this repeat
            return distance + thisColourPos; // Move to the next colour
        }
        
        return thisColourPos - repeatPosition;
    }
    
    private static RobotFarmColour ToColour(char colour)
    {
        return colour switch
        {
            'r' => RobotFarmColour.Red,
            'o' => RobotFarmColour.Orange,
            'y' => RobotFarmColour.Yellow,
            'g' => RobotFarmColour.Green,
            'b' => RobotFarmColour.Blue,
            'v' => RobotFarmColour.Violet,
        };
    } 

    private enum RobotFarmColour
    {
        Red = 0,
        Orange,
        Yellow,
        Green,
        Blue,
        Violet
    }

    private class RemainingInstruction
    {
        public ColourPosition ColourPosition { get; set; }
        public int Remaining { get; set; }
    }
    
    private record struct ColourPosition(RobotFarmColour Colour, int Index);
}