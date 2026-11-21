using HomeSense.Modules.Device.Requests;

namespace HomeSense.Modules.Device;

public static class DeviceEndpoints
{
    public static void MapDeviceEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("device").WithTags("Device");

        group.MapPost("/init", async (DeviceInitRequest req, IDeviceService service) =>
        {
            var device = await service.InitAsync(req);
            
            return Results.Ok(new
            {
                success = true,
                device
            });
        });

        group.MapPost("/new", async (AddDeviceRequest req, IDeviceService service) =>
        {
            await service.AddAsync(req);
            
            return Results.Ok(new
            {
                success = true
            });
        });
    }
}