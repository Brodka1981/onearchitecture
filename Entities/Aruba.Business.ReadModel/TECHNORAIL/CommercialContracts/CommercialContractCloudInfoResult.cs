using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractCloudInfoResult
    {
        public int? CurrentPage { get; set; }

        public int TotalRecord { get; set; }

        public List<CommercialContractCloudInfo> CommercialContracts { get; set; }
    }
}