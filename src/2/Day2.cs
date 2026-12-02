namespace AdventOfCode2026._2;

public class Day2
{
    public static int Solve(string path)
    {
        string line = File.ReadAllLines(path).Single();
        List<RobotFarmColour> instructions = line
            .Select(ToColour)
            .ToList();
        
        int travelled = 0;
        
        // The map is roygbv repeated
        var points = Enum.GetValues<RobotFarmColour>()
            .Select((c, i) => (Colour: c, Index: i))
            .ToList();

        int repeatSize = points.Count;

        // The instructions are which letters on the map to go to
        foreach (RobotFarmColour next in instructions)
        {
            // Are we ahead of the current repeat?
            int repeatPosition = travelled % repeatSize;
            int thisColourPos = points.First(p => p.Colour == next).Index;

            if (thisColourPos <= repeatPosition)
            {
                travelled += repeatSize - repeatPosition; // Consume the rest of this repeat
                travelled += thisColourPos; // Move to the next colour
            }
            else
            {
                travelled += thisColourPos - repeatPosition;
            }
        }
        
        return travelled;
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
}