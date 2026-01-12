using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class DedicatedServerBoxStorageConfiguration
    {
        public List<DedicatedServerBoxStorageService> Services { get; set; }

        public DedicatedServerBoxStorageDiskInfo DiskInfo { get; set; }

        public List<DedicatedServerBoxStorageDataset> Datasets { get; set; }

        public DedicatedServerBoxStorageSnapshotsInfo SnapshotsInfo { get; set; }

        public DedicatedServerBoxStorageConfiguration() 
        {
            //Services = new List<DedicatedServerBoxStorageService>();
            //DiskInfo = new DedicatedServerBoxStorageDiskInfo();
            //Datasets = new List<DedicatedServerBoxStorageDataset>();
            //SnapshotsInfo = new DedicatedServerBoxStorageSnapshotsInfo();
            Services = null;
            DiskInfo = null;
            Datasets = null;
            SnapshotsInfo = null;
        }
    }
}
