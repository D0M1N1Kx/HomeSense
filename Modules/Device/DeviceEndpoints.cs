namespace HomeSense.Modules.Device;

public static class DeviceEndpoints
{
    public static void MapDeviceEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("device").WithTags("Device");
    }
}