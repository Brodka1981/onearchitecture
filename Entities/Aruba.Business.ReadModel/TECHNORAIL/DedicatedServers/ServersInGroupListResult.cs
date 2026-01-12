using System.Collections.Generic;

namespace Aruba.Business.ReadModel.TECHNORAIL.DedicatedServers
{
    public class ServersInGroupListResult
    {
        public int? CurrentPage { get; set; }
        public int TotRec { get; set; }
        public List<GenericServerInfo> Servers { get; set; }
    }
}
