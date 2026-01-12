using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Shared;
using System;
using System.Collections.Generic;

namespace UnitTestWorkflow.PassiveInvoice.Shared
{
    public class TableReaderMock : ITableReader
    {
        private readonly List<string> columns;
        private readonly List<List<string>> rows;

        private bool prepareReaderCalled = false;

        public TableReaderMock(List<string> columns, List<List<string>> rows)
        {
            this.columns = columns;
            this.rows = rows;
        }

        public bool PrepareReader()
        {
            prepareReaderCalled = true;
            return true;
        }

        public int GetRowCount()
        {
            return rows.Count;
        }

        public Dictionary<string, string> ReadRow(int rowId)
        {
            if (!prepareReaderCalled)
            {
                throw new InvalidOperationException("Must call PrepareReader before");
            }

            var row = rows[rowId];
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < columns.Count; i++)
            {
                result.Add(columns[i], row[i]);
            }

            return result;
        }

        public void Dispose()
        {
        }
    }
}
