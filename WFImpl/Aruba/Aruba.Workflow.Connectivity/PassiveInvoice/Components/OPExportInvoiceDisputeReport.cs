using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Models;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using DTOPI = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;
using ReadModel = Aruba.Business.ReadModel;
using ReadModelPI = Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Components
{
    public class OPExportInvoiceDisputeReport : OperationBase<DTOPI.ExportInvoiceDisputeReportParameters, ReadModelPI.ExportInvoiceDisputeReportResult, NullWorkflowOperationValidator<DTOPI.ExportInvoiceDisputeReportParameters>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private static readonly List<CurrencyInfo> currenciesInfo = new List<CurrencyInfo>
        {
            new CurrencyInfo(1, "zł", SymbolAlignment.Right),
            new CurrencyInfo(2, "€", SymbolAlignment.Right), // not valid for UK, IE, MT, NL, for which the symbol goes before, without space
            new CurrencyInfo(3, "$", SymbolAlignment.Left),
            new CurrencyInfo(4, "CHF", SymbolAlignment.Left),
        };

        private const string RightAlignedCurrencyNumberFormat = "_-* #,##0.00\\ [${0}-410]_-;\\-* #,##0.00\\ [${0}-410]_-;_-* \"-\"??\\ [${0}-410]_-;_-@_-";
        private const string LeftAlignedCurrencyNumberFormat = "_-[${0}-409]* #,##0.00_ ;_-[${0}-409]* \\-#,##0.00\\ ;_-[${0}-409]* \"-\"??_ ;_-@_ ";

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly COMM_ReadModelInterface commReadModelInterface;

        private ReadModel.PassiveInvoiceGetInvoice invoice;
        private IPassiveInvoiceEtl etl;
        private ReadModel.Currency invoiceCurrency;
        private CurrencyInfo invoiceCurrencyInfo;

        private Dictionary<string, int> columnsIndexMapping;
        private List<ColumnInfo> extraColumnsInfo = new List<ColumnInfo>
        {
            new ColumnInfo("ARU_TIPOLOGIA", false),
            new ColumnInfo("ARU_VALUTA_CONFRONTO", false),
            new ColumnInfo("ARU_IMPORTO_FORNITORE", true),
            new ColumnInfo("ARU_IMPORTO_UNITARIO", true),
            new ColumnInfo("ARU_IMPORTO_ATTESO", true),
            new ColumnInfo("ARU_DIFFERENZA_DA_IMPORTO_FORNITORE", true),
        };

        private int providerPriceColumnIndex;
        private int expectedPriceColumnIndex;
        private int differencePriceColumnIndex;

        public OPExportInvoiceDisputeReport(DTOPI.ExportInvoiceDisputeReportParameters parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            commReadModelInterface = new COMM_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModelPI.ExportInvoiceDisputeReportResult();

            try
            {
                invoice = deliveryReadModelInterface.PassiveInvoiceGetInvoice(Parameter.InvoiceId);
                var invoiceItems = deliveryReadModelInterface.PassiveInvoiceGetInvoiceItems(Parameter.InvoiceId);
                var template = deliveryReadModelInterface.PassiveInvoiceGetTemplate(invoice.PassiveInvoiceTemplateId);

                etl = EtlFactory.GetEtlFromInvoiceType(template.PassiveInvoiceTypeId, deliveryReadModelInterface);

                invoiceCurrency = commReadModelInterface.GetCurrencies().First(x => x.CurrencyID == invoice.CurrencyId);
                invoiceCurrencyInfo = currenciesInfo.First(x => x.CurrencyId == invoiceCurrency.CurrencyID);

                Result = new ReadModelPI.ExportInvoiceDisputeReportResult
                {
                    ExcelContent = GenerateExcelContent(invoiceItems),
                    ExcelFileName = GenerateExcelFileName()
                };
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_EXPORTINVOICEITEMS, ex);
            }
        }

        private byte[] GenerateExcelContent(List<ReadModel.PassiveInvoiceGetInvoiceItem> invoiceItems)
        {
            using (var excelPackage = new ExcelPackage())
            {
                var excelWorksheet = excelPackage.Workbook.Worksheets.Add(Path.GetFileNameWithoutExtension(invoice.FileName));
                WriteExcelHeader(excelWorksheet);

                var rowIndex = 2;
                foreach (var invoiceItem in invoiceItems)
                {
                    WriteExcelItem(invoiceItem, excelWorksheet, rowIndex++);
                }

                foreach (var currencyColumn in extraColumnsInfo.Where(x => x.IsCurrency))
                {
                    SetPriceColumnStyle(excelWorksheet.Cells[2, currencyColumn.AbsoluteIndex, rowIndex - 1, currencyColumn.AbsoluteIndex]);
                }

                SetDifferencePriceColumnStyle(excelWorksheet.Cells[2, differencePriceColumnIndex, rowIndex - 1, differencePriceColumnIndex]);

                WriteExcelSubTotal(excelWorksheet, rowIndex - 1);

                using (var memoryStream = new MemoryStream())
                {
                    excelPackage.SaveAs(memoryStream);
                    memoryStream.Position = 0;

                    using (var binaryReader = new BinaryReader(memoryStream))
                    {
                        return binaryReader.ReadBytes((int)memoryStream.Length);
                    }
                }
            }
        }

        private void WriteExcelHeader(ExcelWorksheet excelWorksheet)
        {
            columnsIndexMapping = new Dictionary<string, int>(StringComparer.CurrentCultureIgnoreCase);
            var columnIndex = 1;

            foreach (var column in etl.Columns)
            {
                excelWorksheet.Cells[1, columnIndex].Value = column;
                columnsIndexMapping.Add(column, columnIndex);

                columnIndex++;
            }

            foreach (var extraColumnInfo in extraColumnsInfo)
            {
                extraColumnInfo.AbsoluteIndex = columnIndex++;
                excelWorksheet.Cells[1, extraColumnInfo.AbsoluteIndex].Value = extraColumnInfo.Name;
            }

            providerPriceColumnIndex = extraColumnsInfo.First(x => x.Name == "ARU_IMPORTO_FORNITORE").AbsoluteIndex;
            expectedPriceColumnIndex = extraColumnsInfo.First(x => x.Name == "ARU_IMPORTO_ATTESO").AbsoluteIndex;
            differencePriceColumnIndex = extraColumnsInfo.First(x => x.Name == "ARU_DIFFERENZA_DA_IMPORTO_FORNITORE").AbsoluteIndex;
        }

        private void WriteExcelItem(ReadModel.PassiveInvoiceGetInvoiceItem invoiceItem, ExcelWorksheet excelWorksheet, int rowIndex)
        {
            var invoiceItemDetails = deliveryReadModelInterface.PassiveInvoiceGetInvoiceItemDetails(invoiceItem.PassiveInvoiceItemId, null);
            int columnIndex;

            foreach (var invoiceItemDetail in invoiceItemDetails)
            {
                if (columnsIndexMapping.TryGetValue(invoiceItemDetail.ColumnName, out columnIndex))
                {
                    excelWorksheet.Cells[rowIndex, columnIndex].Value = invoiceItemDetail.Value;
                }
            }

            columnIndex = extraColumnsInfo.First().AbsoluteIndex;
            excelWorksheet.Cells[rowIndex, columnIndex++].Value = invoiceItem.EntryTypeId == ReadModel.Enums.PassiveInvoiceEntryType.UnaTantum
                ? "Contributo"
                : "Canone";

            excelWorksheet.Cells[rowIndex, columnIndex++].Value = invoiceCurrency.EnglishName;

            excelWorksheet.Cells[rowIndex, columnIndex++].Value = invoiceItem.TotalPrice;
            excelWorksheet.Cells[rowIndex, columnIndex++].Value = invoiceItem.EntryUnitPrice;
            excelWorksheet.Cells[rowIndex, columnIndex++].Value = invoiceItem.ExpectedTotalPrice;

            excelWorksheet.Cells[rowIndex, columnIndex++].Formula = $"{ExcelCellAddress.GetColumnLetter(providerPriceColumnIndex)}{rowIndex}-{ExcelCellAddress.GetColumnLetter(expectedPriceColumnIndex)}{rowIndex}";
        }

        private void WriteExcelSubTotal(ExcelWorksheet excelWorksheet, int rowCount)
        {
            var subTotalRowIndex = rowCount + 2;

            excelWorksheet.Cells[subTotalRowIndex, providerPriceColumnIndex - 1].Value = "Totale";

            excelWorksheet.Cells[subTotalRowIndex, providerPriceColumnIndex].Formula = $"SUM({ExcelCellAddress.GetColumnLetter(providerPriceColumnIndex)}2:{ExcelCellAddress.GetColumnLetter(providerPriceColumnIndex)}{rowCount})";
            SetPriceColumnStyle(excelWorksheet.Cells[subTotalRowIndex, providerPriceColumnIndex]);

            excelWorksheet.Cells[subTotalRowIndex, expectedPriceColumnIndex].Formula = $"SUM({ExcelCellAddress.GetColumnLetter(expectedPriceColumnIndex)}2:{ExcelCellAddress.GetColumnLetter(expectedPriceColumnIndex)}{rowCount})";
            SetPriceColumnStyle(excelWorksheet.Cells[subTotalRowIndex, expectedPriceColumnIndex]);

            excelWorksheet.Cells[subTotalRowIndex, differencePriceColumnIndex].Formula = $"SUM({ExcelCellAddress.GetColumnLetter(differencePriceColumnIndex)}2:{ExcelCellAddress.GetColumnLetter(differencePriceColumnIndex)}{rowCount})";
            SetPriceColumnStyle(excelWorksheet.Cells[subTotalRowIndex, differencePriceColumnIndex]);
            SetDifferencePriceColumnStyle(excelWorksheet.Cells[subTotalRowIndex, differencePriceColumnIndex]);
        }

        private void SetPriceColumnStyle(ExcelRange excelRange)
        {
            excelRange.Style.Numberformat.Format = string.Format(invoiceCurrencyInfo.SymbolAlignment == SymbolAlignment.Left
                ? LeftAlignedCurrencyNumberFormat
                : RightAlignedCurrencyNumberFormat, invoiceCurrencyInfo.Symbol);
        }

        private void SetDifferencePriceColumnStyle(ExcelRange excelRange)
        {
            var aboveZeroFormatting = excelRange.ConditionalFormatting.AddGreaterThan();
            aboveZeroFormatting.Formula = "0";
            aboveZeroFormatting.Style.Font.Color.Color = Color.FromArgb(255, 156, 0, 6); // Default Excel Red  
            aboveZeroFormatting.Style.Fill.BackgroundColor.Color = Color.FromArgb(255, 255, 199, 206);

            var belowZeroFormatting = excelRange.ConditionalFormatting.AddLessThanOrEqual();
            belowZeroFormatting.Formula = "0";
            belowZeroFormatting.Style.Font.Color.Color = Color.FromArgb(255, 0, 97, 0); // Default Excel Green
            belowZeroFormatting.Style.Fill.BackgroundColor.Color = Color.FromArgb(255, 198, 239, 206);
        }

        private string GenerateExcelFileName()
        {
            var nameBuilder = new StringBuilder();

            AppendSafe(nameBuilder, Path.GetFileNameWithoutExtension(invoice.FileName));
            nameBuilder.Append("_ARU_");
            nameBuilder.Append(DateTime.Now.ToString("yyyyMMdd"));
            nameBuilder.Append(".xlsx");

            return nameBuilder.ToString();
        }

        private static void AppendSafe(StringBuilder builder, string value) => builder.Append($"{value.RemoveIllegalChars()}");

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        private class ColumnInfo
        {
            public string Name { get; }
            public int AbsoluteIndex { get; set; }
            public bool IsCurrency { get; }

            public ColumnInfo(string name, bool isCurrency)
            {
                Name = name;
                IsCurrency = isCurrency;
            }
        }

        private enum SymbolAlignment
        {
            Left = 0,
            Right = 1,
        }

        private class CurrencyInfo
        {
            public int CurrencyId { get; }
            public string Symbol { get; set; }
            public SymbolAlignment SymbolAlignment { get; set; }

            public CurrencyInfo(int currencyId, string symbol, SymbolAlignment symbolAlignment)
            {
                CurrencyId = currencyId;
                Symbol = symbol;
                SymbolAlignment = symbolAlignment;
            }
        }

    }
}
