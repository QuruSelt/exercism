public static class TwelveDays
{
    private static string[] days = {
        "first",
        "second",
        "third",
        "fourth",
        "fifth",
        "sixth",
        "seventh",
        "eighth",
        "ninth",
        "tenth",
        "eleventh",
        "twelfth",
    };

    private static string[] gifts = {
        "a Partridge in a Pear Tree",
        "two Turtle Doves",
        "three French Hens",
        "four Calling Birds",
        "five Gold Rings",
        "six Geese-a-Laying",
        "seven Swans-a-Swimming",
        "eight Maids-a-Milking",
        "nine Ladies Dancing",
        "ten Lords-a-Leaping",
        "eleven Pipers Piping",
        "twelve Drummers Drumming"
    };

    private static string GetGifts(int n) {
        string str = $"{gifts[n--]}";

        while (n >= 0) {
            if (n == 0) str = $"{str}, and {gifts[n--]}";
            else str = $"{str}, {gifts[n--]}";
        }

        return str;
    }
    
    public static string Recite(int verseNumber) => $"On the {days[verseNumber-1]} day of Christmas my true love gave to me: {GetGifts(verseNumber-1)}.";

    public static string Recite(int startVerse, int endVerse)
    {
        string str = "";

        while (startVerse <= endVerse) {
            str = $"{str}{Recite(startVerse++)}\n";
        }

        return str[..^1];
    }
}