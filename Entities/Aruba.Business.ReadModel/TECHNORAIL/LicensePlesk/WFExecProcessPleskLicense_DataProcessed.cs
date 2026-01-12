using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class WFExecProcessPleskLicense_DataProcessed
    {
        public int IDPleskLicense { get; set; }
        public string MethodName { get; set; }
        public string StatoProcesso { get; set; }
        public int PhaseNumber { get; set; }
        public bool Success { get; set; }
        public int? ErrorCode { get; set; }
        public string ErrorDescription { get; set; }
        
    }
}
