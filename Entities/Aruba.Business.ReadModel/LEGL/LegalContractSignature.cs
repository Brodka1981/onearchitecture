using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class LegalContractSignature
    {
        public string CustomerCode { get; set; }
        public DateTime SignedOnUtc { get; set; }
        public bool IsSigned { get; set; }
        public string SignatureIPAddress { get; set; }
        public string SignatureEmail { get; set; }
        public string SignatureName { get; set; }
        public string ProductCode { get; set; }
        public string CategoryCode { get; set; }
        public string OrderCode { get; set; }
        public string ContractCode { get; set; }
        public int Version { get; set; }
        public List<LegalContractContent> ContractContents { get; set; }

    }
}
