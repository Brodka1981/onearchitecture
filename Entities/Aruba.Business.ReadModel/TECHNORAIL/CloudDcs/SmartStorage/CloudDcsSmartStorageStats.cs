using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudDcsSmartStorageStats
    {
        public List<CloudDcsSmartStorageSmartFolderStat> SmartFolders { get; set; }
        public List<CloudDcsSmartStorageSnapshotStat> Snapshots { get; set; }

        public int TotalSmartFolders { get; set; }
        public long RawTotalSmartFoldersSize { get; set; }
        public string TotalSmartFoldersSize { get; set; }

        public int TotalSnapshots { get; set; }
        public long RawTotalSnapshotsSize { get; set; }
        public string TotalSnapshotsSize { get; set; }

        public long RawTotalDiskSpace { get; set; }
        public string TotalDiskSpace { get; set; }

        public long RawAvailableDiskSpace { get; set; }
        public string AvailableDiskSpace { get; set; }

        public long RawReservedDiskSpace { get; set; }
        public string ReservedDiskSpace { get; set; }

        public string TotalUsedSpace { get; set; }
        public long RawTotalUsedSpace { get; set; }

        public CloudDcsSmartStorageStats() { }

        public CloudDcsSmartStorageStats(DedicatedServerBoxStorageStats stats)
        {
            SmartFolders = stats.Datasets?.Select(x => new CloudDcsSmartStorageSmartFolderStat(x)).ToList();
            Snapshots = stats.Snapshots?.Select(x => new CloudDcsSmartStorageSnapshotStat(x)).ToList();

            TotalSmartFolders = stats.TotalDatasets;
            RawTotalSmartFoldersSize = stats.RawTotalDatasetsSize;
            TotalSmartFoldersSize = stats.TotalDatasetsSize;

            TotalSnapshots = stats.TotalSnapshots;
            RawTotalSnapshotsSize = stats.RawTotalSnapshotsSize;
            TotalSnapshotsSize = stats.TotalSnapshotsSize;

            RawTotalDiskSpace = stats.RawTotalDiskSpace;
            TotalDiskSpace = stats.TotalDiskSpace;

            RawAvailableDiskSpace = stats.RawAvailableDiskSpace;
            AvailableDiskSpace = stats.AvailableDiskSpace;

            RawReservedDiskSpace = stats.RawReservedDiskSpace;
            ReservedDiskSpace = stats.ReserverdDiskSpace;

            RawTotalUsedSpace = stats.RawTotalUsedSpace;
            TotalUsedSpace = stats.TotalUsedSpace;
        }
    }
}
