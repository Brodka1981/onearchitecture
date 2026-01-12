using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class DedicatedServerBoxStorageSnapshotsInfo
    {
        public int UsedSnapshots { get; set; }
        public int TotalSnapshots { get; set; }
        public int AvailableSnapshots { get; set; }

        public List<DedicatedServerBoxStorageSnapshot> Snapshots { get; set; }
        public List<DedicatedServerBoxStorageSnapshotTask> SnapshotTasks { get; set; }

        public DedicatedServerBoxStorageSnapshotsInfo()
        {
            UsedSnapshots = 0;
            TotalSnapshots = 0;
            AvailableSnapshots = 0;

            Snapshots = new List<DedicatedServerBoxStorageSnapshot>();
            SnapshotTasks = new List<DedicatedServerBoxStorageSnapshotTask>();
        }
    }
}
