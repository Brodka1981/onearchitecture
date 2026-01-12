using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ExpiringServicesInfoResult
    {
        public int? CurrentPage { get; set; }
        public int TotRec { get; set; }
        public List<ExpiringServicesInfo> ExpiringServicesInfoList { get; set; }
    }
}
