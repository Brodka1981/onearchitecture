using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CommercialContractServiceMetadataCollection
    {
        public int ContractId { get; set; }

        public int ContractVersionId { get; set; }

        public List<CommercialContractServiceMetadata> ServiceMetadataCollection { get; set; }
    }
}
