using System.ComponentModel.DataAnnotations;

namespace HomeSense.Modules.Device.Requests;

public class AddDeviceRequest
{
    [Required]
    [MinLength(17)]
    [MaxLength(17)]
    [RegularExpression(@"^([0-9A-Fa-f]{2}:){5}[0-9A-Fa-f]{2}$", ErrorMessage = "Invalid MAC address format.")]
    public string MacAddress { get; set; } = string.Empty;
    
    [Required]
    [MinLength(2)]
    [MaxLength(64, ErrorMessage = "RoomName cannot be longer than 64 characters.")]
    public string RoomName { get; set; } = string.Empty;

    [Required] public int ReadingIntervalSec { get; set; } = 30;
}