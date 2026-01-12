using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class FiberYoloCyberSecurityActivationRequest
    {
        public int FiberServiceId { get; set; }
        public string SerialNumber1 { get; set; }
        public string SerialNumber2 { get; set; }
        public List<LegalContractSignature> ContractSignatures { get; set; }
    }
}