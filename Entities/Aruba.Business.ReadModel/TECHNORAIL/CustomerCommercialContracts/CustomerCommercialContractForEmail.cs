using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CustomerCommercialContractForEmail
    {
        public int LoginId { get; set; }

        public int CommContractsID { get; set; }

        public string ContractCode { get; set; }

        public string ContractEmail { get; set; }

        public DateTime? ContractDate { get; set; }

        public DateTime? ContractExpirationDate { get; set; }

        public decimal? ServicePrice { get; set; }

        public IEnumerable<CustomerCommercialContractServiceForEmail> ContractServices { get; set; }
    }
}
