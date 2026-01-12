using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class DedicatedServerBoxStorageDiskInfo
    {
        public long AvailableSpaceGB { get; set; }
        public long UsedSpaceGB { get; set; }
        public long UserQuotaGB { get; set; }
        public long TotalSpaceGB { get; set; }

        public DedicatedServerBoxStorageDiskInfo() { }
    }
}
