namespace AdventOfCode2026._5.Buttons;

public interface IMicrowaveButton
{
    int Push(int current);

    int SafePush(int current)
    {
        int result = Push(current);
        return result < 10000
            ? result
            : current;
    }
}

public class AppendMicrowaveButton : IMicrowaveButton
{
    private readonly int _value;

    public AppendMicrowaveButton(int value)
    {
        _value = value;
    }
    
    public int Push(int current)
    {
        return (current * 10) +  _value;
    }
}

public class MultiplyMicrowaveButton : IMicrowaveButton
{
    private readonly int _value;

    public MultiplyMicrowaveButton(int value)
    {
        _value = value;
    }
    
    public int Push(int current)
    {
        return current * _value;
    }
}

public class DivideMicrowaveButton : IMicrowaveButton
{
    private readonly int _value;

    public DivideMicrowaveButton(int value)
    {
        _value = value;
    }
    
    public int Push(int current)
    {
        return current / _value;
    }
}

public class FindReplaceMicrowaveButton : IMicrowaveButton
{
    private readonly int _find;
    private readonly int _replace;

    public FindReplaceMicrowaveButton(int find, int replace)
    {
        _find = find;
        _replace = replace;
    }

    public int Push(int current)
    {
        if (current == 0 && _find == 0)
        {
            // Maybe a way to do this without the special case,
            // but it works for now.
            return _replace;
        }
        
        int newValue = 0;
        
        int digitCount = (int)Math.Log10(current) + 1;

        for (int i = digitCount; i > 0; i--)
        {
            // Maths only works if the digit we are looking for
            // is the largest one, so % against the next magnitude up
            // to make it so.
            // e.g. 231 % 100 = 31 so we don't have the 200 interfere.
            int nextMagnitude = (int)Math.Pow(10, i);
            int currentMagnitude = nextMagnitude / 10;
            int currentDigit = (current % nextMagnitude) / currentMagnitude;

            currentDigit = currentDigit == _find
                ? _replace
                : currentDigit;

            newValue += currentMagnitude * currentDigit;
        }
        
        return newValue;
    }
}

public class OctalMicrowaveButton : IMicrowaveButton
{
    public int Push(int current)
    {
        // I love .NET
        return int.Parse(Convert.ToString(current, 8));
    }
}

public class BackspaceMicrowaveButton : IMicrowaveButton
{
    public int Push(int current)
    {
        return current / 10;
    }
}