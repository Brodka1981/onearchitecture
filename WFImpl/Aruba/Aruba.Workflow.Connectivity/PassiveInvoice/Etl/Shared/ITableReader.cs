using System;
using System.Collections.Generic;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Shared
{
    public interface ITableReader : IDisposable
    {
        bool PrepareReader();
        int GetRowCount();
        Dictionary<string, string> ReadRow(int rowId);
    }
}