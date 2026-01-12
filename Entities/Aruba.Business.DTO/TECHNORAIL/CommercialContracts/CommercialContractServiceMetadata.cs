using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class CommercialContractServiceMetadata
    {
        public int ServiceId { get; set; }

        public bool IsMetadataReady { get; set; }

        public List<CommercialContractServiceMetadataItem> MetadataItems { get; set; }
    }
}
