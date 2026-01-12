using Aruba.Workflow.Connectivity.Common;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Metrics.Operations
{
    public static class MetricsCalculator
    {
        public static DateTime? CalculateAgreedActivationCompleteDate(ReadModel.FiberService fiberService, IEnumerable<MetricOperation> metricOperations)
        {
            if (fiberService.Provider == ReadModel.Enums.FiberServiceProvider.Fastweb)
            {
                return fiberService.ActivationAppointmentDate.Date; // DAC
            }

            metricOperations = metricOperations
                .Where(op => !string.IsNullOrWhiteSpace(op.Operation.RequestReasonCode))
                .OrderByDescending(op => op.Operation.RequestDateUtc);

            foreach (var metricOperation in metricOperations)
            {
                var getNewActivationAppointmentDay = false;

                switch (metricOperation.Operation.RequestReasonCode.ToUpperInvariant())
                {
                    case "R01":
                    case "R02":
                    case "R03":
                    case "D00":
                    case "R11":
                    case "R13":
                        getNewActivationAppointmentDay = true;
                        break;

                    case "R04":
                        getNewActivationAppointmentDay = fiberService.AreaCode.Equals("CD", StringComparison.InvariantCultureIgnoreCase);
                        break;
                }

                if (!getNewActivationAppointmentDay)
                {
                    continue;
                }

                try
                {
                    var parsedObject = JObject.Parse(metricOperation.Payloads.Value.RequestContent);
                    return parsedObject["NewActivationAppointmentDay"].ToObject<DateTime?>()?.Date;
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error elaborating OperationId: {metricOperation.Operation.OperationId}.", ex);
                }
            }

            return fiberService.ActivationAppointmentDate.Date; // DAC
        }

        public static DelayResult CalculateArubaDelay(DateTime? arubaActivationCompleteDate, DateTime? arubaActivationRequestDate)
        {
            if (!arubaActivationRequestDate.HasValue || !arubaActivationCompleteDate.HasValue)
            {
                return DelayResult.Empty;
            }

            int definedSla = ConfigurationManager.AppSettings["FiberService.Metrics.SlaDaysAruba"].ToInt(-1);
            if (definedSla <= 0)
            {
                throw new ArgumentException($"Invalid SLA value", "FiberService.Metrics.SlaDaysAruba");
            }

            int activationDuration = (arubaActivationCompleteDate.Value.Date - arubaActivationRequestDate.Value.Date).Days;
            int durationExceedingSla = Math.Max(activationDuration - definedSla, 0);

            return new DelayResult(activationDuration, durationExceedingSla);
        }

        internal static DelayResult CalculateProviderDelay(string areaCode, DateTime? providerActivationCompleteDate, DateTime? agreedActivationCompleteDate)
        {
            if (!providerActivationCompleteDate.HasValue || !agreedActivationCompleteDate.HasValue)
            {
                return DelayResult.Empty;
            }

            int definedSla = ConfigurationManager.AppSettings[$"FiberService.Metrics.SlaDaysProviderArea{areaCode}"].ToInt(-1);
            if (definedSla <= 0)
            {
                throw new ArgumentException($"Invalid SLA value", $"FiberService.Metrics.SlaDaysProviderArea{areaCode}");
            }

            int activationDelay = DateTimeWorkDaysUtility.GetWorkDaysBetween(agreedActivationCompleteDate.Value, providerActivationCompleteDate.Value);
            int delayExceedingSla = Math.Max(activationDelay - definedSla, 0);

            return new DelayResult(activationDelay, delayExceedingSla);
        }
    }
}
