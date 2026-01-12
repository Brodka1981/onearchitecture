using Aruba.Business.DTO.Enums;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class SetGDPRContractsConsensusRequest
    {
        public int ReferenceId { get; set; }
        public GdprContractsConsensusReferenceType ReferenceType { get; set; }
        public string Operator { get; set; }
        public string IPAddress { get; set; }
        public string ServiceCode { get; set; }
        public List<GdprContractsConsensusDetail> Details { get; set; }
    }
}
