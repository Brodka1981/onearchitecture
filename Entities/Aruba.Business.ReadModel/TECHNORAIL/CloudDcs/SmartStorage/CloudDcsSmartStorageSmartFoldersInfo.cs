using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudDcsSmartStorageSmartFoldersInfo
    {
        public int UsedSmartFolders { get; set; }
        public int TotalSmartFolders { get; set; }
        public int AvailableSmartFolders { get; set; }

        public List<CloudDcsSmartStorageSmartFolder> SmartFolders { get; set; }

        public CloudDcsSmartStorageSmartFoldersInfo()
        {
            TotalSmartFolders = 0;
            UsedSmartFolders = 0;
            AvailableSmartFolders = 0;
            SmartFolders = new List<CloudDcsSmartStorageSmartFolder>();
        }

        public CloudDcsSmartStorageSmartFoldersInfo(List<CloudDcsSmartStorageSmartFolder> folders, int maxDatasets)
        {
            TotalSmartFolders = maxDatasets;
            SmartFolders = folders;
            UsedSmartFolders = folders != null ? folders.Where(x => !x.IsRootFolder).Count() : 0;
            AvailableSmartFolders = maxDatasets <= UsedSmartFolders ? 0 : maxDatasets - UsedSmartFolders;
        }

        public CloudDcsSmartStorageSmartFoldersInfo(DedicatedServerBoxStorageDatasetsInfo bsInfo)
        {
            TotalSmartFolders = bsInfo.TotalSmartFolders;
            SmartFolders = bsInfo.SmartFolders.Select(x => new CloudDcsSmartStorageSmartFolder(x)).ToList();
            UsedSmartFolders = bsInfo.UsedSmartFolders;
            AvailableSmartFolders = bsInfo.AvailableSmartFolders;
        }
    }

}
