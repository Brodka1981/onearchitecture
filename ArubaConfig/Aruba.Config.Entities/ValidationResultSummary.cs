using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Config.Entities
{
    public class ValidationResultSummary
    {
        public ValidationResultSummary(IList<ValidationResult> details)
        {
            if (details != null)
            {
                this.Success = details.Count == 0;
                this.Details = details;
            }
            else
            {
                this.Details = new List<ValidationResult>();
            }
        }

        public bool Success { get; private set; }
        public IList<ValidationResult> Details { get; private set; }

        public string GetInfoDetails()
        {
            var sb = new StringBuilder();
            if (Details != null)
            {
                sb.AppendLine("Validation error:");
                foreach (var detail in Details)
                {
                    sb.AppendLine(string.Format("Prop: {0}.{1} Err: {2}", detail.EntityName, detail.PropertyName, detail.ErrorCodeID));
                }
            }
            return sb.ToString();
        }
    }
}