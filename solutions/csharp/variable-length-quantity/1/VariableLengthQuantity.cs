public static class VariableLengthQuantity
{
    private static uint flagMask = 0x80;
    private static uint valueMask = 0x7F;
    
    public static uint[] Encode(uint[] numbers)
    {
        var bytes = new List<uint>();

        foreach (var N in numbers) {
            var localBytes = new List<uint>();
            uint n = N;
            uint b = n & valueMask;
            n >>= 7;
            localBytes.Add(b);

            while (n > 0) {
                b = (n & valueMask) | flagMask;
                n >>= 7;
                localBytes.Add(b);
            }
            
            localBytes.Reverse();
            bytes.AddRange(localBytes);
        }

        return bytes.ToArray();
    }

    public static uint[] Decode(uint[] bytes)
    {
        if ((bytes[^1] & flagMask) != 0) throw new InvalidOperationException();
        
        var values = new List<uint>();
        uint v = 0;
        foreach (var b in bytes) {
            v <<= 7;
            v += (b & valueMask);
            if ((b & flagMask) == 0) {
                values.Add(v);
                v = 0;
            }
        }

        return values.ToArray();
    }
}