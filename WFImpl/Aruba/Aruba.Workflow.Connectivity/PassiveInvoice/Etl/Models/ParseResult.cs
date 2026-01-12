using System.Collections.Generic;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Models
{
    public class ParseResult
    {
        public bool IsSuccess { get; set; }
        public string ErrorDescription { get; set; } = string.Empty;
        public List<ParseRow> Rows { get; set; } = new List<ParseRow>();
    }
}
