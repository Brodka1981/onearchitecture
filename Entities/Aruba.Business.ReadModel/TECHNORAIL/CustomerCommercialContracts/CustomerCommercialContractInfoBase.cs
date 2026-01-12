using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CustomerCommercialContractInfoBase
    {
        public int ContractId { get; set; }
        public Enums.CommercialContractStatus ContractStatusId { get; set; }
        public string ContractCode { get; set; }
        public DateTime? ContractDate { get; set; }
        public DateTime? ContractExpirationDate { get; set; }
        public List<string> ServiceTypes { get; set; }
    }
}
