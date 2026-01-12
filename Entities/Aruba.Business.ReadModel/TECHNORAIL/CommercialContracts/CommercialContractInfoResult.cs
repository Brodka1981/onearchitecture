using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractInfoResult
    {
        public int? CurrentPage { get; set; }

        public int TotalRecord { get; set; }

        public List<CommercialContractInfo> CommercialContracts { get; set; }
    }
}