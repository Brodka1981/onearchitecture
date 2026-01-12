using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudDcsSmartStorageSmartFolder
    {
        public string Name { get; set; }
        public string SmartFolderID { get; set; }
        public string Position { get; set; }
        public string PositionDisplay { get; set; }

        public string UsedSpace { get; set; }
        public long RawUsedSpace { get; set; }

        public string AvailableSpace { get; set; }
        public long RawAvailableSpace { get; set; }

        public bool Readonly { get; set; }
        public bool IsRootFolder { get; set; }

        public CloudDcsSmartStorageSmartFolder() { }

        public CloudDcsSmartStorageSmartFolder(DedicatedServerBoxStorageDataset dataset)
        {
            Name = dataset.Name;
            SmartFolderID = dataset.DatasetID;
            Position = dataset.Position;
            PositionDisplay = dataset.PositionDisplay;
            UsedSpace = dataset.UsedSpace;
            RawUsedSpace = dataset.RawUsedSpace;
            AvailableSpace = dataset.AvailableSpace;
            RawAvailableSpace = dataset.RawAvailableSpace;
            Readonly = dataset.Readonly;
            IsRootFolder = dataset.IsRootFolder;
        }
    }
}
