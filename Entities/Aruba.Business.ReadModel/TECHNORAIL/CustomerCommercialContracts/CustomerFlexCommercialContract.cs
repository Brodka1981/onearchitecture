using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CustomerFlexCommercialContract
    {
        public int ContractId { get; set; }
        public Enums.FlexCommercialContractStatus ContractStatusId { get; set; }
        public string ContractCode { get; set; }
        public DateTime? ContractExpirationDate { get; set; }        
    }
}
