using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.PassiveInvoice.CsvUtilities;
using CsvHelper;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using DTOPI = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;
using ReadModel = Aruba.Business.ReadModel;
using ReadModelPI = Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Components
{
    public class OPExportInvoiceItems : OperationBase<DTOPI.ExportInvoiceItemsParameters, ReadModelPI.ExportInvoiceItemsResponse, NullWorkflowOperationValidator<DTOPI.ExportInvoiceItemsParameters>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private ReadModel.PassiveInvoiceGetInvoice invoice;
        private ReadModel.PassiveInvoiceGetTemplate template;
        private Dictionary<int, string> exclusions;

        public OPExportInvoiceItems(DTOPI.ExportInvoiceItemsParameters parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModelPI.ExportInvoiceItemsResponse();

            try
            {
                invoice = deliveryReadModelInterface.PassiveInvoiceGetInvoice(Parameter.InvoiceId);
                template = deliveryReadModelInterface.PassiveInvoiceGetTemplate(invoice.PassiveInvoiceTemplateId);
                var invoiceItems = deliveryReadModelInterface.PassiveInvoiceGetInvoiceItems(Parameter.InvoiceId);

                exclusions = deliveryReadModelInterface.PassiveInvoiceGetReconciliationExclusions()
                    .ToDictionary(k => k.PassiveInvoiceReconciliationExclusionId, v => v.ShortName);

                Result = new ReadModelPI.ExportInvoiceItemsResponse
                {
                    CsvContent = GenerateCsvContent(invoiceItems),
                    CsvFileName = GenerateCsvFileName()
                };
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_EXPORTINVOICEITEMS, ex);
            }
        }

        private string GenerateCsvContent(List<ReadModel.PassiveInvoiceGetInvoiceItem> invoiceItems)
        {
            using (var memoryStream = new MemoryStream())
            {
                using (var streamWriter = new StreamWriter(memoryStream, Encoding.Default, 4096, true))
                using (var csvWriter = new CsvWriter(streamWriter, Shared.CsvParserCulture, true))
                {
                    csvWriter.Context.RegisterClassMap<PassiveInvoiceInvoiceItemMap>();

                    csvWriter.WriteHeader<ReadModelPI.PassiveInvoiceItemMapCsvRow>();
                    csvWriter.NextRecord();

                    foreach (var item in invoiceItems)
                    {
                        csvWriter.WriteRecord(MapCsvRecord(item));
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

        private ReadModelPI.PassiveInvoiceItemMapCsvRow MapCsvRecord(ReadModel.PassiveInvoiceGetInvoiceItem item)
        {
            var exclusionShortNames = item.ExclusionIds.Any()
                ? string.Join(", ", item.ExclusionIds.Select(x => exclusions[x]))
                : string.Empty;

            var result = new ReadModelPI.PassiveInvoiceItemMapCsvRow
            {
                Id = item.PassiveInvoiceId,
                IdDett = item.PassiveInvoiceItemId,
                CodVoceSpesa = item.EntryCode,
                TipSpesa = item.EntryTypeId != null ? Enum.GetName(typeof(ReadModel.Enums.PassiveInvoiceEntryType), item.EntryTypeId) : "",
                ImpVoceSpesa = item.EntryUnitPrice,
                StatoRicon = Enum.GetName(typeof(ReadModel.Enums.PassiveInvoiceReconciliationStatus), item.ReconciliationStatusId),
                CodErrRicon = item.ReconciliationErrorCode,
                DescErrRicon = item.ReconciliationErrorDescription,
                Code = item.Code,
                Description = item.Description,
                Risorsa = item.ResourceId,
                CompDa = item.PeriodStart.ToLocalTime().ToString("dd/MM/yyyy"),
                CompA = item.PeriodEnd?.ToLocalTime().ToString("dd/MM/yyyy") ?? "",
                Quantita = item.Quantity,
                ImpUnitario = item.UnitPrice,
                ImpComplessivo = item.TotalPrice,
                ImpUnitarioAtteso = item.ExpectedUnitPrice.HasValue ? item.ExpectedUnitPrice.Value : 0,
                ImpComplessivoAtteso = item.ExpectedTotalPrice.HasValue ? item.ExpectedTotalPrice.Value : 0,
                Esclusioni = exclusionShortNames
            };

            return result;
        }

        private string GenerateCsvFileName()
        {
            var nameBuilder = new StringBuilder();

            nameBuilder.Append("Export_");
            nameBuilder.Append(invoice.PassiveInvoiceId).Append("_");
            nameBuilder.Append(Enum.GetName(typeof(ReadModel.Enums.PassiveInvoiceProvider), template.PassiveInvoiceProviderId)).Append("_");

            nameBuilder.Append(DateTime.Now.ToString("yyyyMMdd_HHmmss"));
            nameBuilder.Append(".csv");

            return nameBuilder.ToString();
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}

