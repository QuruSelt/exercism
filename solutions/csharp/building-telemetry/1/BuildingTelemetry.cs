public class RemoteControlCar
{
    private int _batteryPercentage = 100;
    private int _distanceDrivenInMeters = 0;
    private string[] _sponsors = new string[0];
    private int _latestSerialNum = 0;

    public void Drive()
    {
        if (_batteryPercentage > 0)
        {
            _batteryPercentage -= 10;
            _distanceDrivenInMeters += 2;
        }
    }

    public void SetSponsors(params string[] sponsors) => _sponsors = sponsors;

    public string DisplaySponsor(int sponsorNum) => _sponsors[sponsorNum];

    public bool GetTelemetryData(ref int serialNum,
        out int batteryPercentage, out int distanceDrivenInMeters)
    {
        if (serialNum >= _latestSerialNum) {
            batteryPercentage = _batteryPercentage;
            distanceDrivenInMeters = _distanceDrivenInMeters;
            _latestSerialNum = serialNum;
            return true;
        }
        else {
            batteryPercentage = -1;
            distanceDrivenInMeters = -1;
            serialNum = _latestSerialNum;
            return false;
        }
    }

    public static RemoteControlCar Buy()
    {
        return new RemoteControlCar();
    }
}

public class TelemetryClient
{
    private RemoteControlCar car;

    public TelemetryClient(RemoteControlCar car)
    {
        this.car = car;
    }

    public string GetBatteryUsagePerMeter(int serialNum)
    {
        int bat, dst;
        if (car.GetTelemetryData(ref serialNum, out bat, out dst)) {
            if (bat == 100 && dst == 0) return "no data";
            return $"usage-per-meter={(100-bat)/dst}";
        }
        return "no data";
    }
}
