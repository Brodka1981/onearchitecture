using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CloudDcsRestoreSmartStorageSnapshot
    {
        public int Id { get; set; }

        public string SnapshotId { get; set; }

        public CloudDcsRestoreSmartStorageSnapshot() { }

        public MyDatacenterBoxStorageRestoreSnapshotParameter ToMyDatacenterParameter()
        {
            var result = new MyDatacenterBoxStorageRestoreSnapshotParameter()
            {
                IdBoxStorage = this.Id,
                SnapshotId = SnapshotId
            };

            return result;
        }
    }
}
