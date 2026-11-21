namespace HomeSense.Modules.Telemetry;

public static class TelemetryEndpoints
{
    public static void MapTelemetryEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("telemetry").WithTags("Telemetry");
    }
}