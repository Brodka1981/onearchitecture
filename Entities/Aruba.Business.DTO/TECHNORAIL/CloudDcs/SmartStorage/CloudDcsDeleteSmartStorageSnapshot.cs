using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CloudDcsDeleteSmartStorageSnapshot
    {
        public int Id { get; set; }

        public string SnapshotId { get; set; }

        public CloudDcsDeleteSmartStorageSnapshot() { }

        public MyDatacenterBoxStorageDeleteSnapshotParameter ToMyDatacenterParameter()
        {
            var result = new MyDatacenterBoxStorageDeleteSnapshotParameter()
            {
                IdBoxStorage = this.Id,
                SnapshotId = SnapshotId
            };

            return result;
        }
    }
}
