using CsvHelper.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Csv = CsvHelper;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Shared
{
    public class CsvReader : ITableReader
    {
        private readonly Csv.CsvReader csvReader;

        private readonly HashSet<string> columns;
        private List<Dictionary<string, string>> rowCache;

        public CsvReader(byte[] fileContent, IEnumerable<string> columns, Encoding encoding = null)
        {
            var fileContentStream = new MemoryStream(fileContent);
            fileContentStream.Position = 0;

            var csvConfiguration = new CsvConfiguration(Constants.ItalianCulture)
            {
                ShouldSkipRecord = (args) => args.Record.Length <= 1
            };

            var csvTextReader = encoding == null 
                ? new StreamReader(fileContentStream)
                : new StreamReader(fileContentStream, encoding);
            csvReader = new Csv.CsvReader(csvTextReader, csvConfiguration);

            this.columns = new HashSet<string>(columns, StringComparer.OrdinalIgnoreCase);

            rowCache = null;
        }

        public bool PrepareReader()
        {
            try
            {
                var records = csvReader.GetRecords<dynamic>();
                rowCache = records.Select(r => r as IDictionary<string, object>)
                    .Select(r => r.ToDictionary(k => k.Key, v => v.Value.ToString(), columns.Comparer))
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new InvalidFileException("Unable to read Csv file", ex);
            }

            bool isValid = rowCache.All(r => columns.All(c => r.ContainsKey(c)));
            return isValid;
        }

        public int GetRowCount()
        {
            return rowCache.Count;
        }

        public Dictionary<string, string> ReadRow(int rowId)
        {
            if (rowCache == null)
            {
                throw new InvalidOperationException("Must call PrepareReader before");
            }

            if (rowId >= GetRowCount())
            {
                throw new IndexOutOfRangeException($"{nameof(rowId)} must be less than {GetRowCount()}");
            }

            return rowCache[rowId];
        }

        public void Dispose()
        {
            csvReader.Dispose();
        }
    }
}
