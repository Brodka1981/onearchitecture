using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class GdprContractConsensus
    {
        public int ContractConsensusId { get; set; }
        public int ContractId { get; set; }
        public int ChannelId { get; set; }
        public int ReferenceId { get; set; }
        public string InsertOperator { get; set; }
        public bool Consensus { get; set; }
    }
}
