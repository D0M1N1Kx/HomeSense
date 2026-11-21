namespace HomeSense.Entities;

public class Device
{
    public int Id { get; set; }
    public string MacAddress { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public string RoomName { get; set; } = string.Empty;
    public int ReadingIntervalSec { get; set; } = 30;
    public bool IsEnabled { get; set; } = true;
    public DateTime? LastSeenUtc { get; set; }

    public ICollection<TelemetryReading> Readings { get; set; } = [];
}