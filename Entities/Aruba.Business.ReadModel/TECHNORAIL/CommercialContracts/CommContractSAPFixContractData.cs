using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommContractSAPFixContractData
    {
        public int? ContractId { get; set; }
        public int? ContractVersionId { get; set; }
        public string ContractCode { get; set; }
        public DateTime? ContractActivationDate { get; set; }
        public DateTime? ContractExpirationDate { get; set; }
        public int? ContractDurationMonth { get; set; } 
    }
}
