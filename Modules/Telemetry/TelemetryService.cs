using HomeSense.Data;
using HomeSense.Entities;
using HomeSense.Handlers.Exceptions;
using HomeSense.Modules.Telemetry.Request;
using Microsoft.EntityFrameworkCore;

namespace HomeSense.Modules.Telemetry;

public class TelemetryService : ITelemetryService
{
    private readonly AppDbContext _db;
    
    public TelemetryService(AppDbContext db)
    {
        _db = db;
    }

    public async Task LogTelemetryAsync(LogTelemetryRequest req)
    {
        var device = await _db.Devices
            .FirstOrDefaultAsync(d => d.MacAddress == req.MacAddress && d.IsEnabled)
            ?? throw new ForbiddenException("Device not found or not enabled.");

        var telemetry = new TelemetryReading
        {
            DeviceId = device.Id,
            TemperatureC = req.TemperatureC,
            HumidityPercent = req.HumidityPercent,
            RecordedAtUtc = DateTime.UtcNow
        };
        
        await _db.TelemetryReadings.AddAsync(telemetry);
        await _db.SaveChangesAsync();
    }

    public async Task<List<TelemetryReading>> GetTelemetryReadingsAsync()
    {
        return await _db.TelemetryReadings.ToListAsync();
    }
}