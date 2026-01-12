using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{

    public class DedicatedServerBoxStorageStats
    {
        public List<DedicatedServerBoxStorageDatasetStat> Datasets { get; set; }
        public List<DedicatedServerBoxStorageSnapshotStat> Snapshots { get; set; }

        public int TotalDatasets { get; set; }
        public long RawTotalDatasetsSize { get; set; }
        public string TotalDatasetsSize { get; set; }

        public int TotalSnapshots { get; set; }
        public long RawTotalSnapshotsSize { get; set; }
        public string TotalSnapshotsSize { get; set; }

        public long RawTotalDiskSpace { get; set; }
        public string TotalDiskSpace { get; set; }

        public long RawAvailableDiskSpace { get; set; }
        public string AvailableDiskSpace { get; set; }

        public long RawReservedDiskSpace { get; set; }
        public string ReserverdDiskSpace { get; set; }

        public string TotalUsedSpace { get; set; }
        public long RawTotalUsedSpace { get; set; }

        public DedicatedServerBoxStorageStats() 
        {
            Datasets = new List<DedicatedServerBoxStorageDatasetStat>();
            Snapshots = new List<DedicatedServerBoxStorageSnapshotStat>();
        }
    }

    public class DedicatedServerBoxStorageDatasetStat 
    { 
        public string Name { get; set; }
        public string Size { get; set; }
        public long RawSize { get; set; }

        public DedicatedServerBoxStorageDatasetStat()
        {
        }

        public DedicatedServerBoxStorageDatasetStat(DedicatedServerBoxStorageDataset dataset)
        {
            Name = dataset.Name;
            Size = dataset.UsedSpace;
            RawSize = dataset.RawUsedSpace;
        }
    }

    public class DedicatedServerBoxStorageSnapshotStat 
    {
        public string Name { get; set; }
        public string Size { get; set; }
        public string DatasetName { get; set; }
        public long RawSize { get; set; }
        public string ReferencedSize { get; set; }
        public long RawReferencedSize { get; set; }

        public DedicatedServerBoxStorageSnapshotStat() 
        { 
        }

        public DedicatedServerBoxStorageSnapshotStat(DedicatedServerBoxStorageSnapshot snapshot)
        {
            Name = snapshot.Name;
            Size = snapshot.Size;
            RawSize = snapshot.RawSize;
            DatasetName = snapshot.DatasetName;
            ReferencedSize = snapshot.ReferencedSize;
            RawReferencedSize = snapshot.RawReferencedSize;
        }



    }
}
