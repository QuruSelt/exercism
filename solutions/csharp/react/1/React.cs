public class Reactor
{
    public InputCell CreateInputCell(int value) => new InputCell(value);

    public ComputeCell CreateComputeCell(IEnumerable<Cell> producers, Func<int[], int> compute) => new ComputeCell(producers, compute);
}

public abstract class Cell
{
    public abstract int Read();

    internal event Action? Updated;
    protected void NotifyDependents() => Updated?.Invoke();
}

public class InputCell : Cell
{
    private int _value;
    public InputCell(int value) => _value = value;

    public int Value
    {
        get => _value;
        set
        {
            if (value == _value) return;
            _value = value;
            NotifyDependents();
        }
    }

    public override int Read() => _value;
}

public class ComputeCell : Cell
{
    private readonly Cell[] _cells;
    private readonly Func<int[], int> _formula;
    private int _last;

    public event EventHandler<int>? Changed;

    public ComputeCell(IEnumerable<Cell> producers, Func<int[], int> compute)
    {
        _cells = producers.ToArray();
        _formula = compute;
        _last = Value;

        foreach (var cell in _cells)
            cell.Updated += Update;
    }

    public int Value => _formula(_cells.Select(c => c.Read()).ToArray());
    public override int Read() => Value;

    private void Update()
    {
        int value = Value;
        if (value != _last)
        {
            _last = value;
            Changed?.Invoke(this, value);
        }
        NotifyDependents();
    }
}