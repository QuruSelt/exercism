public class Clock : IEquatable<Clock>
{
    private int _hours;
    private int _minutes;

    public int Hours => _hours;
    public int Minutes => _minutes;
    
    public Clock(int hours, int minutes)
    {
        _hours = hours;
        _minutes = minutes;

        Add(0);
        Subtract(0);
    }

    public Clock Add(int minutesToAdd)
    {
        _minutes += minutesToAdd;

        while (_minutes >= 60) {
            _minutes -= 60;
            _hours += 1;
        }

        while (_hours >= 24) {
            _hours -= 24;
        }

        return this;
    }

    public Clock Subtract(int minutesToSubtract)
    {
        _minutes -= minutesToSubtract;

        while (_minutes < 0) {
            _minutes += 60;
            _hours -= 1;
        }

        while (_hours < 0) {
            _hours += 24;
        }

        return this;
    }

    public override String ToString() => $"{Hours,2:00}:{Minutes,2:00}";

    public override int GetHashCode() => HashCode.Combine(_hours, _minutes);
    public bool Equals(Clock other) => Hours == other.Hours && Minutes == other.Minutes;
}
