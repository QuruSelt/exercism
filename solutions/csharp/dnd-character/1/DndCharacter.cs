public class DndCharacter
{
    public int Strength { get; init; }
    public int Dexterity { get; init; }
    public int Constitution { get; init; }
    public int Intelligence { get; init; }
    public int Wisdom { get; init; }
    public int Charisma { get; init; }
    public int Hitpoints { get; init; }

    public static int Modifier(int score) => (int)Math.Floor(((decimal)(score - 10) / 2));

    public static int Ability() 
    {
        var rand = new Random();
        List<int> dies = new (){
            rand.Next(1, 7),
            rand.Next(1, 7),
            rand.Next(1, 7),
            rand.Next(1, 7)
        };
        dies.Sort();
        return dies.Skip(1).Sum();
    }

    public static DndCharacter Generate()
    {
        var constitution = Ability();

        return new DndCharacter{
            Strength = Ability(),
            Dexterity = Ability(),
            Constitution = constitution,
            Intelligence = Ability(),
            Wisdom = Ability(),
            Charisma = Ability(),
            Hitpoints = 10 + Modifier(constitution)
        };
    }
}
