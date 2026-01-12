using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class GdprContractsConsensusDetail
    {
        public int ContractId { get; set; }
        public GdprContractsConsensusChannelType ChannelType { get; set; }
        public bool Consensus { get; set; }
    }
}
