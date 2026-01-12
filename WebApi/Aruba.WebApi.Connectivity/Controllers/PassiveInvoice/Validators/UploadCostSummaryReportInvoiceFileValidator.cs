using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.PassiveInvoice.Validators
{
    public class UploadCostSummaryReportInvoiceFileValidator : ApiControllerValidatorBase<DTO.PassiveInvoiceUploadCostSummaryReportInvoiceFileRequest>
    {
        public UploadCostSummaryReportInvoiceFileValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.PassiveInvoiceUploadCostSummaryReportInvoiceFileRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);

            var costSummaryReport = deliveryReadModelInterface.GetFiberServiceCostSummaryReport(request.CostSummaryReportId);
            var existingFiles = deliveryReadModelInterface.GetFiberServiceCostSummaryReportInvoiceFiles(request.CostSummaryReportId);

            if (costSummaryReport.CostSummaryReportStatus == Business.ReadModel.Enums.FiberServiceCostSummaryReportStatuses.Closed)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_COSTSUMMARYREPORTISCLOSED);
            }

            var typeDefinition = deliveryReadModelInterface.GetFiberServiceCostSummaryReportInvoiceFileType(request.FiberServiceCostSummaryReportInvoiceFileTypeId);
            if (typeDefinition == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_COSTSUMMARYREPORTINVOICETYPEUNKNOWN);
            }

            int templateId = typeDefinition.FiberServiceCostSummaryReportInvoiceFileTemplateId;

            bool alreadyProcessed = existingFiles.Any(w => w.FiberServiceCostSummaryReportInvoiceFileTemplateId == templateId && w.FiberServiceCostSummaryReportInvoiceFileTypeId == typeDefinition.FiberServiceCostSummaryReportInvoiceFileTypeId);
            if (alreadyProcessed && !request.Force)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_COSTSUMMARYREPORTFILEALREDYPROCESSED);
            }

            var fileInfo = GetFileInfo(request.FileName, templateId);

            bool codeExists = existingFiles.Any(w => w.Code == fileInfo.Code && w.FiberServiceCostSummaryReportInvoiceFileTypeId != request.FiberServiceCostSummaryReportInvoiceFileTypeId);

            if (codeExists)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_COSTSUMMARYREPORTCODEALREDYEXISTS);
            }

            if (templateId != FiberServiceCostSummaryReportInvoiceFileTemplateIds.FastwebCombinedInvoice)
            {
                if (fileInfo.ReferenceDate.Month != costSummaryReport.Month || fileInfo.ReferenceDate.Year != costSummaryReport.Year)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_COSTSUMMARYREPORTREFERENCEDARENOTMATCH);
                }
            }

            var expectedHeaders = (typeDefinition.HeaderDescriptor ?? string.Empty).Split(new[] { ';' }, StringSplitOptions.None);
            var actualHeaders = GetUploadedHeaders(templateId, request.File);

            if (!actualHeaders.SequenceEqual(expectedHeaders, StringComparer.OrdinalIgnoreCase))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_COSTSUMMARYREPORTINVOICEHEADERFILENOTMATCH);
            }
        }

        private FiberServiceCostSummaryReportFileInfo GetFileInfo(string fileName, int fiberServiceCostSummaryReportInvoiceFileTemplateId)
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
            result.UploadedOnUtc = DateTime.UtcNow;

            return result;
        }

        private static string[] GetUploadedHeaders(int templateId, byte[] file)
        {
            string[] headers;

            if (templateId == FiberServiceCostSummaryReportInvoiceFileTemplateIds.FastwebCombinedInvoice)
                headers = GetFastwebCombinedHeaders(file);
            else
                headers = GetHeaderAsCsv(file).Split(';');

            // Trim whitespace at the beginning and end of each header
            headers = headers.Select(h => h?.Trim() ?? "").ToArray();

            // Remove only trailing empty elements (keep internal empty elements to preserve column alignment)
            int lastIndex = headers.Length - 1;
            while (lastIndex >= 0 && string.IsNullOrWhiteSpace(headers[lastIndex]))
            {
                lastIndex--;
            }

            // Return the array up to the last non-empty element
            return headers.Take(lastIndex + 1).ToArray();
        }

        private static string[] GetFastwebCombinedHeaders(byte[] csv)
        {
            using (var stream = new MemoryStream(csv))
            using (var reader = new StreamReader(stream, Encoding.UTF8))
            {
                reader.ReadLine();
                string secondLine = reader.ReadLine();
                return string.IsNullOrEmpty(secondLine) ? Array.Empty<string>() : secondLine.Split(';');
            }
        }

        private static string GetHeaderAsCsv(byte[] excelBytes)
        {
            using (var stream = new MemoryStream(excelBytes))
            using (var package = new ExcelPackage(stream))
            {
                var ws = package.Workbook.Worksheets.First();
                int columns = ws.Dimension.End.Column;

                var headers = new string[columns];
                for (int c = 1; c <= columns; c++)
                {
                    headers[c - 1] = ws.Cells[1, c].Text;
                }

                return string.Join(";", headers);
            }
        }

        private static DateTime ParseDate(string value, string format)
        {
            DateTime result;
            if (!DateTime.TryParseExact(value, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_COSTSUMMARYREPORTFILENAMEINCORRECT);
            }

            return result;
        }

        private static DateTime ParseMonthYearItalian(string value)
        {
            var culture = new CultureInfo("it-IT");
            value = value.Replace("\u00A0", " ").Replace("  ", " ");

            DateTime result;
            if (!DateTime.TryParseExact(value, "MMMM yyyy", culture, DateTimeStyles.None, out result))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_COSTSUMMARYREPORTFILENAMEINCORRECT);
            }

            return new DateTime(result.Year, result.Month, 1);
        }
    }
}
