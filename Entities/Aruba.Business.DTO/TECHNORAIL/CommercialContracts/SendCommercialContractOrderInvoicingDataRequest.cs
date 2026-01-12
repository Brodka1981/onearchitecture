using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class SendCommercialContractOrderInvoicingDataRequest
    {
        public string ContractCode { get; set; }
        public string Login { get; set; }
        public  List<CommercialContractAssignedService> OrderServices { get; set; }
    }
}