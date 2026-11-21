namespace HomeSense.Modules.Device.Responses;

public class DeviceInitResponse
{
    public string RoomName { get; set; } = string.Empty;
    public int ReadingIntervalSec { get; set; } = 30;
    //public string ApiKey { get; set; } = string.Empty;
}