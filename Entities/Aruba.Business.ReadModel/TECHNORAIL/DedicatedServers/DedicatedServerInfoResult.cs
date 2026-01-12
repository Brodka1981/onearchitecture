using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class DedicatedServerInfoResult
    {
        public int? CurrentPage { get; set; }
        public int TotRec { get; set; }
        public List<DedicatedServerInfo> DedicatedServerInfoList { get; set; }
    }
}
