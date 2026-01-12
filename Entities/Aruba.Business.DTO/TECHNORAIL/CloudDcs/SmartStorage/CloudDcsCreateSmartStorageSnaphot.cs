using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CloudDcsCreateSmartStorageSnapshot
    {
        public int Id { get; set; }
        public string SmartFolderName { get; set; }

        public CloudDcsCreateSmartStorageSnapshot() { }

        public MyDatacenterBoxStorageCreateSnapshotParameter ToMyDatacenterParameter()
        {
            var result = new MyDatacenterBoxStorageCreateSnapshotParameter()
            {
                IdBoxStorage = this.Id,
                DatasetName = this.SmartFolderName
            };

            return result;
        }

    }
}
