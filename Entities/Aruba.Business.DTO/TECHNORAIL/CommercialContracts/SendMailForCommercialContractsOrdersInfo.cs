using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class SendMailForCommercialContractsOrdersInfo
    {
        public string ContractCode { get; set; }
        public string IDMultiOrder { get; set; }
        public int? PaymentID { get; set; }
        public int CustomerID { get; set; }
        public int Duration { get; set; }
        public decimal VatRate { get; set; }  
        public List<CommercialContractServiceOrder> Orders { get; set; }        
        public CommContractsRequestSavingType SavingType { get; set; }
    }
}
