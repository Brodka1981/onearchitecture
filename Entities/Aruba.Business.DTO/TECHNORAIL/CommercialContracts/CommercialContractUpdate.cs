using System;

namespace Aruba.Business.DTO
{
    public class CommercialContractUpdate : CommercialContract
    {
        public bool ForceNewVersion { get; set; }
        public string ContractStamp { get; set; }


    }
}