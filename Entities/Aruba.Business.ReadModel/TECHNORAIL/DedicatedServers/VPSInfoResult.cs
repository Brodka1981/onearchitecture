using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class VPSInfoResult
    {
        public int? CurrentPage { get; set; }
        public int TotRec { get; set; }
        public List<ReadModel.VPSInfo> VPSInfoList { get; set; }
    }
}
