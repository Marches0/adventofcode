namespace AdventOfCode2026._4;

public record Barcode(List<BarcodeColour> Colours);

public enum BarcodeColour
{
    Any,
    Red,
    Orange,
    Yellow,
    Green,
    Blue,
    Violet
}

public static class BarcodeColourExtensions
{
    public static BarcodeColour ToBarcode(this char c)
    {
        return c switch
        {
            '?' => BarcodeColour.Any,
            'r' => BarcodeColour.Red,
            'o' => BarcodeColour.Orange,
            'y' => BarcodeColour.Yellow,
            'g' => BarcodeColour.Green,
            'b' => BarcodeColour.Blue,
            'v' => BarcodeColour.Violet
        };
    }
}