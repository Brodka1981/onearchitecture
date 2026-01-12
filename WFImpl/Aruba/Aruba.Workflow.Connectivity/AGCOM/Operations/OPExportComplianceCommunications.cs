using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.IO;
using System.Linq;
using Aruba.Interfaces.ReadModel;
using CsvHelper;
using Aruba.Workflow.Connectivity.AGCOM.CsvUtilities;

namespace Aruba.Workflow.Connectivity.AGCOM.Operations
{
    public class OPExportComplianceCommunications : OperationBase<DTO.FiberServiceComplianceExportCommunicationsParameters, ReadModel.FiberServiceComplianceExportCommunicationsResponse, NullWorkflowOperationValidator<DTO.FiberServiceComplianceExportCommunicationsParameters>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;

        public OPExportComplianceCommunications(DTO.FiberServiceComplianceExportCommunicationsParameters parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.FiberServiceComplianceExportCommunicationsResponse();

            try
            {
                var currentComplianceCommunication = deliveryReadModelInterface.GetFiberServiceComplianceCommunications()
                    .FirstOrDefault(fscc => fscc.FiberServiceComplianceCommunicationId == Parameter.Id);

                var complianceCommunicationDetails = deliveryReadModelInterface.GetFiberServiceComplianceCommunicationDetails(Parameter.Id);

                Result = new ReadModel.FiberServiceComplianceExportCommunicationsResponse
                {
                    CsvContent = GenerateCsvContent(complianceCommunicationDetails),
                    CsvFileName = GenerateCsvFileName(currentComplianceCommunication.Year.ToString())
                };
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_AGCOM_EXPORTREPORT, ex);
            }
        }

        private string GenerateCsvContent(List<ReadModel.FiberServiceComplianceCommunicationDetails> complianceCommunicationDetails)
        {
            using (var memoryStream = new MemoryStream())
            {
                using (var streamWriter = new StreamWriter(memoryStream, Encoding.Default, 4096, true))
                using (var csvWriter = new CsvWriter(streamWriter, Shared.CsvParserCulture, true))
                {
                    csvWriter.Context.RegisterClassMap<FiberServiceComplianceCommunicationCsvRowMap>();

                    csvWriter.WriteHeader<ReadModel.FiberServiceComplianceCommunicationCsvRow>();
                    csvWriter.NextRecord();

                    foreach (var currentComplianceCommunication in complianceCommunicationDetails)
                    {
                        csvWriter.WriteRecord(MapCsvRecord(currentComplianceCommunication));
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

        private ReadModel.FiberServiceComplianceCommunicationCsvRow MapCsvRecord(ReadModel.FiberServiceComplianceCommunicationDetails complianceCommunicationDetail)
        {
            var result = new ReadModel.FiberServiceComplianceCommunicationCsvRow
            {
                IdOrdine = complianceCommunicationDetail.OrderId,
                IdServizio = complianceCommunicationDetail.ServiceId,
                TipoServizio = complianceCommunicationDetail.FiberServiceComplianceCommunicationServiceTypeId.ToString(),
                Login = complianceCommunicationDetail.Login,
                Email = complianceCommunicationDetail.Email,
                DataInvio = FormatDate_Csv(complianceCommunicationDetail.SendAtUtc),
                InvioEseguito = GetStatusDescription(complianceCommunicationDetail.FiberServiceComplianceCommunicationDetailStatusId)
            };

            return result;
        }

        private string GenerateCsvFileName(string year)
        {
            var nameBuilder = new StringBuilder();

            nameBuilder.Append("ComunicazioniDelleCondizioniEconomicheSottoscritte_");
            AppendSectionSafe(nameBuilder, $"Anno{year}");
            nameBuilder.Append(DateTime.Now.ToString("yyyyMMdd_HHmmss"));
            nameBuilder.Append(".csv");

            return nameBuilder.ToString();
        }

        private static void AppendSectionSafe(StringBuilder builder, string value) => builder.Append($"{value.RemoveIllegalChars()}_");

        private static string FormatDate_Csv(DateTime? dateTime) => dateTime != null ? dateTime.Value.ToString("dd/MM/yyyy") : string.Empty;

        private static string FormatDate(DateTime date) => date.ToString("yyyyMMdd");

        private string GetStatusDescription(ReadModel.Enums.FiberServiceComplianceCommunicationDetailStatuses status)
        {
            switch (status)
            {
                case ReadModel.Enums.FiberServiceComplianceCommunicationDetailStatuses.Sent:
                    return "SI";
                case ReadModel.Enums.FiberServiceComplianceCommunicationDetailStatuses.Error:
                    return "ERRORE";
                default:
                    return "NO";
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
