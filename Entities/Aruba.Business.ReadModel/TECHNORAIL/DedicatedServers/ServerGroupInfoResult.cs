using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ServerGroupInfoResult
    {
        public int? CurrentPage { get; set; }
        public int TotRec { get; set; }
        public List<ReadModel.ServerGroupInfo> ServerGroupInfoList { get; set; }
    }
}
