using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class DedicatedServerBoxStorageDataset
    {
        public string Name { get; set; }
        public string DatasetID { get; set; }
        public string Position { get; set; }
        public string PositionDisplay { get; set; }

        public string UsedSpace { get; set; }
        public long RawUsedSpace { get; set; }

        public string AvailableSpace { get; set; }
        public long RawAvailableSpace { get; set; }

        public bool Readonly { get; set; }
        public bool IsRootFolder {get; set; }

        public DedicatedServerBoxStorageDataset() { }
    }
}
