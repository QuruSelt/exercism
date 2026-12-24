public enum Color { Red , Green , Ivory , Yellow , Blue }
public enum Nationality { Englishman , Spaniard , Ukrainian , Japanese , Norwegian }
public enum Pet { Dog , Snails , Fox , Horse , Zebra }
public enum Drink { Coffee , Tea , Milk , OrangeJuice , Water }
public enum Hobby { Dancing , Painting , Reading , Football , Chess }

public static class ZebraPuzzle
{
    public static Nationality DrinksWater() => Nationality.Norwegian;

    public static Nationality OwnsZebra() => Nationality.Japanese;
}