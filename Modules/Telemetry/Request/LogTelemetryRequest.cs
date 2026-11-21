using System.ComponentModel.DataAnnotations;

namespace HomeSense.Modules.Telemetry.Request;

public class LogTelemetryRequest
{
    [Required]
    [MinLength(17)]
    [RegularExpression(@"^([0-9A-Fa-f]{2}:){5}[0-9A-Fa-f]{2}$", ErrorMessage = "Invalid MAC address format.")]
    public string MacAddress { get; set; } = string.Empty;
    
    [Required]
    public double TemperatureC { get; set; }
    
    [Required]
    public double HumidityPercent { get; set; }
}