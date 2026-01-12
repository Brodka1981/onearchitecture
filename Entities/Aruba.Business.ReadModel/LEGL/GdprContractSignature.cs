using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class GdprContractSignature
    {
        public int ContractId { get; set; }
        public decimal Version { get; set; }
        public string FrontEndUri { get; set; }
        public string BackEndUri { get; set; }
        public string Text { get; set; }
        public string LanguageIsoCode { get; set; }
        public string ContractTypeCode { get; set; }
        public bool IsMandatory { get; set; }
        public int OrderIndex { get; set; }
        public bool ImplicitConsensus { get; set; }
        public string TextDetail { get; set; }
        public bool HiddenText { get; set; }
    }
}
