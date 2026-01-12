using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Connectivity.Controllers.FiberService.Validators;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.FiberService
{
    public partial class FiberServiceController : ApiControllerBase
    {
        public ApiResponse<ReadModel.FiberServiceWorkOrderResult> GetWorkOrders([FromUri] DTO.FiberServiceWorkOrderFilterParameters filterParameters)
        {
            var response = new ApiResponse<ReadModel.FiberServiceWorkOrderResult>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                response.Body = deliveryReadModelInterface.GetFiberServiceWorkOrders(filterParameters.ServiceId, filterParameters.WorkOrderType, filterParameters.OrderCodeOLO, filterParameters.OrderId,
                     filterParameters.SortBy, filterParameters.SortMode, filterParameters.CurrentPage, filterParameters.PageSize);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_WORKORDERS_GETWORKORDERSEXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.FiberServiceWorkOrder> GetActiveWorkOrder(int serviceId, DTO.Enums.FiberServiceWorkOrderType workOrderType)
        {
            var response = new ApiResponse<ReadModel.FiberServiceWorkOrder>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                response.Body = deliveryReadModelInterface.GetFiberServiceActiveWorkOrder(serviceId, workOrderType);
                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_WORKORDERS_GETACTIVEWORKORDEREXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.FiberServiceOperationResult> GetOperations([FromUri] DTO.FiberServiceOperationFilterParameters filterParameters)
        {
            var response = new ApiResponse<ReadModel.FiberServiceOperationResult>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                response.Body = deliveryReadModelInterface.GetFiberServiceOperations(filterParameters.ServiceId, filterParameters.WorkOrderId, filterParameters.EventType, filterParameters.OrderCodeOLO,
                    filterParameters.SortBy, filterParameters.SortMode, filterParameters.CurrentPage, filterParameters.PageSize);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_OPERATIONS_GETOPERATIONSEXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.FiberServiceOperationPayloads> GetOperationPayloads(int operationId)
        {
            var response = new ApiResponse<ReadModel.FiberServiceOperationPayloads>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                response.Body = deliveryReadModelInterface.GetFiberServiceOperationPayloads(operationId);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_OPERATIONS_GETOPERATIONEXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.FiberService> GetService(int? serviceId, int? orderId = null)
        {
            var response = new ApiResponse<ReadModel.FiberService>();

            try
            {
                if (!serviceId.HasValue && orderId.HasValue)
                {
                    var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

                    ReadModel.FiberOrderInfo orderInfo = technoServReadModelInterface.GetFiberOrderInfo(orderId.Value);
                    if (orderInfo != null)
                    {
                        serviceId = orderInfo.ServiceId;
                    }
                }

                if (serviceId.HasValue)
                {
                    var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                    ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(serviceId.Value);
                    if (IsCustomer && UserContext.UserName != service.Login)
                    {
                        service = null;
                    }

                    response.Body = service;
                }

                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_SERVICES_GETSERVICEEXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.FiberAutoRenewInfo> GetAutoRenewInfo(int serviceId)
        {
            var response = new ApiResponse<ReadModel.FiberAutoRenewInfo>();

            try
            {
                var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

                response.Body = technoServReadModelInterface.GetFiberInfoAutoRenew(serviceId);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_SERVICES_GETAUTORENEWEXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.FiberServiceRenewInfo> GetRenewInfo(int serviceId)
        {
            var response = new ApiResponse<ReadModel.FiberServiceRenewInfo>();

            try
            {
                var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                ReadModel.FiberAutoRenewInfo autoRenewInfo = technoServReadModelInterface.GetFiberInfoAutoRenew(serviceId);
                int lastOrderId = technoServReadModelInterface.GetFiberLastOrderId(serviceId);
                ReadModel.FiberOrderInfo orderInfo = technoServReadModelInterface.GetFiberOrderInfo(lastOrderId);
                ReadModel.FiberServiceBillingRate billingRate = deliveryReadModelInterface.GetFiberServiceBillingRates(serviceId).Single();

                response.Body = new ReadModel.FiberServiceRenewInfo
                {
                    AutoPaymentDeviceId = autoRenewInfo?.DeviceId,
                    AutoPaymentDeviceType = autoRenewInfo?.DeviceType,
                    AutoPaymentEnabled = autoRenewInfo?.Enabled,
                    IsLastOrderPaid = orderInfo.IsPaid,
                    LastOrderDate = orderInfo.OrderDate,
                    BillingRateCode = billingRate.Code,
                    IsStandardBillingRate = billingRate.IsStandard
                };
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_SERVICES_GETRENEWINFOEXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.CustomerInfoContactData> GetBillingData(int serviceId)
        {
            var response = new ApiResponse<ReadModel.CustomerInfoContactData>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(serviceId);

                if (service != null)
                {
                    var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
                    var invoiceReadModelInterface = new INVOICE_ReadModelInterface(UserContext);

                    ReadModel.InvoiceData invoiceData = invoiceReadModelInterface.GetInvoicingData(service.Login, UserContext.CompanyID, ReadModel.enums.InvoiceServiceType.Fiber, service.ServiceID);

                    if (invoiceData != null)
                    {
                        response.Body = custReadModelInterface.MapInvoiceDataToCustomerInfoContactData(invoiceData);
                    }
                }

                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_SERVICES_GETBILLINGDATAEXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.FiberServiceInActivationResult> GetFiberServicesInActivation([FromUri] DTO.FiberServiceInActivationFilterParameters filterParameters)
        {
            var response = new ApiResponse<ReadModel.FiberServiceInActivationResult>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                response.Body = deliveryReadModelInterface.GetFiberServiceInActivation(
                    connectivityServiceStatusIds: filterParameters.ConnectivityServiceStatusIds,
                    internalStatusIds: filterParameters.InternalStatusIds,
                    isActivationAppointmentDateConfirmed: filterParameters.IsActivationAppointmentDateConfirmed,
                    areaCode: filterParameters.AreaCode,
                    providerCode: filterParameters.ProviderCode,
                    activationTypeIds: filterParameters.ActivationTypeIds,
                    activationRequestDateFrom: filterParameters.ActivationRequestDateFrom,
                    activationRequestDateTo: filterParameters.ActivationRequestDateTo,
                    DACDateFrom: filterParameters.DacDateFrom,
                    DACDateTo: filterParameters.DacDateTo,
                    orderCustomerType: filterParameters.OrderCustomerType,
                    sortBy: filterParameters.SortBy,
                    sortMode: filterParameters.SortMode,
                    currentPage: filterParameters.CurrentPage,
                    pageSize: filterParameters.PageSize
                );
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_SERVICES_GETINACTIVATION_FAILED);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<List<ReadModel.FiberServiceActivationProblemTypeResult>> GetFiberServiceAvailableActivationProblem()
        {
            var response = new ApiResponse<List<ReadModel.FiberServiceActivationProblemTypeResult>>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                response.Body = deliveryReadModelInterface.GetFiberServiceActivationProblemTypes();
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_SERVICES_GETINACTIVATION_FAILED);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<bool> PostFiberServiceActivationProblem([FromBody] DTO.FiberServiceActivationProblemRequest request)
        {
            return ExecuteWorkflowEx<DTO.FiberServiceActivationProblemRequest, bool>(request, "Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFUpdateFiberServiceActivationProblem", false);
        }

        public ApiResponse<List<ReadModel.FiberServiceAdditionalService>> GetFiberServiceAdditionalServices(int serviceId)
        {
            var response = new ApiResponse<List<ReadModel.FiberServiceAdditionalService>>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                response.Body = deliveryReadModelInterface.GetFiberServiceAdditionalServices(serviceId);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_SERVICES_GETADDITIONALSERVICESEXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<bool> PostFiberServiceSourceOrder([FromBody] DTO.FiberServiceSourceOrderRequest request)
        {
            return ExecuteWorkflow<DTO.FiberServiceSourceOrderRequest, bool>(request, new FiberServiceSourceOrderValidator(this));
        }

        public ApiResponse<List<ReadModel.FiberServiceActivationProblemResult>> GetFiberServiceActivationProblems(int serviceId)
        {
            var response = new ApiResponse<List<ReadModel.FiberServiceActivationProblemResult>>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                response.Body = deliveryReadModelInterface.GetFiberServiceActivationProblems(serviceId);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_SERVICES_GETFIBERSERVICEACTIVATIONPROBLEMS_FAILED);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.FiberServiceMiseVoucherInfo> GetFiberServiceMiseVoucherInfo(int serviceId)
        {
            var response = new ApiResponse<ReadModel.FiberServiceMiseVoucherInfo>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                response.Body = deliveryReadModelInterface.GetFiberServiceMiseVoucherInfo(serviceId);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_GETMISEVOUCHER_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<bool> PostSetFiberServiceMiseVoucherInfo([FromBody] DTO.SetFiberServiceMiseVoucherInfoRequest request)
        {
            return ExecuteWorkflow<DTO.SetFiberServiceMiseVoucherInfoRequest, bool>(request, new FiberServiceMiseVoucherInfoValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberNotificationEmptyResult> SendNewOfferAvailabilityNotification([FromBody] DTO.NewOfferAvailabilityCustomerNotification request)
        {
            return ExecuteWorkflow<DTO.NewOfferAvailabilityCustomerNotification, ReadModel.FiberNotificationEmptyResult>(request, new SendNewOfferAvailabilityNotificationValidator(this));
        }

        public ApiResponse<ReadModel.FiberServiceTechnicalInfo> GetTechnicalInfo(int serviceId)
        {
            var response = new ApiResponse<ReadModel.FiberServiceTechnicalInfo>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                response.Body = deliveryReadModelInterface.GetFiberServiceTechnicalInfo(serviceId);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_GETTECHNICALINFO_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<FiberServicesNetCoreResult> GetFiberServicesNetCore([FromUri] DTO.FiberServicesNetCoreRequest request)
        {
            var response = new ApiResponse<FiberServicesNetCoreResult>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                response.Body = deliveryReadModelInterface.GetFiberServicesNetCore(
                    ofServiceId: request.OFServiceId,
                    ofResourceId: request.OFResourceId,
                    connectivityStatus: request.ConnectivityStatus,
                    connectionTypeCode: request.ConnectionTypeCode,
                    providerCode: request.ProviderCode,
                    svlan: request.Svlan,
                    cvlan: request.Cvlan,
                    kit: request.Kit,
                    radiusProfile: request.RadiusProfile,
                    sortBy: request.SortBy,
                    sortMode: request.SortMode,
                    currentPage: request.CurrentPage,
                    pageSize: request.PageSize
                    );

                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_GETTECHNICALINFO_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }
    }
}