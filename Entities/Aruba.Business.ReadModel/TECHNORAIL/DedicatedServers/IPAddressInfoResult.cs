using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class IPAddressInfoResult
    {
        public int? CurrentPage { get; set; }
        public int TotRec { get; set; }
        public List<IPAddressInfo> IPAddressInfoList { get; set; }
    }
}
