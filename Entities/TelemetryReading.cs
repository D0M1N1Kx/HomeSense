namespace HomeSense.Entities;

public class TelemetryReading
{
    public long Id { get; set; }
    public int DeviceId { get; set; }
    public double TemperatureC { get; set; }
    public double HumidityPercent { get; set; }
    public DateTime RecordedAtUtc { get; set; }

    public Device Device { get; set; } = null!;
}