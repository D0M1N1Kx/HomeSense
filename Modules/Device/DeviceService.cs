using HomeSense.Data;
using HomeSense.Modules.Device.Requests;
using HomeSense.Modules.Device.Responses;
using Microsoft.EntityFrameworkCore;

namespace HomeSense.Modules.Device;

public class DeviceService : IDeviceService
{
    private readonly AppDbContext _db;

    public DeviceService(AppDbContext db)
    {
        _db = db;
    }
    
    public async Task<DeviceInitResponse> InitAsync(DeviceInitRequest req)
    {
        var device = await _db.Devices
            .FirstOrDefaultAsync(d => d.MacAddress == req.MacAddress && d.IsEnabled)
            ?? throw new KeyNotFoundException();
        
        device.LastSeenUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return new DeviceInitResponse
        {
            RoomName = device.RoomName,
            ReadingIntervalSec = device.ReadingIntervalSec,
        };
    }

    public Task AddAsync(AddDeviceRequest req)
    {
        throw new NotImplementedException();
    }
}