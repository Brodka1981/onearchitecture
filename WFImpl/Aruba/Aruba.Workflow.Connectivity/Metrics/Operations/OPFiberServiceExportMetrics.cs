using Aruba.Business.ReadModel.CONNECTIVITY.Metrics;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.Connectivity.Metrics.CsvUtilities;
using CsvHelper;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Metrics.Operations
{
    public class OPFiberServiceExportMetrics : OperationBase<DTO.FiberServiceGetMetricsParameters, ReadModel.FiberServiceExportMetricsResponse, NullWorkflowOperationValidator<DTO.FiberServiceGetMetricsParameters>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;

        public OPFiberServiceExportMetrics(DTO.FiberServiceGetMetricsParameters parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            var metrics = deliveryReadModelInterface.GetFiberServiceMetrics(
                providerId: Parameter.ProviderId,
                serviceId: Parameter.ServiceId,
                resourceId: Parameter.ResourceId,
                orderCodeOlo: Parameter.OrderCodeOlo,
                providerActivationCompleteStartDate: Parameter.ProviderActivationCompleteStartDate, 
                providerActivationCompleteEndDate: Parameter.ProviderActivationCompleteEndDate,
                isProviderActivationWithinSla : Parameter.IsProviderActivationWithinSla, 
                isArubaActivationWithinSla: Parameter.IsArubaActivationWithinSla,
                areaCode : Parameter.AreaCode);

            Result = new ReadModel.FiberServiceExportMetricsResponse
            {
                CsvContent = GenerateCsvContent(metrics),
                CsvFileName = GenerateCsvFileName()
            };
        }

        private string GenerateCsvContent(List<ReadModel.FiberServiceMetric> metrics)
        {
            using (var memoryStream = new MemoryStream())
            {
                using (var streamWriter = new StreamWriter(memoryStream, Encoding.Default, 4096, true))
                using (var csvWriter = new CsvWriter(streamWriter, Shared.CsvParserCulture, true))
                {
                    csvWriter.Context.RegisterClassMap<FiberServiceMetricCsvRowMap>();

                    csvWriter.WriteHeader<FiberServiceMetricCsvRow>();
                    csvWriter.NextRecord();

                    foreach (var metric in metrics)
                    {
                        csvWriter.WriteRecord(MapCsvRecord(metric));
                        csvWriter.NextRecord();
                    }
                }

                memoryStream.Position = 0;

                using (var streamReader = new StreamReader(memoryStream))
                {
                    return streamReader.ReadToEnd();
                }
            }
        }

        private FiberServiceMetricCsvRow MapCsvRecord(ReadModel.FiberServiceMetric metric)
        {
            var result = new FiberServiceMetricCsvRow
            {
                IDServizio = metric.ServiceId,
                Provider = Enum.GetName(typeof(ReadModel.Enums.FiberServiceProvider), metric.Provider),
                IDRisorsa = metric.ResourceId,
                WorkOrder = metric.OrderCodeOlo,
                DataOrdineAruba = FormatDate_Csv(metric.ArubaOrderDate),
                DataDecorrenzaAruba = FormatDate_Csv(metric.ArubaActivationRequestDate),
                DataCompletamentoAruba = FormatDate_Csv(metric.ArubaActivationCompleteDate),
                DataDecorrenzaProvider = FormatDate_Csv(metric.ProviderActivationRequestDate),
                DataCompletamentoProvider = FormatDate_Csv(metric.ProviderActivationCompleteDate),
                DataCompletamentoConcordata = FormatDate_Csv(metric.AgreedActivationCompleteDate),
                Zona = metric.AreaCode
            };

            if (metric.IsProviderActivationWithinSla.HasValue)
            {
                result.SLAProvider = metric.IsProviderActivationWithinSla.Value ? "OK" : $"KO (+{metric.ProviderActivationDelayDays})";
            }

            if (metric.IsArubaActivationWithinSla.HasValue)
            {
                result.SLAAruba = metric.IsArubaActivationWithinSla.Value ? "OK" : $"KO (+{metric.ArubaActivationDelayDays})";
            }

            if (metric.IsPerformanceMeasurable.HasValue)
            {
                result.DurataAttivazione = metric.IsPerformanceMeasurable.Value ? metric.ActivationDurationDays?.ToString() : "N/A";
                result.PerformanceProvider = metric.IsPerformanceMeasurable.Value ? metric.ProviderPerformance?.ToString() : "N/A";
                result.PerformanceNetta = metric.IsPerformanceMeasurable.Value ? metric.NetPerformance?.ToString() : "N/A";
                result.RitardoSospensioneCausaProvider = metric.IsPerformanceMeasurable.Value ? metric.ProviderSuspensionDays?.ToString() : "N/A";
                result.RitardoSospensioneCausaOLO = metric.IsPerformanceMeasurable.Value ? metric.OloSuspensionDays?.ToString() : "N/A";
                result.RitardoCambioDACOLO = metric.IsPerformanceMeasurable.Value ? metric.OloDacDelayDays?.ToString() : "N/A";
            }

            return result;
        }

        private string GenerateCsvFileName()
        {
            var nameBuilder = new StringBuilder();

            nameBuilder.Append("InterventiFuoriSla_");

            if (Parameter.ProviderId.HasValue)
                AppendSectionSafe(nameBuilder, Enum.GetName(typeof(ReadModel.Enums.FiberServiceProvider), Parameter.ProviderId.Value));

            if (Parameter.ServiceId.HasValue)
                AppendSectionSafe(nameBuilder, Parameter.ServiceId.ToString());

            if (!string.IsNullOrEmpty(Parameter.ResourceId))
                AppendSectionSafe(nameBuilder, Parameter.ResourceId);

            if (!string.IsNullOrEmpty(Parameter.OrderCodeOlo))
                AppendSectionSafe(nameBuilder, Parameter.OrderCodeOlo);

            if (Parameter.ProviderActivationCompleteStartDate.HasValue)
                AppendSectionSafe(nameBuilder, $"From{FormatDate(Parameter.ProviderActivationCompleteStartDate.Value)}");

            if (Parameter.ProviderActivationCompleteEndDate.HasValue)
                AppendSectionSafe(nameBuilder, $"To{FormatDate(Parameter.ProviderActivationCompleteEndDate.Value)}");

            if (Parameter.IsProviderActivationWithinSla.HasValue)
                AppendSectionSafe(nameBuilder, $"ProviderSLA{(Parameter.IsProviderActivationWithinSla.Value ? "OK" : "KO")}");

            if (Parameter.IsArubaActivationWithinSla.HasValue)
                AppendSectionSafe(nameBuilder, $"ArubaSLA{(Parameter.IsArubaActivationWithinSla.Value ? "OK" : "KO")}");

            if (!string.IsNullOrEmpty(Parameter.AreaCode))
                AppendSectionSafe(nameBuilder, Parameter.AreaCode);

            nameBuilder.Append(DateTime.Now.ToString("yyyyMMdd_HHmmss"));
            nameBuilder.Append(".csv");

            return nameBuilder.ToString();
        }

        private static string FormatDate(DateTime date) => date.ToString("yyyyMMdd");
        private static string FormatDate_Csv(DateTime? dateTime) => dateTime != null ? dateTime.Value.ToString("dd/MM/yyyy") : string.Empty;
        private static void AppendSectionSafe(StringBuilder builder, string value) => builder.Append($"{value.RemoveIllegalChars()}_");

        public override void Reverse()
        {
        }
    }
}
