using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ServiceContractNote
    {
        public string CompanyCode { get; set; }
        public string ContractCode { get; set; }
        public string Text { get; set; }
        public int? ContractElementID { get; set; }
    }
}
