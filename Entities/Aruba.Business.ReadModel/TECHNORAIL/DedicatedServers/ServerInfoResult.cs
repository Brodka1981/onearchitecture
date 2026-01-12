using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ServerInfoResult
    {
        public int? CurrentPage { get; set; }
        public int TotRec { get; set; }
        public List<ReadModel.GenericServerInfo> ServerInfoList { get; set; }
    }
}
