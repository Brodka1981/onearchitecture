using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class CustomerLegalContractSignature
    {
        public List<LegalContractSignature> ContractSignatures { get; set; }
        public int IdAnagrafica { get; set; }
        public int IdLogin { get; set; }
        public string CompanyCode { get; set; }
    }
}
