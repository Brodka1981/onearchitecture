using System;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractPrivateCloud
    {
        public int LoginID { get; set; }
        public int CommContractsID { get; set; }
        public string ContractCode { get; set; }
        public int CommContractsVersionID { get; set; }
        public Nullable<System.DateTime> ContractExpirationDate { get; set; }
        public Nullable<int> QtaPrivateCloud { get; set; }
    }
}