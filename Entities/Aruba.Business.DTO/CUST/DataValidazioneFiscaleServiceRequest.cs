using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class DataValidazioneFiscaleServiceRequest
    {
        public int ResultCode { get; set; }
        public bool Success { get; set; }
        public string ResultMessage { get; set; }
        public ExceptionInfo ExceptionInfo { get; set; }
        public DateTime Value { get; set; }
    }

    public class ExceptionInfo {

        public string messageField;

        public string sourceField;

        public string stackTraceField;

        public string fullStringField;
    }
}
