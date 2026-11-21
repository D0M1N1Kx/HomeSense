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

        group.MapGet("", async (ITelemetryService service) =>
        {
            var telemetries = await service.GetTelemetryReadingsAsync();

            return Results.Ok(new
            {
                success = true,
                telemetries
            });
        });
    }
}