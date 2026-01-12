using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class DedicatedServerBoxStorageDatasetsInfo
    {
        public int UsedSmartFolders { get; set; }
        public int TotalSmartFolders { get; set; }
        public int AvailableSmartFolders { get; set; }

        public List<DedicatedServerBoxStorageDataset> SmartFolders { get; set; }

        public DedicatedServerBoxStorageDatasetsInfo()
        {
            TotalSmartFolders = 0;
            UsedSmartFolders = 0;
            AvailableSmartFolders = 0;
            SmartFolders = new List<DedicatedServerBoxStorageDataset>();
        }

        public DedicatedServerBoxStorageDatasetsInfo(List<DedicatedServerBoxStorageDataset> folders, int maxDatasets)
        {
            TotalSmartFolders = maxDatasets;
            SmartFolders = folders;
            UsedSmartFolders = folders != null ? folders.Where(x => !x.IsRootFolder).Count() : 0;
            AvailableSmartFolders = maxDatasets <= UsedSmartFolders ? 0 : maxDatasets - UsedSmartFolders;
        }
    }
}
