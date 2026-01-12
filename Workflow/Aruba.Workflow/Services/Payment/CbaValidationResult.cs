using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.Services.Payment
{
    public class CbaValidationResult
    {
        public string Error { get; set; }
        public CbaValidationStatus Status { get; set; }
    }

    public enum CbaValidationStatus
    {
        Valid,
        Invalid
    }
}
