using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Connectivity.Controllers.FiberService.Validators;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Web.Http;
using AcsApi = Aruba.Interfaces.Connectivity.Acs;
using ReadModel = Aruba.Business.ReadModel;
using DtoAcs = Aruba.Business.DTO.CONNECTIVITY.Acs;
using ReadModelAcs = Aruba.Business.ReadModel.CONNECTIVITY.Acs;

namespace Aruba.WebApi.Connectivity.Controllers.FiberService
{
    public partial class FiberServiceController
    {
        [HttpGet]
        public ApiResponse<ReadModelAcs.FiberServiceRouterInfo> GetFiberServiceRouterInfo(int serviceId)
        {
            var response = new ApiResponse<ReadModelAcs.FiberServiceRouterInfo>();

            try
            {
                var validator = new GetFiberServiceRouterInfoValidator(this);
                validator.Validate(serviceId);

                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                ReadModel.FiberService fiberService = deliveryReadModelInterface.GetFiberService(serviceId);

                var deviceInfo = new ReadModelAcs.FiberServiceRouterInfo
                {
                    RouterStatus = ReadModel.Enums.FiberServiceRouterStatus.Disconnected,
                    CreatedAt = DateTime.Now.ToLocalTime(),
                    AvailableTaskCodes = new List<string>(),
                    FiberServiceOrderCustomerType = fiberService.FiberServiceOrderCustomerTypeId
                };

                var acsApiClient = new AcsApi.ApiClient();

                AcsApi.ApiResult<AcsApi.ConfigurationResult> acsConfiguration = acsApiClient.GetConfiguration(fiberService.OFServiceId);
                acsConfiguration.EnsureSuccess();

                deviceInfo.VoipConfiguration = new ReadModelAcs.FiberServiceVoipConfiguration
                {
                    Uri = acsConfiguration.ResultData.Properties.VoipUri,
                    Registrar = acsConfiguration.ResultData.Properties.VoipRegistrar,
                    DN = acsConfiguration.ResultData.Properties.VoipDN,
                    Username = acsConfiguration.ResultData.Properties.VoipUsername,
                    Cpe = acsConfiguration.ResultData.Properties.ArubaCpe
                };

                string deviceId = acsConfiguration.ResultData.MatchedDeviceId;
                if (!string.IsNullOrWhiteSpace(deviceId))
                {
                    AcsApi.ApiResult<AcsApi.DeviceInfoResult> acsDeviceInfo = acsApiClient.GetDeviceInfo(deviceId);
                    acsDeviceInfo.EnsureSuccess();

                    bool isSessionAlive = false;
                    if (acsDeviceInfo.ResultData.LastSessionTime.HasValue)
                    {
                        TimeSpan sessionAge = DateTime.Now - acsDeviceInfo.ResultData.LastSessionTime.Value.ToLocalTime();

                        TimeSpan sessionAgeThreshold;
                        if (!TimeSpan.TryParse(ConfigurationManager.AppSettings.Get("Fiber.Monitoring.RouterConnectedAcsSessionThreshold"), CultureInfo.InvariantCulture, out sessionAgeThreshold))
                        {
                            sessionAgeThreshold = TimeSpan.FromMinutes(10);
                        }

                        isSessionAlive = sessionAge < sessionAgeThreshold;
                    }

                    deviceInfo.IsDeviceInfoAvailable = true;
                    deviceInfo.CreatedAt = acsDeviceInfo.ResultData.CreationTime?.ToLocalTime() ?? DateTime.MinValue;
                    deviceInfo.LastSyncAt = acsDeviceInfo.ResultData.LastSessionTime?.ToLocalTime();
                    deviceInfo.LastRebootAt = acsDeviceInfo.ResultData.LastRebootTime?.ToLocalTime();
                    deviceInfo.Vendor = acsDeviceInfo.ResultData.Manufacturer;
                    deviceInfo.Model = acsDeviceInfo.ResultData.ModelName;
                    deviceInfo.SerialNumber = acsDeviceInfo.ResultData.SerialNumber;
                    deviceInfo.SoftwareVersion = acsDeviceInfo.ResultData.SoftwareVersion;
                    deviceInfo.MacAddress = acsDeviceInfo.ResultData.Properties.Mac;
                    deviceInfo.Ipv4Address = acsDeviceInfo.ResultData.IpAddress;

                    if (isSessionAlive)
                    {
                        deviceInfo.RouterStatus = ReadModel.Enums.FiberServiceRouterStatus.Connected;
                        deviceInfo.AvailableTaskCodes = deliveryReadModelInterface.GetFiberServiceRouterTasksByModel(acsDeviceInfo.ResultData.Manufacturer, acsDeviceInfo.ResultData.ModelName);
                    }
                }

                response.Body = deviceInfo;
                response.Success = true;
            }
            catch (WorkflowOperationException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.SystemException?.ToString();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_ACS_GETDEVICEINFOERROR);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<ReadModelAcs.FiberServiceRouterRunTaskResponse> FiberServiceRouterRunTask([FromBody] DtoAcs.FiberServiceRouterRunTaskRequest request)
        {
            return ExecuteWorkflow<DtoAcs.FiberServiceRouterRunTaskRequest, ReadModelAcs.FiberServiceRouterRunTaskResponse>(request, new FiberServiceRouterRunTaskValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModelAcs.FiberServicePushVoipSettingsResponse> FiberServicePushVoipSettings([FromBody] DtoAcs.FiberServicePushVoipSettingsRequest request)
        {
            return ExecuteWorkflow<DtoAcs.FiberServicePushVoipSettingsRequest, ReadModelAcs.FiberServicePushVoipSettingsResponse>(request, new FiberServicePushVoipSettingsValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModelAcs.FiberServiceSetArubaCpeResponse> FiberServiceSetArubaCpe([FromBody] DtoAcs.FiberServiceSetArubaCpeRequest request)
        {
            return ExecuteWorkflow<DtoAcs.FiberServiceSetArubaCpeRequest, ReadModelAcs.FiberServiceSetArubaCpeResponse>(request, new FiberServiceSetArubaCpeValidator(this));
        }
    }
}