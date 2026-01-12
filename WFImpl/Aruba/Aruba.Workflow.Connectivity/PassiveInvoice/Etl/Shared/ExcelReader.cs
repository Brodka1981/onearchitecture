using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Shared
{
    public class ExcelReader : ITableReader
    {
        private readonly Stream fileContentStream;
        private ExcelPackage excelPackage;
        private ExcelWorksheet excelWorksheet;

        private readonly HashSet<string> columns;
        private Dictionary<string, int> columnPositionMapping;

        private int? rowCount;

        public ExcelReader(byte[] fileContent, IEnumerable<string> columns)
        {
            fileContentStream = new MemoryStream(fileContent);
            fileContentStream.Position = 0;

            this.columns = new HashSet<string>(columns, StringComparer.OrdinalIgnoreCase);

            columnPositionMapping = null;
            rowCount = null;
        }

        public bool PrepareReader()
        {
            try
            {
                excelPackage = new ExcelPackage(fileContentStream);
                excelWorksheet = excelPackage.Workbook.Worksheets.First();
            }
            catch (Exception ex)
            {
                throw new InvalidFileException("Unable to read Excel file", ex);
            }

            columnPositionMapping = new Dictionary<string, int>(columns.Comparer);
            var columnId = -1;

            foreach (var cell in excelWorksheet.Cells["1:1"])
            {
                if (cell.Text == null)
                {
                    break;
                }

                columnId++;

                if (columns.Contains(cell.Text) && !columnPositionMapping.ContainsKey(cell.Text))
                {
                    columnPositionMapping.Add(cell.Text, columnId);

                    if (columnPositionMapping.Count == columns.Count)
                    {
                        break;
                    }
                }
            }

            return columnPositionMapping.Count == columns.Count;
        }

        public int GetRowCount()
        {
            if (rowCount.HasValue)
            {
                return rowCount.Value;
            }

            rowCount = -1;
            var isValidRow = true;

            while (isValidRow)
            {
                rowCount++;
                isValidRow = false;

                foreach (var column in columnPositionMapping)
                {
                    var cell = excelWorksheet.Cells[rowCount.Value + 2, column.Value + 1];
                    if (!string.IsNullOrEmpty(cell.Text))
                    {
                        isValidRow = true;
                        break;
                    }
                }
            }

            return rowCount.Value;
        }

        public Dictionary<string, string> ReadRow(int rowId)
        {
            if (columnPositionMapping == null)
            {
                throw new InvalidOperationException("Must call PrepareReader before");
            }

            if (rowId >= GetRowCount())
            {
                throw new IndexOutOfRangeException($"{nameof(rowId)} must be less than {GetRowCount()}");
            }

            var result = new Dictionary<string, string>(columns.Comparer);

            foreach (var column in columnPositionMapping)
            {
                var cell = excelWorksheet.Cells[rowId + 2, column.Value + 1];
                result.Add(column.Key, cell.GetValue<string>());
            }

            return result;
        }

        public void Dispose()
        {
            excelPackage?.Dispose();
            fileContentStream.Dispose();
        }
    }
}
