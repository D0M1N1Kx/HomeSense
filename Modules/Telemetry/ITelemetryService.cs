using HomeSense.Modules.Telemetry.Request;

namespace HomeSense.Modules.Telemetry;

public interface ITelemetryService
{
    Task LogTelemetryAsync(LogTelemetryRequest req);
}