using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ServiceContractStatus
    {
        public string CompanyCode{ get; set; }
        public string ContractCode{ get; set; }
        public int ContractStatusID { get; set; }
        public bool IsProcessing { get; set; }
    }
}
