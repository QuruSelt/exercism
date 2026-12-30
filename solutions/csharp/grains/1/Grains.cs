public static class Grains
{
    public static ulong Square(int n) {
        if (n <= 0 || n > 64) throw new ArgumentOutOfRangeException();
        return ((ulong)((ulong)1 << (n-1)));
    }

    public static ulong Total()
    {
        ulong grains = 0;
        for (ulong i = 0; i < 64; i++) {
            grains <<= 1;
            grains += 1;
        }

        return grains;
    }
}