public static class ArmstrongNumbers
{
    public static bool IsArmstrongNumber(int number)
    {
        int p = 0;
        var digits = new List<int>();
        int n = number;
        while (n > 0) {
            p++;
            digits.Add(n%10);
            n /= 10;
        }

        double arm = 0;
        foreach (var d in digits) arm += Math.Pow(d, p);
        return ((double) number) == arm;
    }
}