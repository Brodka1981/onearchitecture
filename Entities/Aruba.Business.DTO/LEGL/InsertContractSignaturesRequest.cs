using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class InsertContractSignaturesRequest
    {
        public int CustomerCode { get; set; }
        public SetGDPRContractsConsensusRequest SetGDPRContractsConsensusRequest { get; set; }
        public List<LegalContractSignatureInternal> LegalContractSignatures { get; set; }

        public InsertContractSignaturesRequest()
        {
            LegalContractSignatures = new List<LegalContractSignatureInternal>();
        }
    }
}
