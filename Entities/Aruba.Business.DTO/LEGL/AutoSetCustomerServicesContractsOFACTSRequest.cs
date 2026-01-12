using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class AutoSetCustomerServicesContractsOFACTSRequest
    {
        public string ContractCode { get; set; }
        public string ServiceCode { get; set; }
        public string InsertOperatorSystemMarkCode { get; set; }
        public string MarkIPAddress { get; set; }
        public string DefaultLanguage { get; set; }
        public int NumInsertParallel { get; set; }
        public int MaxDegreeOfParallelism { get; set; }
    }
}
