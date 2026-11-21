using System.ComponentModel.DataAnnotations;

namespace HomeSense.Modules.Device.Requests;

public class DeviceInitRequest
{
    [Required]
    [RegularExpression(@"^([0-9A-Fa-f]{2}:){5}[0-9A-Fa-f]{2}$", ErrorMessage = "Invalid MAC address format.")]
    public string MacAddress { get; set; } = string.Empty;
}