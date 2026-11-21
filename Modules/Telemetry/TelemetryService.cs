using HomeSense.Data;

namespace HomeSense.Modules.Telemetry;

public class TelemetryService : ITelemetryService
{
    private readonly AppDbContext _db;
    
    public TelemetryService(AppDbContext db)
    {
        _db = db;
    }
}