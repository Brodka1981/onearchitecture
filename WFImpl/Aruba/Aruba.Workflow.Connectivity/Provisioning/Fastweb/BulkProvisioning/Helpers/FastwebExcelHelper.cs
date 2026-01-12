using Aruba.Workflow.Connectivity.FastwebBulkProvisioning.Models;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Aruba.Workflow.Connectivity.FastwebBulkProvisioning.Helpers
{
    public class FastwebExcelHelper : IDisposable
    {
        private readonly ExcelPackage excelPackage;
        private readonly ExcelWorksheet excelWorksheet;

        private List<string> columns;
        private const int templateStartRow = 9; // Starts writing in template from row 9

        public FastwebExcelHelper()
        {
            excelPackage = new ExcelPackage(GetTemplateStream());

            excelWorksheet = excelPackage.Workbook
                .Worksheets
                .First();

            InitializeColumns();
        }

        private static Stream GetTemplateStream()
        {
            var resourceName = "Aruba.Workflow.Connectivity.Provisioning.Fastweb.BulkProvisioning.Resources.FastwebTemplateOperationBulkFile.xlsx";
            return Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);
        }

        private void InitializeColumns()
        {
            columns = new List<string>();

            foreach (var cell in excelWorksheet.Cells["2:2"])
            {
                if (cell.Text == null)
                {
                    break;
                }

                columns.Add(cell.Text);
            }

            columns.RemoveAt(0);
        }

        public void WriteOrders(IEnumerable<ActivationOrder> orders)
        {
            var rowIndex = templateStartRow;
            foreach (var order in orders)
            {
                var row = GetExcelRow(order);

                foreach (var cell in row)
                {
                    var cellNumber = columns.IndexOf(cell.Key) + 2;
                    excelWorksheet.Cells[rowIndex, cellNumber].Value = cell.Value;
                }

                rowIndex++;
            }
        }

        public void Save(string fullPath)
        {
            excelPackage.SaveAs(new FileInfo(fullPath));
        }

        private Dictionary<string, string> GetExcelRow(ActivationOrder order) // Che cazzo fa?
        {
            var tmp = JsonConvert.DeserializeObject<Dictionary<string, string>>(JsonConvert.SerializeObject(order));

            var row = columns.ToDictionary(c => c, c => string.Empty);

            foreach (var pair in tmp)
            {
                row[pair.Key] = pair.Value;
            }

            return row;
        }

        public void Dispose()
        {
            excelPackage.Dispose();
        }
    }
}
