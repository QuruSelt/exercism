public static class LargestSeriesProduct
{
    public static long GetLargestProduct(string digits, int span) 
    {
        if (span < 0 || span > digits.Length) throw new ArgumentException();
        
        var Digits = new List<long>();
        foreach (var d in digits) {
            if (!Char.IsDigit(d)) throw new ArgumentException();
            Digits.Add(Int64.Parse($"{d}"));
        }

        Console.WriteLine("List Found:");
        foreach (var d in digits) {
            Console.Write($" {d}");
        }
        Console.WriteLine("");

        long lsp = 0;
        long tmp = 1;
        for (int i = 0; i <= Digits.Count - span; i++) {
            tmp = 1;
            for (int k = 0; k < span; k++) {
                tmp *= Digits[i+k];
            }
            Console.WriteLine($"(tmp = {tmp}, lsp = {lsp}");
            if (tmp > lsp) lsp = tmp;
        }
        return lsp;
    }
}