using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudDcsSmartStorageSnapshotStat
    {
        public string Name { get; set; }
        public string Size { get; set; }
        public string SmartFolderName { get; set; }
        public long RawSize { get; set; }
        public string ReferencedSize { get; set; }
        public long RawReferencedSize { get; set; }

        public CloudDcsSmartStorageSnapshotStat() { }

        public CloudDcsSmartStorageSnapshotStat(DedicatedServerBoxStorageSnapshot snapshot)
        {
            Name = snapshot.Name;
            Size = snapshot.Size;
            RawSize = snapshot.RawSize;
            SmartFolderName = snapshot.DatasetName;
            ReferencedSize = snapshot.ReferencedSize;
            RawReferencedSize = snapshot.RawReferencedSize;
        }

        public CloudDcsSmartStorageSnapshotStat(CloudDcsSmartStorageSnapshot snapshot)
        {
            Name = snapshot.Name;
            Size = snapshot.Size;
            RawSize = snapshot.RawSize;
            SmartFolderName = snapshot.SmartFolderName;
            ReferencedSize = snapshot.ReferencedSize;
            RawReferencedSize = snapshot.RawReferencedSize;
        }

        public CloudDcsSmartStorageSnapshotStat(DedicatedServerBoxStorageSnapshotStat snapshot)
        {
            Name = snapshot.Name;
            Size = snapshot.Size;
            RawSize = snapshot.RawSize;
            SmartFolderName = snapshot.DatasetName;
            ReferencedSize = snapshot.ReferencedSize;
            RawReferencedSize = snapshot.RawReferencedSize;
        }

    }
}
