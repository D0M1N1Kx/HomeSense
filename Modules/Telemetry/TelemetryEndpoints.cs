using HomeSense.Modules.Telemetry.Request;

namespace HomeSense.Modules.Telemetry;

public static class TelemetryEndpoints
{
    public static void MapTelemetryEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("telemetry").WithTags("Telemetry");

        group.MapPost("", async (LogTelemetryRequest req, ITelemetryService service) =>
        {
            await service.LogTelemetryAsync(req);

            return Results.Ok(new
            {
                success = true
            });
        });
    }
}