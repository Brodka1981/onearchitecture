using System.Collections.Generic;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Models
{
    public class ValidateResult
    {
        public bool IsFileValid { get; set; } = false;
        public int TotalLines { get; set; } = 0;
        public List<ValidateErrorDetail> Errors { get; set; } = new List<ValidateErrorDetail>();
    }
}
