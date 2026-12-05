using AdventOfCode2026._5.Buttons;

namespace AdventOfCode2026._5;

public record FancyMicrowave(List<IMicrowaveButton> Buttons);

public static class FancyMicrowaveParser
{
    public static FancyMicrowave Parse(string buttons)
    {
        var parts = buttons
            .Split(' ')
            .Select(c => c.TrimStart("[").TrimEnd("]").ToString());
        
        return new FancyMicrowave(parts.ToArray().Select(ToButton).ToList());
    }

    private static IMicrowaveButton ToButton(string description)
    {
        return description.Length switch
        {
            // A
            1 => new AppendMicrowaveButton(int.Parse(description)),
            
            // *A
            // /A
            2 => description[0] == '*'
                ? new MultiplyMicrowaveButton(int.Parse(description[1..]))
                : new DivideMicrowaveButton(int.Parse(description[1..])),
            
            // oct
            3 => new OctalMicrowaveButton(),
            
            // bksp
            // A->B
            4 => description[0] == 'b'
                ? new BackspaceMicrowaveButton()
                : new FindReplaceMicrowaveButton(
                    int.Parse(description[0].ToString()),
                    int.Parse(description[3].ToString())    
                )
        };
    }
}