using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class HousingServerInfoResult
    {
        public int? CurrentPage { get; set; }
        public int TotRec { get; set; }
        public List<ReadModel.HousingServerInfo> HousingServersInfoList { get; set; }
    }
}
