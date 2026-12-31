public class Matrix
{
    private List<int[]> _cols;
    private List<int[]> _rows;
    
    public Matrix(string input)
    {
        _cols = new List<int[]>();
        _rows = new List<int[]>();

        var rows = input.Split('\n');
        foreach (var row in input.Split('\n')) {
            var Row = new List<int>();
            foreach (var n in row.Split(' ')) {
                Row.Add(Int32.Parse(n));
            }
            _rows.Add(Row.ToArray());
        }

        for (int i = 0; i < _rows[0].Length; i++) {
            var Col = new List<int>();
            for (int k = 0; k < _rows.Count; k++) {
                Col.Add(_rows[k][i]);
            }
            _cols.Add(Col.ToArray());
        }
    }

    public int[] Row(int row) {
        if (row <= 0 || row > _rows.Count) throw new ArgumentOutOfRangeException();
        return _rows[row-1];
    }

    public int[] Column(int col) {
        if (col <= 0 || col > _cols.Count) throw new ArgumentOutOfRangeException();
        return _cols[col-1];
    }
}