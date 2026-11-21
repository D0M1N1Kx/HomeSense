using System.Data;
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
            ?? throw new KeyNotFoundException("Device not found with this MAC address.");
        
        device.LastSeenUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return new DeviceInitResponse
        {
            RoomName = device.RoomName,
            ReadingIntervalSec = device.ReadingIntervalSec,
        };
    }

    public async Task AddAsync(AddDeviceRequest req)
    {
        var exists = await _db.Devices.AnyAsync(d => d.MacAddress == req.MacAddress);
        if (exists)
            throw new DuplicateNameException("Device already exists with this MAC address.");

        var device = new Entities.Device
        {
            MacAddress = req.MacAddress,
            RoomName = req.RoomName,
            ReadingIntervalSec = req.ReadingIntervalSec,
            LastSeenUtc = DateTime.UtcNow
        };
        
        await _db.Devices.AddAsync(device);
        await _db.SaveChangesAsync();
    }

    public async Task<List<Entities.Device>> GetEnabledDevicesAsync()
    {
        var devices = await _db.Devices
            .Where(d => d.IsEnabled)
            .ToListAsync();

        return devices;
    }
}