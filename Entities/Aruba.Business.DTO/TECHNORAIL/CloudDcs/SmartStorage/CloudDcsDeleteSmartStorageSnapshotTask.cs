using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CloudDcsDeleteSmartStorageSnapshotTask
    {
        public int Id { get; set; }

        public int SnapshotTaskId { get; set; }

        public CloudDcsDeleteSmartStorageSnapshotTask() { }

        public MyDatacenterBoxStorageDeleteSnapshotTaskParameter ToMyDatacenterParameter()
        {
            var result = new MyDatacenterBoxStorageDeleteSnapshotTaskParameter()
            {
                IdBoxStorage = this.Id,
                SnapshotTaskId = this.SnapshotTaskId
            };

            return result;
        }
    }
}
