using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CustomerAreaContractConsensus
    {
        public int ContractId { get; set; }
        public string ContractTypeCode { get; set; }
        public decimal Version { get; set; }
        public bool? Consensus { get; set; }
        public string ServiceCode { get; set; }
        public DateTime? ConsensusDate { get; set; }
        public bool? IsExpired { get; set; }
        public string FrontEndUri { get; set; }
        public string BackEndUri { get; set; }
        public string Text { get; set; }
        public string TextDetail { get; set; }
        public string FileName { get; set; }
        public string FileDescription { get; set; }
        public bool IsMandatory { get; set; }
        public int OrderIndex { get; set; }
        public string ContractTypeCategoryCode { get; set; }
        public GdprContractsConsensusChannelType? ChannelType { get; set; }
    }
}
