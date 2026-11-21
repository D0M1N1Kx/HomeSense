using HomeSense.Modules.Device.Requests;
using HomeSense.Modules.Device.Responses;

namespace HomeSense.Modules.Device;

public interface IDeviceService
{
    Task<DeviceInitResponse> InitAsync(DeviceInitRequest req);
    Task AddAsync(AddDeviceRequest req);
}