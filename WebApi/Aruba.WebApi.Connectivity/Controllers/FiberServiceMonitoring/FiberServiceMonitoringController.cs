using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Connectivity.Controllers.FiberServiceMonitoring.Validators;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using AcdcApi = Aruba.Interfaces.Connectivity.Acdc;
using AcsApi = Aruba.Interfaces.Connectivity.Acs;
using DTO = Aruba.Business.DTO;
using RadiusApi = Aruba.Interfaces.Connectivity.Radius;
using RadiusLogApi = Aruba.Interfaces.Connectivity.RadiusLog;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.FiberServiceMonitoring
{
    public class FiberServiceMonitoringController : ApiControllerBase
    {
        public ApiResponse<ReadModel.FiberServiceAcdcStatusResult> GetAcdcStatus(int serviceId)
        {
            var response = new ApiResponse<ReadModel.FiberServiceAcdcStatusResult>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(serviceId);
                if (service == null)
                {
                    return new ApiResponse<ReadModel.FiberServiceAcdcStatusResult>(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_SERVICENOTEXIST);
                }

                if (service.Provider != ReadModel.Enums.FiberServiceProvider.OpenFiber)
                {
                    return new ApiResponse<ReadModel.FiberServiceAcdcStatusResult>(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICEMONITORING_ACDC_PROVIDERNOTSUPPORTED);
                }

                var acdcApiClient = new AcdcApi.ApiClient();

                ReadModel.FiberServiceAcdcStatusResult result = null;
                if (!string.IsNullOrWhiteSpace(service.OFServiceId))
                {
                    AcdcApi.ApiResult acdcServiceStatus = acdcApiClient.CheckServiceStatus(service.OFServiceId);
                    acdcServiceStatus.EnsureSuccess();

                    result = acdcServiceStatus.ResultData;
                }

                response.Body = result ?? new ReadModel.FiberServiceAcdcStatusResult();
                response.Success = true;
            }
            catch (WorkflowOperationException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.SystemException?.ToString();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICEMONITORING_ACDC_GETSTATUS_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.FiberServiceAcsStatusResult> GetAcsStatus(int serviceId)
        {
            var response = new ApiResponse<ReadModel.FiberServiceAcsStatusResult>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(serviceId);
                if (service == null)
                {
                    return new ApiResponse<ReadModel.FiberServiceAcsStatusResult>(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_SERVICENOTEXIST);
                }

                var acsApiClient = new AcsApi.ApiClient();

                var result = new ReadModel.FiberServiceAcsStatusResult();
                if (!string.IsNullOrWhiteSpace(service.OFServiceId))
                {
                    AcsApi.ApiResult<AcsApi.ServiceStatusResult> acsServiceStatus = acsApiClient.CheckServiceStatus(service.OFServiceId);
                    acsServiceStatus.EnsureSuccess();

                    result.IsAcsActive = acsServiceStatus.ResultData.IsDevicePresent;

                    if (acsServiceStatus.ResultData.IsDevicePresent)
                    {
                        AcsApi.ApiResult<AcsApi.DeviceInfoResult> acsDeviceInfo = acsApiClient.GetDeviceInfo(acsServiceStatus.ResultData.DeviceId);
                        acsDeviceInfo.EnsureSuccess();

                        result.RouterFullName = $"{acsDeviceInfo.ResultData.Manufacturer} {acsDeviceInfo.ResultData.ModelName}";
                    }
                }

                response.Body = result;
                response.Success = true;
            }
            catch (WorkflowOperationException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.SystemException?.ToString();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICEMONITORING_ACS_GETSTATUS_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.FiberServiceRadiusStatusResult> GetRadiusStatus(int serviceId)
        {
            var response = new ApiResponse<ReadModel.FiberServiceRadiusStatusResult>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(serviceId);
                if (service == null)
                {
                    return new ApiResponse<ReadModel.FiberServiceRadiusStatusResult>(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_SERVICENOTEXIST);
                }

                var radiusLogApiClient = new RadiusLogApi.ApiClient();

                ReadModel.FiberServiceRadiusStatusResult result = null;
                if (!string.IsNullOrWhiteSpace(service.OFServiceId))
                {
                    RadiusLogApi.ApiResult<ReadModel.FiberServiceRadiusStatusResult> radiusServiceStatus = radiusLogApiClient.GetServiceStatuses(service.OFServiceId);
                    radiusServiceStatus.EnsureSuccess();

                    result = radiusServiceStatus.ResultData;
                }

                response.Body = result ?? new ReadModel.FiberServiceRadiusStatusResult { RadiusStatuses = new List<ReadModel.FiberServiceRadiusStatus>() };
                response.Success = true;
            }
            catch (WorkflowOperationException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.SystemException?.ToString();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICEMONITORING_RADIUS_GETSTATUS_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<List<ReadModel.FiberServiceIpAddressInfo>> GetIpAddressInfo(int serviceId)
        {
            var response = new ApiResponse<List<ReadModel.FiberServiceIpAddressInfo>>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(serviceId);
                ReadModel.FiberServiceIpProvisioningState ipProvisioningState = deliveryReadModelInterface.GetFiberServiceIpProvisioningState(serviceId);

                response.Body = deliveryReadModelInterface.GetFiberServiceIpAddresses(serviceId).Select(address => new ReadModel.FiberServiceIpAddressInfo
                {
                    Type = address.AddressType,
                    Address = address.Address,
                    IsStatic = true
                }).ToList();

                List<ReadModel.FiberServiceIpAddressInfo> results = response.Body;

                if (!service.ActivatedOnUtc.HasValue)
                {
                    if (ipProvisioningState.IsCgnatEnabled && !results.Any(address => address.Type == ReadModel.Enums.FiberServiceIpAddressType.Cgnat))
                    {
                        results.Add(new ReadModel.FiberServiceIpAddressInfo
                        {
                            Type = ReadModel.Enums.FiberServiceIpAddressType.Cgnat,
                            Address = null, // address is no assigned yet, but will be later
                            IsStatic = true
                        });
                    }

                    if (ipProvisioningState.StaticIpv4ServiceStatus != ReadModel.Enums.ServiceStatuses.NotActive && !results.Any(address => address.Type == ReadModel.Enums.FiberServiceIpAddressType.Ipv4))
                    {
                        results.Add(new ReadModel.FiberServiceIpAddressInfo
                        {
                            Type = ReadModel.Enums.FiberServiceIpAddressType.Ipv4,
                            Address = null, // address is no assigned yet, but will be later
                            IsStatic = true
                        });
                    }

                    if (ipProvisioningState.StaticIpv6ServiceStatus != ReadModel.Enums.ServiceStatuses.NotActive && !results.Any(address => address.Type == ReadModel.Enums.FiberServiceIpAddressType.Ipv6))
                    {
                        results.Add(new ReadModel.FiberServiceIpAddressInfo
                        {
                            Type = ReadModel.Enums.FiberServiceIpAddressType.Ipv6,
                            Address = null, // address is no assigned yet, but will be later
                            IsStatic = true
                        });
                    }
                }

                // if no static IPv4 or CGNAT assigned then try to get the dynamic IPv4 from Radius (but not when fiber deactivation has already started)
                bool canCheckDynamicIp = !results.Any(address => address.Type == ReadModel.Enums.FiberServiceIpAddressType.Ipv4 || address.Type == ReadModel.Enums.FiberServiceIpAddressType.Cgnat);
                if (canCheckDynamicIp && service.DeactivationRequestedOnUtc.HasValue)
                {
                    ReadModel.FiberServiceWorkOrder deactivationWorkOrder = deliveryReadModelInterface.GetFiberServiceActiveWorkOrder(serviceId, DTO.Enums.FiberServiceWorkOrderType.Deactivation);
                    canCheckDynamicIp = deactivationWorkOrder.IsRadiusProcessed != true;
                }

                if (canCheckDynamicIp)
                {
                    var radiusLogApiClient = new RadiusLogApi.ApiClient();
                    RadiusLogApi.ApiResult<ReadModel.FiberServiceRadiusStatusResult> radiusLogResult = radiusLogApiClient.GetLastStatusUpdate(service.OFServiceId);
                    radiusLogResult.EnsureSuccess();

                    results.Add(new ReadModel.FiberServiceIpAddressInfo
                    {
                        Type = ReadModel.Enums.FiberServiceIpAddressType.Ipv4,
                        Address = radiusLogResult.ResultData.RadiusStatuses?.FirstOrDefault()?.FramedIpAddress,
                        IsStatic = false
                    });
                }

                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICEMONITORING_SERVICES_GETIPADDRESSINFOEXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.FiberServiceRadiusEventsResult> GetRadiusEvents([FromUri] DTO.GetRadiusEventsParameters request)
        {
            var response = new ApiResponse<ReadModel.FiberServiceRadiusEventsResult>();

            try
            {
                var validator = new GetRadiusEventsValidator(this);
                validator.Validate(request);

                ReadModel.FiberServiceKit kit = null;
                if (!string.IsNullOrWhiteSpace(request.Kit))
                {
                    var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                    kit = deliveryReadModelInterface.GetFiberServiceKits(request.Kit).Single();
                }

                var radiusLogApiClient = new RadiusLogApi.ApiClient();

                var radiusChecks = radiusLogApiClient.GetRadiusEvents(
                    callingStationId: request.CallingStationId,
                    cvlan: request.Cvlan,
                    svlan: request.Svlan,
                    macAddress: request.MacAddress,
                    userPort: kit?.UserPort,
                    nasIdentifiers: kit != null ? new List<string> { kit.PrimaryNasIdentifier, kit.SecondaryNasIdentifier } : null,
                    startDateUtc: request.StartDateUtc,
                    endDateUtc: request.EndDateUtc,
                    from: request.CurrentPage,
                    size: request.PageSize);
                response.Body = radiusChecks.ResultData;

                radiusChecks.EnsureSuccess();
                response.Success = true;
            }
            catch (WorkflowOperationException oex)
            {
                response.SetMessageCode(oex.MessageCode);
                response.ExceptionMessage = oex.ToString();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICEMONITORING_GETRADIUSEVENTSEXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.FiberServiceRadiusUserInfo> GetRadiusUserInfo(int serviceId)
        {
            var response = new ApiResponse<ReadModel.FiberServiceRadiusUserInfo>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(serviceId);
                if (service == null)
                {
                    return new ApiResponse<ReadModel.FiberServiceRadiusUserInfo>(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_SERVICENOTEXIST);
                }

                var radiusApiClient = new RadiusApi.ApiClient();

                ReadModel.FiberServiceRadiusUserInfo result = null;
                if (!string.IsNullOrWhiteSpace(service.OFServiceId))
                {
                    RadiusApi.ApiResult2<RadiusApi.UserResult> radiusUser = radiusApiClient.GetUser(service.OFServiceId);
                    if (!radiusUser.IsSuccess && (!radiusUser.IsApiResponse || radiusUser.ResponseStatus != System.Net.HttpStatusCode.NotFound))
                    {
                        radiusUser.EnsureSuccess();
                    }

                    RadiusApi.ApiResult2<RadiusApi.DefaultDnsResult> radiusDefaultDns = null;
                    if (radiusUser.IsSuccess)
                    {
                        radiusDefaultDns = radiusApiClient.GetDefaultDns(service.OFServiceId);
                        if (!radiusDefaultDns.IsSuccess && (!radiusDefaultDns.IsApiResponse || radiusDefaultDns.ResponseStatus != System.Net.HttpStatusCode.NotFound))
                        {
                            radiusDefaultDns.EnsureSuccess();
                        }
                    }

                    result = new ReadModel.FiberServiceRadiusUserInfo
                    {
                        Username = radiusUser.ResultData?.Username,
                        GroupName = radiusUser.ResultData?.Groupname,
                        StaticIpv4Address = radiusUser.ResultData?.Ipv4,
                        StaticIpv6Address = radiusUser.ResultData?.Ipv6,
                        IsCustomDnsSet = radiusDefaultDns?.ResultData != null,
                        PrimaryIpv4DnsAddress = radiusDefaultDns?.ResultData?.DnsIpv4Primary,
                        SecondaryIpv4DnsAddress = radiusDefaultDns?.ResultData?.DnsIpv4Secondary,
                        PrimaryIpv6DnsAddress = radiusDefaultDns?.ResultData?.DnsIpv6Primary,
                        SecondaryIpv6DnsAddress = radiusDefaultDns?.ResultData?.DnsIpv6Secondary
                    };
                }

                response.Body = result ?? new ReadModel.FiberServiceRadiusUserInfo();
                response.Success = true;
            }
            catch (WorkflowOperationException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.SystemException?.ToString();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICEMONITORING_RADIUS_GETUSERINFO_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }
    }
}