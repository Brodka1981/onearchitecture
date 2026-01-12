using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class FiberStaticIpv4ActivationRequest
    {
        public int ServiceId { get; set; }
        public string Operator { get; set; }
        public bool IsCustomerRequest { get; set; }
        public List<LegalContractSignature> ContractSignatures { get; set; }
    }
}