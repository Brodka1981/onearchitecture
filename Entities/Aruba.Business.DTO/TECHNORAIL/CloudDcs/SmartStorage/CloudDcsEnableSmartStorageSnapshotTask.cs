using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CloudDcsEnableSmartStorageSnapshotTask
    {
        public int Id { get; set; }

        public int SnapshotTaskId { get; set; }
        public bool Enable { get; set; }

        public CloudDcsEnableSmartStorageSnapshotTask() { }

        public MyDatacenterBoxStorageEnableSnapshotTaskParameter ToMyDatacenterParameter()
        {
            var result = new MyDatacenterBoxStorageEnableSnapshotTaskParameter()
            {
                IdBoxStorage = this.Id,
                SnapshotTaskId = this.SnapshotTaskId,
                Enable = this.Enable
            };

            return result;
        }
    }
}
