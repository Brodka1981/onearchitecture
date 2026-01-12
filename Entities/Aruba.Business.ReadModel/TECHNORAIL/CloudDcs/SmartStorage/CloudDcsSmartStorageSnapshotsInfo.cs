using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudDcsSmartStorageSnapshotsInfo
    {
        public int UsedSnapshots { get; set; }
        public int TotalSnapshots { get; set; }
        public int AvailableSnapshots { get; set; }

        public List<CloudDcsSmartStorageSnapshot> Snapshots { get; set; }
        public List<CloudDcsSmartStorageSnapshotTask> SnapshotTasks { get; set; }

        public CloudDcsSmartStorageSnapshotsInfo()
        {
            UsedSnapshots = 0;
            TotalSnapshots = 0;
            AvailableSnapshots = 0;

            Snapshots = new List<CloudDcsSmartStorageSnapshot>();
            SnapshotTasks = new List<CloudDcsSmartStorageSnapshotTask>();
        }

        public CloudDcsSmartStorageSnapshotsInfo(DedicatedServerBoxStorageSnapshotsInfo snapshotsInfo)
        {
            UsedSnapshots = snapshotsInfo.UsedSnapshots;
            TotalSnapshots = snapshotsInfo.TotalSnapshots;
            AvailableSnapshots = snapshotsInfo.AvailableSnapshots;
            Snapshots = snapshotsInfo.Snapshots.Select(x => new CloudDcsSmartStorageSnapshot(x)).ToList();
            SnapshotTasks = snapshotsInfo.SnapshotTasks.Select(x => new CloudDcsSmartStorageSnapshotTask(x)).ToList();
        }
    }
}
