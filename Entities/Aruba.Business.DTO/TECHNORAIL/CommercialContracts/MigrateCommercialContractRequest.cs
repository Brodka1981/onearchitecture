using System;

namespace Aruba.Business.DTO
{
    public class MigrateCommercialContractRequest
    {
        public string ContractCode { get; set; }
        public bool MigrateWithAutoRenew { get; set; }
        public DateTime? ExpirationDate { get; set; }
    }
}