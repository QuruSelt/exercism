public static class ListOps
{
    public static int Length<T>(List<T> input)
    {
        int l = 0;
        foreach (var item in input) l++;
        return l;
    }

    public static List<T> Reverse<T>(List<T> input)
    {
        var reversed = new List<T>();
        for (int i = ListOps.Length(input)-1; i >= 0; i--) {
            reversed.Add(input[i]);
        }

        return reversed;
    }

    public static List<TOut> Map<TIn, TOut>(List<TIn> input, Func<TIn, TOut> map)
    {
        var mapped = new List<TOut>();
        foreach (var item in input) {
            mapped.Add(map(item));
        }

        return mapped;
    }

    public static List<T> Filter<T>(List<T> input, Func<T, bool> predicate)
    {
        var filtered = new List<T>();
        foreach (var item in input) {
            if (predicate(item)) filtered.Add(item);
        }

        return filtered;
    }

    public static TOut Foldl<TIn, TOut>(List<TIn> input, TOut start, Func<TOut, TIn, TOut> func)
    {
        for (int i = 0; i < ListOps.Length(input); i++) {
            start = func(start, input[i]);
        }

        return start;
    }

    public static TOut Foldr<TIn, TOut>(List<TIn> input, TOut start, Func<TIn, TOut, TOut> func)
    {
        for (int i = ListOps.Length(input)-1; i >= 0; i--) {
            start = func(input[i], start);
        }

        return start;
    }

    public static List<T> Concat<T>(List<List<T>> input)
    {
        var concatenated = new List<T>();
        foreach (var item in input) {
            ListOps.Append(concatenated, item);
        }

        return concatenated;
    }

    public static List<T> Append<T>(List<T> left, List<T> right)
    {
        foreach (var item in right) {
            left.Add(item);
        }

        return left;
    }
}