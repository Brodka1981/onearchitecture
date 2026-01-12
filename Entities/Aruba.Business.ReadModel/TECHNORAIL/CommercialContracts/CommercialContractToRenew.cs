using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractToRenew
    {
        public string ContractCode { get; set; }
        public bool HasPendingMigration { get; set; }
        public int IDStatoPreparazione { get; set; }
    }
}