using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class HousingInfoResult
    {
        public int? CurrentPage { get; set; }
        public int TotRec { get; set; }
        public List<ReadModel.HousingInfo> HousingServersInfoList { get; set; }
    }
}
