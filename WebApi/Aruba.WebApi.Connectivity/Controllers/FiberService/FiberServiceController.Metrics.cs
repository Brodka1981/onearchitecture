using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Connectivity.Controllers.FiberService.Validators;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Linq;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.FiberService
{
    public partial class FiberServiceController
    {
        [HttpGet]
        public ApiResponse<ReadModel.FiberServiceGetMetricsResponse> FiberServiceGetMetrics([FromUri] DTO.FiberServiceGetMetricsParameters parameters)
        {
            var response = new ApiResponse<ReadModel.FiberServiceGetMetricsResponse>();

            try
            {
                var validator = new FiberServiceExportMetricsValidator(this);
                validator.Validate(parameters);

                if (parameters.PageSize <= 0)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_METRICS_PAGESIZE_NOTVALID);
                }
                if (parameters.CurrentPage < 0)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_METRICS_CURRENTPAGE_NOTVALID);
                }

                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                var metrics = deliveryReadModelInterface.GetFiberServiceMetrics(
                    providerId: parameters.ProviderId,
                    serviceId: parameters.ServiceId,
                    resourceId: parameters.ResourceId,
                    orderCodeOlo: parameters.OrderCodeOlo,
                    providerActivationCompleteStartDate: parameters.ProviderActivationCompleteStartDate,
                    providerActivationCompleteEndDate: parameters.ProviderActivationCompleteEndDate,
                    isProviderActivationWithinSla: parameters.IsProviderActivationWithinSla,
                    isArubaActivationWithinSla: parameters.IsArubaActivationWithinSla,
                    areaCode: parameters.AreaCode);

                var result = new ReadModel.FiberServiceGetMetricsResponse
                {
                    CurrentPage = parameters.CurrentPage,
                    TotalRows = metrics.Count,
                    Rows = metrics.Select(metric => new ReadModel.FiberServiceGetMetricResponse
                    {
                        ServiceId = metric.ServiceId,
                        Provider = metric.Provider,
                        ResourceId = metric.ResourceId,
                        OrderCodeOlo = metric.OrderCodeOlo,
                        ArubaOrderDate = metric.ArubaOrderDate.Date,
                        ArubaActivationRequestDate = metric.ArubaActivationRequestDate,
                        ArubaActivationCompleteDate = metric.ArubaActivationCompleteDate,
                        ProviderActivationRequestDate = metric.ProviderActivationRequestDate,
                        ProviderActivationCompleteDate = metric.ProviderActivationCompleteDate,
                        AgreedActivationCompleteDate = metric.AgreedActivationCompleteDate,
                        ProviderActivationDelayDays = metric.ProviderActivationDelayDays,
                        ArubaActivationDelayDays = metric.ArubaActivationDelayDays,
                        IsProviderActivationWithinSla = metric.IsProviderActivationWithinSla,
                        IsArubaActivationWithinSla = metric.IsArubaActivationWithinSla,
                        IsPerformanceMeasurable = metric.IsPerformanceMeasurable,
                        ActivationDurationDays = metric.ActivationDurationDays,
                        ProviderPerformance = metric.ProviderPerformance,
                        NetPerformance = metric.NetPerformance,
                        ProviderSuspensionDays = metric.ProviderSuspensionDays,
                        OloSuspensionDays = metric.OloSuspensionDays,
                        OloDacDelayDays = metric.OloDacDelayDays,
                        AreaCode = metric.AreaCode
                    })
                        .Skip(parameters.CurrentPage * parameters.PageSize)
                        .Take(parameters.PageSize)
                        .ToList()
                };

                response.Body = result;
                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_METRICS_GETMETRICS);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModel.FiberServiceExportMetricsResponse> FiberServiceExportMetrics([FromUri] DTO.FiberServiceGetMetricsParameters parameters)
        {
            return ExecuteWorkflow<DTO.FiberServiceGetMetricsParameters, ReadModel.FiberServiceExportMetricsResponse>(parameters, new FiberServiceExportMetricsValidator(this));
        }
    }
}