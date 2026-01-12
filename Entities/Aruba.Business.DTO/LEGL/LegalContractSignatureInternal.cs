using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class LegalContractSignatureInternal
    {
        public string CompanyCode { get; set; }
        public string CompanyCodeCI { get { return CompanyCode.ToUpperInvariantSmart(); } }
        public string ContractCode { get; set; }
        public string ContractCodeCI { get { return ContractCode.ToUpperInvariantSmart(); } }
        public string CustomerCode { get; set; }
        public string CustomerCodeCI { get { return CustomerCode.ToUpperInvariantSmart(); } }
        public DateTime SignedOnUTC { get; set; }
        public string SignatureIPAddress { get; set; }
        public string SignatureEmail { get; set; }
        public string SignatureName { get; set; }
        public string OrderCode { get; set; }
        public bool IsSigned { get; set; }
        public string Language { get; set; }
        public List<string> OrderProducts { get; set; }
        public List<string> Operations { get; set; }
        public int Version { get; set; }
        public int IdLoginTechnorail { get; set; }
        public int IdAnagraficaTechnorail { get; set; }
    }
}
