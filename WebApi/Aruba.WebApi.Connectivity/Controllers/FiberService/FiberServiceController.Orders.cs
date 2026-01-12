using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Connectivity.Controllers.FiberService.Validators;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.FiberService
{
    public partial class FiberServiceController
    {
        public ApiResponse<ReadModel.FiberOrderResult> GetOrders([FromUri] DTO.FiberOrderFilterParameters filterParameters)
        {
            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

                bool lookForServices = !string.IsNullOrEmpty(filterParameters.Login) || !string.IsNullOrEmpty(filterParameters.OFResourceId)
                    || !string.IsNullOrEmpty(filterParameters.OFServiceId) || !string.IsNullOrEmpty(filterParameters.ContactLastName)
                    || !string.IsNullOrEmpty(filterParameters.OrderCodeOlo) || !string.IsNullOrEmpty(filterParameters.ConnectivityStatusIds)
                    || !string.IsNullOrEmpty(filterParameters.InternalStatusIds) || !string.IsNullOrEmpty(filterParameters.ActivationTypeIds)
                    || !string.IsNullOrEmpty(filterParameters.Svlan) || !string.IsNullOrEmpty(filterParameters.Pop)
                    || filterParameters.HasVoiceService.HasValue || filterParameters.VoiceStatus.HasValue || !string.IsNullOrEmpty(filterParameters.VoiceClientId)
                    || !string.IsNullOrEmpty(filterParameters.VoiceNumberPortability) || !string.IsNullOrEmpty(filterParameters.VoicePhoneNumber)
                    || !string.IsNullOrEmpty(filterParameters.ProviderCode) || !string.IsNullOrEmpty(filterParameters.ConnectionTypeCode)
                    || filterParameters.DACDateTo.HasValue || filterParameters.DACDateFrom.HasValue
                    || filterParameters.ActivationDateFrom.HasValue || filterParameters.ActivationDateTo.HasValue
                    || filterParameters.ActivationRequestDateFrom.HasValue || filterParameters.ActivationRequestDateTo.HasValue || filterParameters.IPV4Static.HasValue
                    || filterParameters.CustomerDocumentId.HasValue || filterParameters.ActivationProblemTypeId.HasValue || filterParameters.OrderCustomerType.HasValue;

                List<ReadModel.FiberServiceBasicInfo> services = null;
                if (lookForServices)
                {
                    services = deliveryReadModelInterface.GetFiberServices(filterParameters.OFResourceId, filterParameters.OFServiceId, filterParameters.Login, filterParameters.ContactLastName, filterParameters.OrderCodeOlo, filterParameters.CustomerDocumentId,
                        filterParameters.ConnectivityStatusIds, filterParameters.InternalStatusIds, filterParameters.ActivationTypeIds, null, filterParameters.Pop, filterParameters.Svlan, filterParameters.ProviderCode, filterParameters.ConnectionTypeCode,
                        filterParameters.ActivationDateFrom, filterParameters.ActivationDateTo, filterParameters.ActivationRequestDateFrom, filterParameters.ActivationRequestDateTo, filterParameters.DACDateFrom, filterParameters.DACDateTo, filterParameters.IPV4Static,
                        filterParameters.HasVoiceService, filterParameters.VoiceStatus, filterParameters.VoiceClientId, filterParameters.VoiceNumberPortability, filterParameters.VoicePhoneNumber, (int?)filterParameters.OrderCustomerType, (int?)filterParameters.ActivationProblemTypeId);
                }

                if (services?.Count == 0)
                {
                    return new ApiResponse<ReadModel.FiberOrderResult>
                    {
                        Success = true,
                        Body = new ReadModel.FiberOrderResult
                        {
                            Orders = new List<ReadModel.FiberOrder>(),
                            CurrentPage = filterParameters.CurrentPage,
                            TotalRecord = 0
                        }
                    };
                }

                string serviceIds = services?.Count > 0 ? string.Join(",", services.Select(service => service.ServiceId)) : null;

                int? technorailQueryTimeoutSec = ConfigurationManager.AppSettings.Get("FiberApi.GetOrders.TechnorailQueryTimeoutSec").ToIntNull();

                ReadModel.FiberOrderBasicInfoResult ordersSearchResult = technoServReadModelInterface.GetFiberOrders(filterParameters.OrderId, filterParameters.Login, serviceIds, null, filterParameters.OrderType, filterParameters.IsPaid,
                    null, null, null, filterParameters.PaymentTypeIds, filterParameters.OrderDateFrom, filterParameters.OrderDateTo, filterParameters.OrderCustomerType, filterParameters.SortBy,
                    filterParameters.SortMode, filterParameters.CurrentPage, filterParameters.PageSize, queryTimeoutSec: technorailQueryTimeoutSec);

                if (services == null && ordersSearchResult.Orders.Count > 0)
                {
                    serviceIds = string.Join(",", ordersSearchResult.Orders.Select(order => order.ServiceId));
                    services = deliveryReadModelInterface.GetFiberServices(serviceIds: serviceIds);
                }

                var result = new List<ReadModel.FiberOrder>();
                if (services != null)
                {
                    foreach (ReadModel.FiberOrderBasicInfo order in ordersSearchResult.Orders)
                    {
                        ReadModel.FiberServiceBasicInfo correlatedService = services.SingleOrDefault(service => service.ServiceId == order.ServiceId);

                        if (correlatedService != null)
                        {
                            result.Add(new ReadModel.FiberOrder
                            {
                                OrderId = order.OrderId,
                                OrderDate = order.OrderDate,
                                ServiceId = order.ServiceId,
                                OrderType = order.OrderType,
                                Login = correlatedService.Login,
                                ContactLastName = correlatedService.ContactLastName,
                                FiberServiceType = correlatedService.FiberServiceType,
                                ConnectivityStatus = correlatedService.ConnectivityStatus,
                                InternalStatus = correlatedService.InternalStatus,
                                ActivationType = correlatedService.ActivationType,
                                Active = order.Active,
                                Canceled = order.Canceled,
                                Paid = order.Paid,
                                PaymentType = order.PaymentType,
                                ActivatedOnUtc = correlatedService.ActivatedOnUtc,
                                AreaCode = correlatedService.AreaCode,
                                RouterTypeCode = correlatedService.RouterTypeCode,
                                DescrAnagrafica = order.DescrAnagrafica,
                                ActivationAppointmentDate = correlatedService.ActivationAppointmentDate,
                                ActivationRequestedOnUtc = correlatedService.ActivationRequestedOnUtc,
                                HasStaticIPV4 = correlatedService.HasStaticIPV4,
                                VoiceStatus = correlatedService.VoiceStatus,
                                DeactivatedOnUtc = correlatedService.DeactivatedOnUtc,
                                Provider = correlatedService.Provider,
                                ConnectionType = correlatedService.ConnectionType,
                                FiberServiceVoiceActivationType = correlatedService.FiberServiceVoiceActivationType,
                                CustomerType = order.CustomerType,
                                RadiusProfileCode = correlatedService.RadiusProfileCode,
                                MaxDownloadMbps = correlatedService.MaxDownloadMbps,
                                MaxUploadMbps = correlatedService.MaxUploadMbps,
                                MiseVoucherCode = correlatedService.MiseVoucherCode,
                                MiseVoucherRequestDate = correlatedService.MiseVoucherRequestDate,
                                ActivationProvinceCode = correlatedService.ActivationProvinceCode,
                                OFResourceId = correlatedService.OFResourceId,
                                Pop = correlatedService.Pop,
                                Kit = correlatedService.Kit,
                                Svlan = correlatedService.Svlan,
                                ActivationWorkOrderCodeOLO = correlatedService.ActivationWorkOrderCodeOLO,
                                FiberServiceOrderCustomerType = correlatedService.FiberServiceOrderCustomerType,
                                FiberServiceDeactivationReason = correlatedService.FiberServiceDeactivationReason
                            });
                        }
                    }
                }

                return new ApiResponse<ReadModel.FiberOrderResult>
                {
                    Success = true,
                    Body = new ReadModel.FiberOrderResult
                    {
                        Orders = result,
                        CurrentPage = ordersSearchResult.CurrentPage,
                        TotalRecord = ordersSearchResult.TotalRecord
                    }
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReadModel.FiberOrderResult>(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_ORDERS_GETORDERSEXCEPTION)
                {
                    ExceptionMessage = ex.ToString()
                };
            }
        }

        [HttpGet]
        public ApiResponse<ReadModel.FiberServiceCustomOrderProductsInfoResponse> GetCustomOrderProductsInfo(int serviceId)
        {
            var response = new ApiResponse<ReadModel.FiberServiceCustomOrderProductsInfoResponse>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                var fiberService = deliveryReadModelInterface.GetFiberService(serviceId);
                if (fiberService == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);
                }

                if (IsCustomer && UserContext.UserName != fiberService.Login)
                {
                    response.Body = null;
                    response.Success = false;
                    return response;
                }

                var technoReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                response.Body = technoReadModelInterface.GetCustomOrderProductsInfo(fiberService.ServiceID, (int)DTO.Enums.ServiceType.Fiber);

                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_SERVICES_GETCUSTOMORDERARTICLESINFO);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberServiceCreateCustomOrderResponse> CreateCustomOrder([FromBody] DTO.FiberServiceCreateCustomOrderRequest request)
        {
            return ExecuteWorkflow<DTO.FiberServiceCreateCustomOrderRequest, ReadModel.FiberServiceCreateCustomOrderResponse>(request, new FiberServiceCreateCustomOrderValidator(this));
        }

        [HttpGet]
        public ApiResponse<List<ReadModel.FiberServiceOrder>> GetServiceOrders(int serviceId)
        {
            var response = new ApiResponse<List<ReadModel.FiberServiceOrder>>();

            try
            {
                var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

                int? technorailQueryTimeoutSec = ConfigurationManager.AppSettings.Get("FiberApi.GetServiceOrders.TechnorailQueryTimeoutSec").ToIntNull();

                response.Body = technoServReadModelInterface.GetFiberServiceOrders(serviceId, queryTimeoutSec: technorailQueryTimeoutSec);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_GETSERVICEORDERS);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }
    }
}