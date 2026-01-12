using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ServiceContractElementStatus
    {
        public string ContractCode { get; set; }
        public string CompanyCode { get; set; }
        public int ContractElementID { get; set; }
        public int ContractElementStatusID { get; set; }
        public bool IsProcessing { get; set; }
    }
}
