using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractCommunicationInfoResult
    {
        public int? CurrentPage { get; set; }

        public int TotalRecord { get; set; }

        public List<CommercialContractCommunicationInfo> Communications { get; set; }
    }
}