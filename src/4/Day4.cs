using AdventOfCode2026.Shared.Linq;

namespace AdventOfCode2026._4;

public static class Day4
{
    public static int Solve(string path)
    {
        List<Barcode> barcodes = File.ReadLines(path)
            .Select(p => new Barcode([.. p.Select(c => c.ToBarcode())]))
            .ToList();

        barcodes = [
            new Barcode([.. barcodes.SelectMany(b => b.Colours)])
        ];
        
        var instructions = barcodes
            .Select(GetInstruction)
            .ToList();
        
        return instructions.Aggregate(0, (total, next) => total + next.Count);
    }

    private static List<BarcodeColour> GetInstruction(Barcode barcode)
    {
        // An instruction is the set of colours the barcode is made up of
        // These can be repeated, so "rgbrgb" would be satisfied by "rgb"
        // The instruction can tail off, so "rgbr" would be satisfied by "rgb".
        // Any colours can match anything and we can select one of our choosing.
        for (int i = 1; i < barcode.Colours.Count; i++)
        {
            // Iterate through and keep matching bigger match groups until one succeeds.
            List<BarcodeColour> sequence = barcode.Colours[..i];
            if (SatisfiedBy(barcode, sequence))
            {
                return sequence;
            }
        }
        
        return barcode.Colours;
    }

    private static bool SatisfiedBy(Barcode barcode, List<BarcodeColour> instructions)
    {
        // For each character in our instructions, make sure it hits one we expect.
        List<BarcodeColour> printSequence = [ .. instructions.RepeatToLength(barcode.Colours.Count) ];
        for (int i = 0; i < barcode.Colours.Count; i++)
        {
            if (printSequence[i] == BarcodeColour.Any)
            {
                // Step through the target barcode, and find what this needs
                // to be to fulfill a future code, and then put it here.
                ReplaceIntervals(barcode, printSequence, instructions, i);
            }
            else if (barcode.Colours[i] != BarcodeColour.Any && printSequence[i] != barcode.Colours[i])
            {
                // We missed and it wasn't on a ?
                // This instruction fails.
                return false;
            }
        }

        return true;
    }

    private static void ReplaceIntervals(Barcode barcode, List<BarcodeColour> printSequence, List<BarcodeColour> instructions, int index)
    {
        // As soon as we hit a ?, look ahead in the barcode and see what appears in that interval
        // and take it
        // e.g. instruction is [r, ?, o ]
        // full code is        [r, ?, o, r, v, o]
        // see the ? matches the future v and swap it in, then continue.
        int nextIntervalPlace = index + instructions.Count;
        if (nextIntervalPlace >= barcode.Colours.Count)
        {
            // It doesn't matter what this one is, it has nothing it
            // can swap with because its next occurrence is after the barcode ends.
            return;
        }
        
        // This could be another ? but that's fine, because when we reach that one
        // we'll search forward again.
        BarcodeColour newContent = barcode.Colours[nextIntervalPlace];
        
        // Replace all future occurrences
        for (int i = nextIntervalPlace; i < printSequence.Count; i += instructions.Count)
        {
            printSequence[i] = newContent;
        }
        
        // Write the change to the actual instructions too so it's easier to see what was decided
        // as opposed to just the length
        if (index < instructions.Count)
        {
            instructions[index] = newContent;    
        }
    }
}