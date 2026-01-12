using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class DedicatedServerBoxStorageLimitsInfo
    {
        public string Name { get; set; }
        public int MaxSnapshots { get; set; }
        public int MaxDatasets { get; set; }
        public bool IncludeReplica { get; set; }
    }
}
