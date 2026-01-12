using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.IO;
using CsvHelper;
using Aruba.Workflow.Connectivity.EmptyIntervention.CsvUtilities;

namespace Aruba.Workflow.Connectivity.EmptyIntervention.Operations
{
    public class OPExportPins : OperationBase<DTO.FiberServiceEmptyInterventionGetPinsParameters, ReadModel.FiberServiceEmptyInterventionExportPinsResponse, NullWorkflowOperationValidator<DTO.FiberServiceEmptyInterventionGetPinsParameters>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;

        public OPExportPins(DTO.FiberServiceEmptyInterventionGetPinsParameters parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.FiberServiceEmptyInterventionExportPinsResponse();

            try
            {
                var pins = deliveryReadModelInterface.FiberServiceEmptyInterventionGetPins(
                    creationDateFrom: Parameter.CreationDateFrom,
                    creationDateTo: Parameter.CreationDateTo,
                    pin: Parameter.Pin,
                    serviceId: Parameter.ServiceId,
                    orderCodeOLO: Parameter.OrderCodeOlo,
                    fiberServiceEmptyInterventionStatusId: Parameter.Status,
                    orderCustomerType: Parameter.OrderCustomerType
                );

                Result = new ReadModel.FiberServiceEmptyInterventionExportPinsResponse
                {
                    CsvContent = GenerateCsvContent(pins),
                    CsvFileName = GenerateCsvFileName()
                };
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EMPTYINTERVENTION_EXPORTPIN, ex);
            }
        }

        private string GenerateCsvContent(List<ReadModel.FiberServiceEmptyInterventionPin> pins)
        {
            using (var memoryStream = new MemoryStream())
            {
                using (var streamWriter = new StreamWriter(memoryStream, Encoding.Default, 4096, true))
                using (var csvWriter = new CsvWriter(streamWriter, Shared.CsvParserCulture, true))
                {
                    csvWriter.Context.RegisterClassMap<FiberServiceEmptyInterventionPinCsvRowMap>();

                    csvWriter.WriteHeader<ReadModel.FiberServiceEmptyInterventionPinCsvRow>();
                    csvWriter.NextRecord();

                    foreach (var currentPin in pins)
                    {
                        csvWriter.WriteRecord(MapCsvRecord(currentPin));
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

        private ReadModel.FiberServiceEmptyInterventionPinCsvRow MapCsvRecord(ReadModel.FiberServiceEmptyInterventionPin pin)
        {
            var result = new ReadModel.FiberServiceEmptyInterventionPinCsvRow
            {
                DataIntervento = FormatDate_Csv(pin.CreationDateUtc),
                WorkOrder = pin.OrderCodeOLO,
                PIN = pin.Pin,
                TipoEvento = pin.FiberServiceEventTypeId.HasValue ? Enum.GetName(typeof(ReadModel.Enums.FiberServiceEventType), pin.FiberServiceEventTypeId) : "",
                Causale = pin.RequestReasonCode + " - " + pin.RequestReasonMessage,
                Stato = Enum.GetName(typeof(ReadModel.Enums.FiberServiceEmptyInterventionPinStatuses), pin.FiberServiceEmptyInterventionStatusId),
                GeneratoDa = pin.CreatedBy,
                NoteOperatore = pin.OperatorReason,
                DataOrdineIAV = FormatDate_Csv(pin.OrderCreationDateUtc),
                OrdineIAV = pin.OrderId
            };

            return result;
        }

        private string GenerateCsvFileName()
        {
            var nameBuilder = new StringBuilder();

            nameBuilder.Append("InterventiAVuoto_");

            if (Parameter.CreationDateFrom.HasValue)
                AppendSectionSafe(nameBuilder, $"From{FormatDate(Parameter.CreationDateFrom.Value)}");

            if (Parameter.CreationDateTo.HasValue)
                AppendSectionSafe(nameBuilder, $"To{FormatDate(Parameter.CreationDateTo.Value)}");

            if (!string.IsNullOrEmpty(Parameter.Pin))
                AppendSectionSafe(nameBuilder, Parameter.Pin);

            if (Parameter.ServiceId.HasValue)
                AppendSectionSafe(nameBuilder, Parameter.ServiceId.ToString());

            if (!string.IsNullOrEmpty(Parameter.OrderCodeOlo))
                AppendSectionSafe(nameBuilder, Parameter.OrderCodeOlo);

            if (Parameter.Status.HasValue)
                AppendSectionSafe(nameBuilder, Enum.GetName(typeof(DTO.Enums.FiberServiceEmptyInterventionPinStatuses), Parameter.Status.Value));

            nameBuilder.Append(DateTime.Now.ToString("yyyyMMdd_HHmmss"));
            nameBuilder.Append(".csv");

            return nameBuilder.ToString();
        }

        private static string FormatDate_Csv(DateTime? dateTime) => dateTime != null ? dateTime.Value.ToString("dd/MM/yyyy") : string.Empty;

        private static string FormatDate(DateTime date) => date.ToString("yyyyMMdd");

        private static void AppendSectionSafe(StringBuilder builder, string value) => builder.Append($"{value.RemoveIllegalChars()}_");

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}