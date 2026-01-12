using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class LegalContract
    {
        public string ContractCode { get; set; }
        public string CompanyCode { get; set; }
        public int Version { get; set; }
        public bool IsMandatory { get; set; }
        public bool? IsPreSelected { get; set; }
        public int RelativeIndex { get; set; }
        public bool? IsLinkOnly { get; set; }
        public List<LegalContractContent> Content { get; set; }
        public int? AvailableOptions { get; set; }
    }
}
