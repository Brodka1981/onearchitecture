using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudDcsSmartStorageSmartFolderStat
    {
        public string Name { get; set; }
        public string Size { get; set; }
        public long RawSize { get; set; }

        public CloudDcsSmartStorageSmartFolderStat() { }

        public CloudDcsSmartStorageSmartFolderStat(DedicatedServerBoxStorageDataset dataset)
        {
            Name = dataset.Name;
            Size = dataset.UsedSpace;
            RawSize = dataset.RawUsedSpace;
        }

        public CloudDcsSmartStorageSmartFolderStat(CloudDcsSmartStorageSmartFolder smartFolder)
        {
            Name = smartFolder.Name;
            Size = smartFolder.UsedSpace;
            RawSize = smartFolder.RawUsedSpace;
        }

        public CloudDcsSmartStorageSmartFolderStat(DedicatedServerBoxStorageDatasetStat dataset)
        {
            Name = dataset.Name;
            Size = dataset.Size;
            RawSize = dataset.RawSize;
        }


    }
}
