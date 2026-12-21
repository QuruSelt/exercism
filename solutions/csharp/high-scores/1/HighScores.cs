public class HighScores
{
    private List<int> _scores;
    
    public HighScores(List<int> list) => _scores = list;

    public List<int> Scores() => _scores;

    public int Latest() => _scores[^1];

    public int PersonalBest() 
    {
        var arr = _scores.ToArray();
        arr.Sort();
        return arr[^1];
    }
    
    public List<int> PersonalTopThree()
    {
        var arr = _scores.ToArray();
        arr.Sort();
        Array.Reverse(arr);
        if (arr.Length <= 3) return new List<int>(arr);
        return new List<int>(arr[..3]);
    }
}