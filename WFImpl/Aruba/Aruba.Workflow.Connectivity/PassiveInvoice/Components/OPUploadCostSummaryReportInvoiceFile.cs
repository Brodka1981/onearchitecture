using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Components
{
    public class OPUploadCostSummaryReportInvoiceFile : OperationBase<DTO.PassiveInvoiceUploadCostSummaryReportInvoiceFileRequest, ReadModel.PassiveInvoiceUploadCostSummaryReportInvoiceFileResult, NullWorkflowOperationValidator<DTO.PassiveInvoiceUploadCostSummaryReportInvoiceFileRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;

        public OPUploadCostSummaryReportInvoiceFile(DTO.PassiveInvoiceUploadCostSummaryReportInvoiceFileRequest parameter)
            : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.PassiveInvoiceUploadCostSummaryReportInvoiceFileResult();

            try
            {
                Validate();
                deliveryModelInterface.BeginTransaction();

                var fileTypeDefinition = deliveryReadModelInterface.GetFiberServiceCostSummaryReportInvoiceFileType(Parameter.FiberServiceCostSummaryReportInvoiceFileTypeId);
                if (fileTypeDefinition == null)
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_COSTSUMMARYREPORTINVOICETYPEUNKNOWN);

                int templateId = fileTypeDefinition.FiberServiceCostSummaryReportInvoiceFileTemplateId;

                int invoiceFileId = ReplaceExistingInvoiceFile(templateId);

                var dataCollections = ParseDataCollections(Parameter.File, templateId, invoiceFileId);
                deliveryModelInterface.ImportFiberServiceCostSummaryReportDataCollection(dataCollections);

                deliveryModelInterface.SetFiberServiceCostSummaryReportModified(Parameter.CostSummaryReportId, Parameter.OperatorName);
                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_INSERTCOSTSUMMARYREPORT, ex);
            }
        }

        private int ReplaceExistingInvoiceFile(int fiberServiceCostSummaryReportInvoiceFileTemplateId)
        {
            deliveryModelInterface.DeleteFiberServiceCostSummaryReportInvoiceFile(Parameter.CostSummaryReportId, Parameter.FiberServiceCostSummaryReportInvoiceFileTypeId);

            var fileInfo = ParseFileNameInfo(Parameter.FileName, fiberServiceCostSummaryReportInvoiceFileTemplateId);

            return deliveryModelInterface.AddFiberServiceCostSummaryReportInvoiceFile(
                Parameter.CostSummaryReportId,
                Parameter.FiberServiceCostSummaryReportInvoiceFileTypeId,
                fileInfo.Code,
                fileInfo.ReferenceDate,
                fileInfo.FileName,
                DateTime.UtcNow
            );
        }

        private FiberServiceCostSummaryReportFileInfo ParseFileNameInfo(string fileName, int fiberServiceCostSummaryReportInvoiceFileTemplateId)
        {
            var result = new FiberServiceCostSummaryReportFileInfo();
            var baseName = Path.GetFileNameWithoutExtension(fileName);

            string code;
            string referenceDateRaw;
            DateTime referenceDate;

            if (fiberServiceCostSummaryReportInvoiceFileTemplateId == FiberServiceCostSummaryReportInvoiceFileTemplateIds.FastwebCombinedInvoice)
            {
                string[] parts = baseName.Split('.');

                if (parts.Length < 10)
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_COSTSUMMARYREPORTFILENAMEINCORRECT);

                code = parts[5];
                referenceDateRaw = parts[6];
                referenceDate = ParseDate(referenceDateRaw, "ddMMyyyy");
            }
            else
            {
                string[] parts = baseName.Split('_');

                if (parts.Length == 3 && Regex.IsMatch(parts[2], @"^\d{8}$"))
                {
                    code = parts[1];
                    referenceDateRaw = parts[2];
                    referenceDate = ParseDate(referenceDateRaw, "yyyyMMdd");
                }
                else if (parts.Length >= 3)
                {
                    string lastPart = parts[parts.Length - 1];
                    Match match = Regex.Match(lastPart, @"\d{10}");

                    if (!match.Success)
                        throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_COSTSUMMARYREPORTFILENAMEINCORRECT);

                    code = match.Value;

                    string datePart = parts[parts.Length - 2];
                    try
                    {
                        referenceDate = ParseMonthYearItalian(datePart.Trim());
                    }
                    catch
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_COSTSUMMARYREPORTFILENAMEINCORRECT);
                    }
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_COSTSUMMARYREPORTFILENAMEINCORRECT);
                }
            }

            result.Code = code;
            result.ReferenceDate = referenceDate;
            result.FileName = fileName;

            return result;
        }

        private static List<FiberServiceCostSummaryReportDataCollection> ParseDataCollections(byte[] file, int templateId, int fileId)
        {
            if (templateId == FiberServiceCostSummaryReportInvoiceFileTemplateIds.FastwebCombinedInvoice)
                return ParseCsvData(file, fileId);

            return ParseExcelData(file, templateId, fileId);
        }

        private static List<FiberServiceCostSummaryReportDataCollection> ParseCsvData(byte[] file, int fileId)
        {
            var list = new List<FiberServiceCostSummaryReportDataCollection>();
            using (var reader = new StreamReader(new MemoryStream(file), Encoding.UTF8))
            {
                reader.ReadLine();
                reader.ReadLine();
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    var values = line.Split(';');
                    var amount = ParseAmount(values[14]);

                    list.Add(new FiberServiceCostSummaryReportDataCollection
                    {
                        FiberServiceCostSummaryReportInvoiceFileId = fileId,
                        FWe2eId = string.IsNullOrWhiteSpace(values[2]) ? "empty FWe2eId - invalid" : values[2],
                        ItemDescription = values[10],
                        Amount = amount,
                        OperatorCode = values[4],
                        CompetenceDateFrom = ParseNullableDate(values[12]),
                        CompetenceDateTo = ParseNullableDate(values[13])
                    });
                }
            }
            return list;
        }

        private static List<FiberServiceCostSummaryReportDataCollection> ParseExcelData(byte[] file, int templateId, int fileId)
        {
            var list = new List<FiberServiceCostSummaryReportDataCollection>();
            using (var package = new ExcelPackage(new MemoryStream(file)))
            {
                var ws = package.Workbook.Worksheets.First();
                int rows = ws.Dimension.End.Row;

                for (int r = 2; r <= rows; r++)
                {
                    var entry = new FiberServiceCostSummaryReportDataCollection
                    {
                        FiberServiceCostSummaryReportInvoiceFileId = fileId
                    };

                    switch (templateId)
                    {
                        case FiberServiceCostSummaryReportInvoiceFileTemplateIds.OpenStreamEmptyInterventionActivation:
                            entry.WorkOrderId = string.IsNullOrWhiteSpace(ws.Cells[r, 2].Text) ? "empty WorkOrderId - invalid" : ws.Cells[r, 2].Text;
                            entry.ItemDescription = ws.Cells[r, 5].Text;
                            entry.Amount = ParseAmount(ws.Cells[r, 7].Value?.ToString());
                            entry.OperatorCode = ws.Cells[r, 2].Text;
                            entry.CompetenceDateFrom = ParseNullableDate(ws.Cells[r, 1].Text, ws.Cells[r, 1].Value);
                            break;

                        case FiberServiceCostSummaryReportInvoiceFileTemplateIds.OpenStreamAdditionalServices:
                        case FiberServiceCostSummaryReportInvoiceFileTemplateIds.OpenStreamCpe:
                        case FiberServiceCostSummaryReportInvoiceFileTemplateIds.OpenStreamFtth:
                            entry.ResourceId = string.IsNullOrWhiteSpace(ws.Cells[r, 4].Text) ? "empty ResourceId - invalid" : ws.Cells[r, 4].Text;
                            entry.ItemDescription = ws.Cells[r, 12].Text;
                            entry.Amount = ParseAmount(ws.Cells[r, 18].Value?.ToString());
                            entry.OperatorCode = ws.Cells[r, 2].Text;
                            entry.CompetenceDateFrom = ParseNullableDate(ws.Cells[r, 7].Text, ws.Cells[r, 7].Value);
                            entry.CompetenceDateTo = ParseNullableDate(ws.Cells[r, 8].Text, ws.Cells[r, 8].Value);
                            break;

                        case FiberServiceCostSummaryReportInvoiceFileTemplateIds.OpenStreamSale:
                            entry.ResourceId = string.IsNullOrWhiteSpace(ws.Cells[r, 4].Text) ? "empty ResourceId - invalid" : ws.Cells[r, 4].Text;
                            entry.ItemDescription = ws.Cells[r, 10].Text;
                            entry.Amount = ParseAmount(ws.Cells[r, 11].Value?.ToString());
                            entry.OperatorCode = ws.Cells[r, 2].Text;
                            entry.CompetenceDateFrom = ParseNullableDate(ws.Cells[r, 6].Text, ws.Cells[r, 6].Value);
                            break;

                        case FiberServiceCostSummaryReportInvoiceFileTemplateIds.OpenStreamAssurance:
                            entry.ResourceId = string.IsNullOrWhiteSpace(ws.Cells[r, 4].Text) ? "empty ResourceId - invalid" : ws.Cells[r, 4].Text;
                            entry.ItemDescription = ws.Cells[r, 3].Text;
                            entry.Amount = ParseAmount(ws.Cells[r, 12].Value?.ToString());
                            entry.OperatorCode = ws.Cells[r, 2].Text;
                            entry.CompetenceDateFrom = ParseNullableDate(ws.Cells[r, 5].Text, ws.Cells[r, 5].Value);
                            break;

                        default:
                            continue;
                    }

                    if (EntryIsValid(entry))
                    {
                        list.Add(entry);
                    }
                }
            }

            return list;
        }

        private static bool EntryIsValid(FiberServiceCostSummaryReportDataCollection entry)
        {
            bool resourceValid = !string.IsNullOrWhiteSpace(entry.ResourceId) && !entry.ResourceId.Contains("invalid");

            return
                resourceValid ||
                (!string.IsNullOrWhiteSpace(entry.WorkOrderId) && resourceValid) ||
                (!string.IsNullOrWhiteSpace(entry.FWe2eId) && resourceValid) ||
                !string.IsNullOrWhiteSpace(entry.ItemDescription) ||
                entry.Amount > 0;
        }

        private static DateTime? ParseNullableDate(string text, object rawValue = null)
        {
            var dtRaw = rawValue as DateTime?;
            if (dtRaw.HasValue)
                return dtRaw.Value;

            if (string.IsNullOrWhiteSpace(text))
                return null;

            text = text.Trim();
            text = Regex.Replace(text, @"[^\d/-]", "");

            string[] formats =
            {
                "dd-MM-yyyy", "d-M-yyyy",
                "dd/MM/yyyy", "d/M/yyyy"
            };

            DateTime dt;
            if (DateTime.TryParseExact(text, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                return dt;

            if (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                return dt;

            return null;
        }

        private static DateTime ParseDate(string value, string format)
        {
            DateTime result;
            if (!DateTime.TryParseExact(value, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_COSTSUMMARYREPORTFILENAMEINCORRECT);

            return result;
        }

        private static DateTime ParseMonthYearItalian(string value)
        {
            var culture = new CultureInfo("it-IT");
            value = value.Replace("\u00A0", " ").Replace("  ", " ");

            DateTime result;
            if (!DateTime.TryParseExact(value, "MMMM yyyy", culture, DateTimeStyles.None, out result)) throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_COSTSUMMARYREPORTFILENAMEINCORRECT);

            return new DateTime(result.Year, result.Month, 1);
        }

        private static decimal ParseAmount(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return 0;

            text = Regex.Replace(text, @"[^0-9\-,\.]", "").Trim();

            if (text.Contains(".") && text.Contains(","))
            {
                text = text.Replace(".", "").Replace(",", ".");
            }
            else if (text.Contains(","))
            {
                text = text.Replace(",", ".");
            }

            decimal result;
            return decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out result) ? result : 0;
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
