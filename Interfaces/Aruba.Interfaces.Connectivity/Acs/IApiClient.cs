namespace Aruba.Interfaces.Connectivity.Acs
{
    public interface IApiClient
    {
        ApiResult AddToVoiceGroup(string deviceId);
        ApiResult AddToVoiceGroup(string deviceId, string group);
        ApiResult AddVoipConfiguration(string provisioningCode, string virtualNumber, string uri, string password);
        ApiResult AddVoipConfiguration(string provisioningCode, string domain, string DN, string uri, string username, string password);
        ApiResult RemoveVoipConfiguration(string provisioningCode);
        ApiResult<ServiceStatusResult> CheckServiceStatus(string provisioningCode);
        ApiResult CreateConfiguration(string provisioningCode, string profile, string pop, string kit, int svlan, int cvlan, bool isCpePresent, string tenant = null);
        ApiResult DeleteConfiguration(string provisioningCode);
        ApiResult DeviceReprovision(string deviceId);
        ApiResult PatchConfiguration(string provisioningCode, string profile, string pop, string kit, int svlan, int cvlan);
        ApiResult SetArubaCpe(string provisioningCode, bool isCpePresent);
        ApiResult RemoveFromVoiceGroup(string deviceId);
        ApiResult<DeviceInfoResult> GetDeviceInfo(string deviceId);
        ApiResult ExecuteTemplate(string deviceId, string templateName, string taskName);
    }
}