using System.ComponentModel.DataAnnotations;

namespace HomeSense.Modules.Device.Requests;

public class DeviceInitRequest
{
    [Required]
    [MinLength(17)]
    [MaxLength(17)]
    [RegularExpression(@"^([0-9A-Fa-f]{2}:){5}[0-9A-Fa-f]{2}$", ErrorMessage = "Invalid MAC address format.")]
    public string MacAddress { get; set; } = string.Empty;
}