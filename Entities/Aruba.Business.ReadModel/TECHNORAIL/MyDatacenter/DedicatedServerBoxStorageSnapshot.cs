using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{ 
    public class DedicatedServerBoxStorageSnapshot
    {
        public string SnapshotId { get; set; }

        public string Name { get; set; }
        public string DatasetName { get; set; }
        public DateTime? CreationDate { get; set; }
        public string Size { get; set; }
        public string ReferencedSize { get; set; }

        public long RawSize { get; set; }
        public long RawReferencedSize { get; set; }
        public bool ManualSnapshot { get; set; }

        public DedicatedServerBoxStorageSnapshot() { }
    }
}
