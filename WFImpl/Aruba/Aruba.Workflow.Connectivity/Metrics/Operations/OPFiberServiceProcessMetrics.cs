using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Metrics.Operations
{
    public class OPFiberServiceProcessMetrics : OperationBase<DTO.FiberServiceProcessMetricsParameters, ReadModel.FiberServiceProcessMetricsResponse, NullWorkflowOperationValidator<DTO.FiberServiceProcessMetricsParameters>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly DELIVERY_ModelInterface deliveryModelInterface;

        private ReadModel.FiberServiceProcessMetricsResponseDetail currentResultDetail;

        public OPFiberServiceProcessMetrics(DTO.FiberServiceProcessMetricsParameters parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.FiberServiceProcessMetricsResponse();

            var pendingMetrics = deliveryReadModelInterface.GetFiberServicePendingMetrics();
            foreach (var pendingMetric in pendingMetrics)
            {
                currentResultDetail = new ReadModel.FiberServiceProcessMetricsResponseDetail();
                Result.Picked++;

                try
                {
                    currentResultDetail.ServiceId = pendingMetric.ServiceId;

                    var fiberService = deliveryReadModelInterface.GetFiberService(pendingMetric.ServiceId);

                    ProcessFiberService(fiberService);

                    if (!currentResultDetail.ProcessingErrors.Any())
                    {
                        Result.Processed++;
                        currentResultDetail.IsProcessed = true;
                    }
                    else
                    {
                        Result.InError++;
                    }
                }
                catch (Exception ex)
                {
                    Result.Failed++;
                    currentResultDetail.ProcessingFail = ex.ToString();
                }

                if (!currentResultDetail.IsProcessed)
                {
                    Result.Details.Add(currentResultDetail);
                }
            }
        }

        private void ProcessFiberService(ReadModel.FiberService fiberService)
        {
            DateTime? arubaActivationRequestDate = null;
            DateTime? arubaActivationCompleteDate = fiberService.ActivatedOnUtc?.ToLocalTime().Date;
            DateTime? providerActivationRequestDate = null;
            DateTime? providerActivationCompleteDate = null;
            DateTime? agreedActivationCompleteDate = null;

            DelayResult providerDelay = null, arubaDelay = null;
            CalculatedPerformanceMetrics performanceMetrics = null;
            bool? isPerformanceMeasurable = null;

            if (fiberService.FiberServiceOrderCustomerTypeId == ReadModel.Enums.FiberServiceOrderCustomerType.PianetaFibra)
            {
                arubaActivationRequestDate = fiberService.ActivationOrderConfirmedOnUtc?.ToLocalTime().Date;
            }

            try
            {
                if (!arubaActivationRequestDate.HasValue)
                {
                    ReadModel.FiberServiceMetricDates metricDates = deliveryReadModelInterface.GetFiberServiceMetricDates(fiberService.ServiceID);
                    arubaActivationRequestDate = metricDates?.CustomerDocumentFirstUploadOnUtc?.ToLocalTime().Date;
                }

                ReadModel.FiberServiceWorkOrder activationWorkOrder = deliveryReadModelInterface.GetFiberServiceWorkOrder(fiberService.ActivationWorkOrderId.Value);

                List<MetricOperation> metricOperations = deliveryReadModelInterface.GetFiberServiceOperations(workOrderId: fiberService.ActivationWorkOrderId.Value)
                    .Operations
                    .Where(op => op.ResponseSuccess)
                    .Select(op => new MetricOperation(op, () => deliveryReadModelInterface.GetFiberServiceOperationPayloads(op.OperationId)))
                    .ToList();

                var performanceMetricsCalculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);
                isPerformanceMeasurable = performanceMetricsCalculator.IsCompatibleProvider;
                performanceMetrics = performanceMetricsCalculator.PerformanceMetrics;

                providerActivationRequestDate = performanceMetrics?.ProviderActivationRequestDate ?? activationWorkOrder.StartDateUtc.ToLocalTime().Date;
                providerActivationCompleteDate = performanceMetrics?.ProviderActivationCompleteDate ?? activationWorkOrder.CompletionDateUtc?.ToLocalTime().Date;

                agreedActivationCompleteDate = MetricsCalculator.CalculateAgreedActivationCompleteDate(fiberService, metricOperations);

                providerDelay = MetricsCalculator.CalculateProviderDelay(fiberService.AreaCode, providerActivationCompleteDate, agreedActivationCompleteDate);
                arubaDelay = MetricsCalculator.CalculateArubaDelay(arubaActivationCompleteDate, arubaActivationRequestDate);

            }
            catch (Exception ex)
            {
                currentResultDetail.ProcessingErrors.Add($"Error: {ex}");
            }

            bool isSuccess = currentResultDetail.ProcessingErrors.Count == 0;

            string allErrors = !isSuccess
                ? string.Join(Environment.NewLine, currentResultDetail.ProcessingErrors)
                : null;

            bool isFinalized = isSuccess
                && agreedActivationCompleteDate.HasValue
                && providerDelay?.IsEmpty == false
                && arubaDelay?.IsEmpty == false;

            if (!isFinalized && isSuccess)
            {
                // handle (skip) two types of anomalies found in production data:
                isFinalized = fiberService.ConnectivityStatus == ReadModel.Enums.ConnectivityServiceStatus.ActivationCancelled // activation manually (wrongly) marked on DB as cancelled after it was already fulfilled by the provider
                    || fiberService.ActivatedOnUtc.HasValue && !arubaActivationRequestDate.HasValue; // very old cases where document upload event was not stored at that time, so it's impossible do determine the start of the activation process on the Aruba side
            }

            deliveryModelInterface.UpdateFiberServiceMetric(
                serviceId: fiberService.ServiceID,
                arubaActivationRequestDate: arubaActivationRequestDate,
                arubaActivationCompleteDate: arubaActivationCompleteDate,
                providerActivationRequestDate: providerActivationRequestDate,
                providerActivationCompleteDate: providerActivationCompleteDate,
                agreedActivationCompleteDate: agreedActivationCompleteDate,
                providerActivationDurationDays: providerDelay?.TotalWorkingDays,
                arubaActivationDurationDays: arubaDelay?.TotalWorkingDays,
                providerActivationDelayDays: providerDelay?.DelayDays,
                arubaActivationDelayDays: arubaDelay?.DelayDays,
                isProviderActivationWithinSla: providerDelay?.IsWithinSla,
                isArubaActivationWithinSla: arubaDelay?.IsWithinSla,
                isPerformanceMeasurable: isPerformanceMeasurable,
                activationDurationDays: performanceMetrics?.ActivationDurationDays,
                providerPerformance: performanceMetrics?.ProviderPerformance,
                netPerformance: performanceMetrics?.NetPerformance,
                providerSuspensionDays: performanceMetrics?.ProviderSuspensionDays,
                oloSuspensionDays: performanceMetrics?.OloSuspensionDays,
                oloDacDelayDays: performanceMetrics?.OloDacDelayDays,
                isFinalized: isFinalized,
                errors: allErrors);
        }

        public override void Reverse()
        {
        }
    }
}
